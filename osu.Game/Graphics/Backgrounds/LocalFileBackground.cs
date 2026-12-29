// Copyright (c) Exel!Osu contributors.
// Licensed under the MIT Licence.

using osu.Framework.Allocation;
using osu.Framework.Platform;

namespace osu.Game.Graphics.Backgrounds
{
    /// <summary>
    /// A menu background loaded from an image file chosen by the user.
    /// Unlike the default background it never cycles to another image.
    /// </summary>
    public partial class LocalFileBackground : Background
    {
        private readonly string path;

        public LocalFileBackground(string path)
            : base(string.Empty)
        {
            this.path = path;
        }

        [BackgroundDependencyLoader(true)]
        private void load(GameHost? host)
        {
            var texture = LocalTextures.Get(host, path);

            if (texture != null)
                Sprite.Texture = texture;
        }

        public override bool Equals(Background other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            return other is LocalFileBackground otherBackground && otherBackground.path == path;
        }

        public override int GetHashCode() => path.GetHashCode();
    }
}
