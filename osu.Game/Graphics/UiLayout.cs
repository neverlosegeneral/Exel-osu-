// Copyright (c) Exel!Osu contributors.
// Licensed under the MIT Licence.

#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using osu.Framework.Bindables;
using osu.Game.Configuration;
using osu.Game.Overlays;
using osuTK;

namespace osu.Game.Graphics
{
    /// <summary>
    /// Stores per-element pixel offsets and scale factors applied by <see cref="UiMovable"/> wrappers and persists them to config.
    ///
    /// <para>
    /// The persisted format is <c>key:x,y;</c> for an offset only and <c>key:x,y,scale;</c> when the element was also resized,
    /// so layouts written by older versions of the game still load.
    /// </para>
    /// </summary>
    public static class UiLayout
    {
        public const float MIN_SCALE = 0.25f;
        public const float MAX_SCALE = 4f;

        private static readonly object gate = new object();
        private static readonly Dictionary<string, Vector2> offsets = new Dictionary<string, Vector2>();
        private static readonly Dictionary<string, float> scales = new Dictionary<string, float>();

        private static OsuConfigManager? config;

        /// <summary>
        /// True while the layout editor overlay is open.
        /// </summary>
        public static readonly Bindable<bool> EditMode = new BindableBool();

        /// <summary>
        /// The currently loaded editor overlay, used by settings to toggle it.
        /// </summary>
        public static UiLayoutEditorOverlay? Editor { get; set; }

        /// <summary>
        /// Raised whenever offsets or scales change, so registered drawables can refresh.
        /// </summary>
        public static event Action? Changed;

        /// <summary>
        /// Loads the layout from the given config. Safe to call multiple times; only the first call is used.
        /// </summary>
        public static void Load(OsuConfigManager configManager)
        {
            lock (gate)
            {
                if (config != null)
                    return;

                config = configManager;
                parse(configManager.Get<string>(OsuSetting.UiLayoutOffsets));
            }

            if (offsets.Count > 0 || scales.Count > 0)
                Changed?.Invoke();
        }

        public static Vector2 GetOffset(string key)
        {
            lock (gate)
                return offsets.TryGetValue(key, out var value) ? value : Vector2.Zero;
        }

        public static void SetOffset(string key, Vector2 value)
        {
            lock (gate)
            {
                if (value == Vector2.Zero)
                    offsets.Remove(key);
                else
                    offsets[key] = value;

                persist();
            }

            Changed?.Invoke();
        }

        /// <summary>
        /// Retrieves the stored scale factor of an element. Defaults to 1.
        /// </summary>
        public static float GetScale(string key)
        {
            lock (gate)
                return scales.TryGetValue(key, out var value) ? value : 1f;
        }

        /// <summary>
        /// Stores the scale factor of an element, clamped to sane bounds. A value of 1 is treated as "default" and not persisted.
        /// </summary>
        public static void SetScale(string key, float value)
        {
            value = Math.Clamp(value, MIN_SCALE, MAX_SCALE);

            if (float.IsNaN(value) || float.IsInfinity(value))
                value = 1f;

            lock (gate)
            {
                if (Math.Abs(value - 1f) < 0.0001f)
                    scales.Remove(key);
                else
                    scales[key] = value;

                persist();
            }

            Changed?.Invoke();
        }

        /// <summary>
        /// Clears all offsets and scale factors.
        /// </summary>
        public static void Reset()
        {
            lock (gate)
            {
                offsets.Clear();
                scales.Clear();
                persist();
            }

            Changed?.Invoke();
        }

        private static void parse(string raw)
        {
            foreach (string entry in raw.Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                int separator = entry.IndexOf(':');
                if (separator <= 0)
                    continue;

                string[] parts = entry[(separator + 1)..].Split(',');

                if (parts.Length is < 2 or > 3)
                    continue;

                if (!float.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float x))
                    continue;

                if (!float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float y))
                    continue;

                string key = entry[..separator];
                offsets[key] = new Vector2(x, y);

                if (parts.Length == 3
                    && float.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out float scale)
                    && !float.IsNaN(scale) && !float.IsInfinity(scale))
                {
                    scales[key] = Math.Clamp(scale, MIN_SCALE, MAX_SCALE);
                }
            }
        }

        private static void persist()
        {
            if (config == null)
                return;

            var builder = new StringBuilder();

            var written = new HashSet<string>(offsets.Keys);

            foreach (var pair in offsets)
            {
                builder.Append(pair.Key)
                        .Append(':')
                        .Append(pair.Value.X.ToString(CultureInfo.InvariantCulture))
                        .Append(',')
                        .Append(pair.Value.Y.ToString(CultureInfo.InvariantCulture));

                if (scales.TryGetValue(pair.Key, out float scale))
                {
                    builder.Append(',')
                           .Append(scale.ToString(CultureInfo.InvariantCulture));
                }

                builder.Append(';');
            }

            // scales can exist without an offset, so make sure they are written too.
            foreach (var pair in scales)
            {
                if (written.Contains(pair.Key))
                    continue;

                builder.Append(pair.Key)
                       .Append(":0,0,")
                       .Append(pair.Value.ToString(CultureInfo.InvariantCulture))
                       .Append(';');
            }

            config.SetValue(OsuSetting.UiLayoutOffsets, builder.ToString());
        }
    }
}
