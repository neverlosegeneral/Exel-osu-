// Copyright (c) Exel!Osu contributors.
// Licensed under the MIT Licence.

#nullable enable

using System;
using osu.Framework.Bindables;
using osu.Framework.Logging;
using osu.Game.Configuration;

namespace osu.Game.Graphics
{
    /// <summary>
    /// The single global, reactive source of truth for the active interface theme.
    ///
    /// <para>
    /// The active <see cref="ExpVisualTheme"/> is bound to <see cref="OsuSetting.ExpVisualTheme"/> so the value in the
    /// Visual settings section and the value used by the game can never drift apart. Every change flows through
    /// <see cref="ApplyTo"/> which updates <see cref="OsuColour"/> and then raises <see cref="Changed"/>, so components
    /// recolour instantly instead of waiting for a restart.
    /// </para>
    ///
    /// <para>
    /// Components should react in one of two ways:
    /// <list type="bullet">
    /// <item><description>poll: keep a <see cref="ThemeTracker"/> field and check <see cref="ThemeTracker.HasChanged"/> inside <c>Update()</c> (cheapest, no unsubscribe bookkeeping), or</description></item>
    /// <item><description>subscribe: add/remove a handler for <see cref="Changed"/> in <c>LoadComplete()</c> / <c>Dispose(bool)</c>.</description></item>
    /// </list>
    /// </para>
    /// </summary>
    public static class ThemeManager
    {
        /// <summary>
        /// The currently active theme. Always in sync with the config value selected in the Visual settings section.
        /// </summary>
        public static readonly Bindable<ExpVisualTheme> Current = new Bindable<ExpVisualTheme>(ExpVisualTheme.Violet);

        /// <summary>
        /// Raised after the active theme has been applied to <see cref="OsuColour"/>. Handlers recolour themselves here.
        /// </summary>
        public static event Action<ExpVisualTheme>? Changed;

        private static bool initialised;

        /// <summary>
        /// Binds the manager to the game config and applies the stored theme. Safe to call multiple times.
        /// </summary>
        public static void Initialise(OsuConfigManager config)
        {
            lock (Current)
            {
                if (initialised)
                    return;

                initialised = true;
            }

            Current.BindTo(config.GetBindable<ExpVisualTheme>(OsuSetting.ExpVisualTheme));
            Current.BindValueChanged(v => ApplyTo(v.NewValue), true);
        }

        /// <summary>
        /// Applies <paramref name="theme"/> globally and notifies every subscriber.
        /// </summary>
        public static void ApplyTo(ExpVisualTheme theme)
        {
            OsuColour.SetAccent(theme.GetAccentHue(), theme.GetAccentSaturation(), theme.GetAccentLightness(), theme.GetPanelOffset());

            Logger.Log($"[theme] ThemeManager applied {theme}", level: LogLevel.Debug);
            Changed?.Invoke(theme);
        }

        /// <summary>
        /// Convenience subscription that immediately invokes <paramref name="handler"/> with the active theme.
        /// The caller is responsible for unsubscribing via <see cref="Unwatch"/>.
        /// </summary>
        public static Action<ExpVisualTheme> Watch(Action<ExpVisualTheme> handler)
        {
            Changed += handler;
            handler(Current.Value);
            return handler;
        }

        /// <summary>
        /// Removes a handler previously registered through <see cref="Watch"/>.
        /// </summary>
        public static void Unwatch(Action<ExpVisualTheme> handler) => Changed -= handler;
    }

    /// <summary>
    /// Cheap per-drawable helper that detects global theme changes without allocating or subscribing.
    /// Store one as a field and call <see cref="HasChanged"/> from <c>Update()</c>; when it returns <c>true</c>,
    /// re-apply every colour that was captured at load time.
    /// </summary>
    public struct ThemeTracker
    {
        private int version;
        private bool primed;

        /// <summary>
        /// Returns <c>true</c> when the global theme changed since the previous call (including the first call).
        /// </summary>
        public bool HasChanged()
        {
            int current = OsuColour.AccentVersion;

            if (primed && current == version)
                return false;

            primed = true;
            version = current;
            return true;
        }
    }
}
