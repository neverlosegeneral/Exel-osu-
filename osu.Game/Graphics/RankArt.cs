// Copyright (c) Exel!Osu contributors.
// Licensed under the MIT Licence.

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using osu.Framework.Graphics.Textures;
using osu.Framework.IO.Stores;
using osu.Framework.Platform;
using osu.Game.Scoring;

namespace osu.Game.Graphics
{
    /// <summary>
    /// Supplies the custom rank artwork shipped with the game (F / D / C / B / A / S / SS photos).
    /// Returns <c>null</c> whenever the artwork cannot be loaded, so callers can fall back to the usual letters.
    /// </summary>
    public static class RankArt
    {
        private const string resource_prefix = "osu.Game.Textures.Ranks.";

        private static readonly object creation_lock = new object();

        private static LargeTextureStore? store;
        private static bool storeAttempted;

        /// <summary>
        /// Maps rank variants onto the artwork files that actually exist.
        /// </summary>
        public static string GetKey(ScoreRank rank)
        {
            switch (rank)
            {
                case ScoreRank.SH:
                    return "S";

                case ScoreRank.X:
                case ScoreRank.XH:
                    return "SS";

                default:
                    return rank.ToString();
            }
        }

        public static Texture? Get(GameHost? host, ScoreRank rank)
        {
            if (host == null)
                return null;

            var textures = getStore(host);

            if (textures == null)
                return null;

            try
            {
                return textures.Get(GetKey(rank) + ".png");
            }
            catch
            {
                return null;
            }
        }

        private static LargeTextureStore? getStore(GameHost host)
        {
            if (storeAttempted)
                return store;

            lock (creation_lock)
            {
                if (storeAttempted)
                    return store;

                storeAttempted = true;

                try
                {
                    var files = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
                    var assembly = typeof(RankArt).Assembly;

                    foreach (string resourceName in assembly.GetManifestResourceNames())
                    {
                        if (!resourceName.StartsWith(resource_prefix, StringComparison.Ordinal))
                            continue;

                        using var input = assembly.GetManifestResourceStream(resourceName);

                        if (input == null)
                            continue;

                        using var buffer = new MemoryStream();
                        input.CopyTo(buffer);
                        files[resourceName.Substring(resource_prefix.Length)] = buffer.ToArray();
                    }

                    if (files.Count > 0)
                        store = new LargeTextureStore(host.Renderer, host.CreateTextureLoaderStore(new EmbeddedFileStore(files)));
                }
                catch
                {
                    store = null;
                }
            }

            return store;
        }

        /// <summary>
        /// Minimal in-memory resource store over the embedded artwork.
        /// </summary>
        private sealed class EmbeddedFileStore : IResourceStore<byte[]>
        {
            private readonly IReadOnlyDictionary<string, byte[]> files;

            public EmbeddedFileStore(IReadOnlyDictionary<string, byte[]> files)
            {
                this.files = files;
            }

            public byte[] Get(string name) => files.TryGetValue(name, out var bytes) ? bytes : Array.Empty<byte>();

            public Task<byte[]> GetAsync(string name, CancellationToken cancellationToken = default) => Task.FromResult(Get(name));

            public Stream GetStream(string name) => files.TryGetValue(name, out var bytes) ? new MemoryStream(bytes, false) : Stream.Null;

            public IEnumerable<string> GetAvailableResources() => files.Keys;

            public void Dispose()
            {
            }
        }
    }
}
