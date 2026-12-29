namespace osu.Game.Configuration
{
    public enum ExpVisualTheme
    {
        Violet,
        White,
        BlackAndWhite,
        Yellow,
        Rose
    }

    public static class ExpVisualThemeExtensions
    {
        /// <summary>
        /// Base hue of the neon accent produced by this theme.
        /// </summary>
        public static int GetAccentHue(this ExpVisualTheme theme)
        {
            switch (theme)
            {
                case ExpVisualTheme.Yellow:
                    return 46;

                case ExpVisualTheme.Rose:
                    return 330;

                default:
                    return 262;
            }
        }

        /// <summary>
        /// Saturation of the neon accent produced by this theme.
        /// </summary>
        public static float GetAccentSaturation(this ExpVisualTheme theme)
        {
            switch (theme)
            {
                case ExpVisualTheme.White:
                    return 0.12f;

                case ExpVisualTheme.BlackAndWhite:
                    return 0f;

                default:
                    return 0.95f;
            }
        }

        /// <summary>
        /// Lightness of the neon accent produced by this theme.
        /// </summary>
        public static float GetAccentLightness(this ExpVisualTheme theme)
        {
            switch (theme)
            {
                case ExpVisualTheme.White:
                    return 0.88f;

                case ExpVisualTheme.BlackAndWhite:
                    return 0.5f;

                default:
                    return 0.62f;
            }
        }

        /// <summary>
        /// Shift applied to every panel surface so the whole colour gamut moves with the theme.
        /// </summary>
        public static float GetPanelOffset(this ExpVisualTheme theme)
        {
            switch (theme)
            {
                case ExpVisualTheme.White:
                    return 0.07f;

                case ExpVisualTheme.BlackAndWhite:
                    return -0.05f;

                case ExpVisualTheme.Yellow:
                    return 0.02f;

                default:
                    return 0f;
            }
        }
    }
}
