// Copyright (c) Exel!Osu contributors.
// Licensed under the MIT Licence.

using System;
using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Game.Configuration;
using osu.Game.Graphics;
using osuTK;
using osuTK.Graphics;

namespace osu.Game
{
    /// <summary>
    /// Lightweight decorative particles. Disabled while a Player screen is active.
    /// The overlay intentionally does not intercept input or modify gameplay drawables.
    /// </summary>
    public partial class ExpAmbientOverlay : CompositeDrawable
    {
        private sealed class Particle
        {
            public Circle Drawable = null!;
            public float Speed;
            public float Drift;
            public float Size;
            public float Phase;
        }

        private readonly List<Particle> particles = new List<Particle>();
        private readonly Random random = new Random();
        private bool active = true;
        private bool effectsEnabled = true;
        private bool snowEnabled;

        private int lastAccentHue = -1;
        private float lastAccentSaturation = -1f;

        private static readonly Vector2[] pool_position =
        {
            new Vector2(0.16f, 0.28f),
            new Vector2(0.74f, 0.52f),
            new Vector2(0.44f, 0.84f),
        };

        private static readonly float[] pool_size = { 620f, 720f, 520f };
        private static readonly float[] pool_phase = { 0f, 2.1f, 4.4f };

        private readonly Circle[] pools = new Circle[3];

        public ExpAmbientOverlay()
        {
            RelativeSizeAxes = Axes.Both;
            Depth = -0.5f;
            for (int i = 0; i < 34; i++)
                addParticle(true);

            for (int i = 0; i < pools.Length; i++)
            {
                pools[i] = new Circle
                {
                    RelativePositionAxes = Axes.Both,
                    Position = pool_position[i],
                    Size = new Vector2(pool_size[i]),
                    Blending = BlendingParameters.Additive,
                };

                AddInternal(pools[i]);
            }
        }

        public void SetActive(bool value)
        {
            active = value;
            updateAlpha();
        }

        private void updateAlpha() => Alpha = active && effectsEnabled ? 1f : 0f;

        [BackgroundDependencyLoader(true)]
        private void load(OsuConfigManager config)
        {
            if (config == null)
                return;

            config.GetBindable<bool>(OsuSetting.ExpVisualEffectsEnabled).BindValueChanged(v =>
            {
                effectsEnabled = v.NewValue;
                updateAlpha();
            }, true);

            config.GetBindable<bool>(OsuSetting.ExpSnowEnabled).BindValueChanged(v =>
            {
                snowEnabled = v.NewValue;
                lastAccentHue = -1;
            }, true);
        }

        private void applyAccent()
        {
            lastAccentHue = OsuColour.AccentHue;
            lastAccentSaturation = OsuColour.AccentSaturation;

            for (int i = 0; i < particles.Count; i++)
            {
                particles[i].Drawable.Colour = snowEnabled
                    ? new Color4(232, 236, 255, 150)
                    : OsuColour.AccentShifted((i % 3) * 40f - 40f, 0.6f);
            }

            for (int i = 0; i < pools.Length; i++)
                pools[i].Colour = OsuColour.AccentShifted(i * 45f - 45f, 0.14f);
        }

        private void addParticle(bool randomiseY)
        {
            float size = 1.5f + (float)random.NextDouble() * 3.2f;
            var drawable = new Circle
            {
                Size = new Vector2(size),
                Colour = new Color4(224, 222, 255, 150),
                Position = new Vector2(
                    (float)random.NextDouble() * Math.Max(1, DrawWidth),
                    randomiseY ? (float)random.NextDouble() * Math.Max(1, DrawHeight) : -size)
            };
            AddInternal(drawable);
            particles.Add(new Particle
            {
                Drawable = drawable,
                Speed = 12 + (float)random.NextDouble() * 26,
                Drift = -5 + (float)random.NextDouble() * 10,
                Size = size,
                Phase = (float)random.NextDouble() * 6.28f
            });
        }

        protected override void Update()
        {
            base.Update();

            if (OsuColour.AccentHue != lastAccentHue || OsuColour.AccentSaturation != lastAccentSaturation)
                applyAccent();

            if (!active || DrawWidth <= 0 || DrawHeight <= 0)
                return;

            // the light pools drift slowly so the ambience breathes instead of sitting still.
            float seconds = (float)(Time.Current % 60000) / 1000f;

            for (int i = 0; i < pools.Length; i++)
            {
                pools[i].Position = pool_position[i] + new Vector2(
                    (float)Math.Sin(seconds * 0.11f + pool_phase[i]) * 0.03f,
                    (float)Math.Cos(seconds * 0.09f + pool_phase[i]) * 0.025f);

                // a slow brightness pulse so the ambience feels alive rather than static.
                pools[i].Alpha = 0.7f + 0.3f * (float)Math.Sin(seconds * 0.45f + pool_phase[i]);
            }

            float elapsed = (float)Time.Elapsed / 1000f;
            foreach (Particle particle in particles)
            {
                particle.Phase += elapsed;
                Vector2 position = particle.Drawable.Position;
                position.Y += particle.Speed * elapsed;
                position.X += (particle.Drift + (float)Math.Sin(particle.Phase) * 3) * elapsed;
                if (position.Y > DrawHeight + particle.Size)
                {
                    position.Y = -particle.Size;
                    position.X = (float)random.NextDouble() * DrawWidth;
                }
                if (position.X < -particle.Size) position.X = DrawWidth;
                if (position.X > DrawWidth + particle.Size) position.X = -particle.Size;
                particle.Drawable.Position = position;
            }
        }
    }
}
