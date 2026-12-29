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

namespace osu.Game.Graphics
{
    /// <summary>
    /// Loads textures from arbitrary image files on disk (used for the user's own menu background).
    /// </summary>
    public static class LocalTextures
    {
        private static readonly object creation_lock = new object();
        private static readonly Dictionary<string, LargeTextureStore> stores = new Dictionary<string, LargeTextureStore>();

        public static Texture? Get(GameHost? host, string path)
        {
            if (host == null || string.IsNullOrWhiteSpace(path))
                return null;

            try
            {
                path = Path.GetFullPath(path);
            }
            catch
            {
                return null;
            }

            if (!File.Exists(path))
                return null;

            LargeTextureStore store;

            lock (creation_lock)
            {
                if (stores.TryGetValue(path, out var existing))
                {
                    store = existing;
                }
                else
                {
                    store = new LargeTextureStore(host.Renderer, host.CreateTextureLoaderStore(new SingleFileStore(path)));
                    stores[path] = store;
                }
            }

            try
            {
                return store.Get(Path.GetFileName(path));
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Serves exactly one file from disk, whatever name is requested.
        /// </summary>
        private sealed class SingleFileStore : IResourceStore<byte[]>
        {
            private readonly string path;
            private readonly string fileName;

            public SingleFileStore(string path)
            {
                this.path = path;
                fileName = Path.GetFileName(path);
            }

            private bool matches(string name) => string.Equals(name, fileName, StringComparison.OrdinalIgnoreCase);

            public byte[] Get(string name) => matches(name) ? File.ReadAllBytes(path) : Array.Empty<byte>();

            public Task<byte[]> GetAsync(string name, CancellationToken cancellationToken = default) => Task.FromResult(Get(name));

            public Stream GetStream(string name) => matches(name) ? File.OpenRead(path) : Stream.Null;

            public IEnumerable<string> GetAvailableResources()
            {
                yield return fileName;
            }

            public void Dispose()
            {
            }
        }
    }
}
