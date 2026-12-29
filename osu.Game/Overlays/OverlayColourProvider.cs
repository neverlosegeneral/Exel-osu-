// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Game.Graphics;
using osuTK.Graphics;

namespace osu.Game.Overlays
{
    public class OverlayColourProvider
    {
        private int? customHue;

        /// <summary>
        /// The hue degree associated with the colour shades provided by this <see cref="OverlayColourProvider"/>.
        /// Follows the active global theme unless an explicit hue was requested, so switching themes
        /// recolours the entire interface at once.
        /// </summary>
        public int Hue => customHue ?? OsuColour.AccentHue;

        public OverlayColourProvider(OverlayColourScheme colourScheme)
        {
            // colour schemes follow the active global theme.
        }

        public OverlayColourProvider(int hue)
        {
            customHue = hue;
        }

        // Note that the following five colours are also defined in `OsuColour` as `{colourScheme}{0,1,2,3,4}`.
        // The difference as to which should be used where comes down to context.
        // If the colour in question is supposed to always match the view in which it is displayed theme-wise, use `OverlayColourProvider`.
        // If the colour usage is special and in general differs from the surrounding view in choice of hue, use the `OsuColour` constants.
        public Color4 Colour0 => getColour(1, 0.8f);
        public Color4 Colour1 => getColour(1, 0.7f);
        public Color4 Colour2 => getColour(0.8f, 0.6f);
        public Color4 Colour3 => getColour(0.6f, 0.5f);
        public Color4 Colour4 => getColour(0.4f, 0.3f);

        public Color4 Highlight1 => getColour(1, 0.7f);
        public Color4 Highlight2 => getColour(0.7f, 0.45f);
        public Color4 Content1 => getColour(0.55f, 1);
        public Color4 Content2 => getColour(0.55f, 0.9f);
        public Color4 Light1 => getColour(0.6f, 0.8f);
        public Color4 Light2 => getColour(0.6f, 0.75f);
        public Color4 Light3 => getColour(0.62f, 0.7f);
        public Color4 Light4 => getColour(0.62f, 0.5f);
        public Color4 Dark1 => getColour(0.48f, 0.31f, 0.86f);
        public Color4 Dark2 => getColour(0.48f, 0.26f, 0.84f);
        public Color4 Dark3 => getColour(0.5f, 0.21f, 0.82f);
        public Color4 Dark4 => getColour(0.5f, 0.16f, 0.80f);
        public Color4 Dark5 => getColour(0.52f, 0.12f, 0.78f);
        public Color4 Dark6 => getColour(0.52f, 0.08f, 0.80f);
        public Color4 Foreground1 => getColour(0.45f, 0.6f);
        public Color4 Background1 => getColour(0.42f, 0.36f, 0.86f);
        public Color4 Background2 => getColour(0.45f, 0.26f, 0.84f);
        public Color4 Background3 => getColour(0.48f, 0.21f, 0.82f);
        public Color4 Background4 => getColour(0.5f, 0.16f, 0.80f);
        public Color4 Background5 => getColour(0.52f, 0.12f, 0.82f);
        public Color4 Background6 => getColour(0.55f, 0.1f, 0.86f);

        /// <summary>
        /// Changes the <see cref="Hue"/> to a different degree.
        /// Note that this does not trigger any kind of signal to any drawable that received colours from here, all drawables need to be updated manually.
        /// </summary>
        /// <param name="colourScheme">The proposed colour scheme.</param>
        public void ChangeColourScheme(OverlayColourScheme colourScheme) => customHue = null;

        /// <summary>
        /// Changes the <see cref="Hue"/> to a different degree.
        /// Note that this does not trigger any kind of signal to any drawable that received colours from here, all drawables need to be updated manually.
        /// </summary>
        /// <param name="hue">The proposed hue degree.</param>
        public void ChangeColourScheme(int hue) => customHue = hue;

        private Color4 getColour(float saturation, float lightness, float alpha = 1f)
        {
            // the active theme shifts every surface so the whole gamut moves together.
            lightness += OsuColour.AccentPanelOffset;

            if (lightness < 0.02f) lightness = 0.02f;
            if (lightness > 1f) lightness = 1f;

            var colour = Framework.Graphics.Colour4.FromHSL(Hue / 360f, saturation, lightness);
            return new Color4(colour.R, colour.G, colour.B, alpha);
        }
    }
}
