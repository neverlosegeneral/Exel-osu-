using System;
using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Game.Configuration;
using osuTK;
using osuTK.Graphics;

namespace osu.Game
{
    public partial class ExpAmbientOverlay : CompositeDrawable
    {
        private sealed class Particle
        {
            public Circle Drawable = null!;
            public float Speed;
            public float Drift;
            public float Phase;
            public float Size;
            public int Kind;
        }

        private readonly List<Particle> particles = new List<Particle>();
        private readonly Random random = new Random();
        private bool screenAllowed;
        private bool effectsEnabled;
        private bool snowEnabled;
        private bool petalsEnabled;
        private bool heartsEnabled;

        [BackgroundDependencyLoader]
        private void load(OsuConfigManager config)
        {
            config.GetBindable<bool>(OsuSetting.ExpVisualEffectsEnabled).BindValueChanged(v => effectsEnabled = v.NewValue, true);
            config.GetBindable<bool>(OsuSetting.ExpSnowEnabled).BindValueChanged(v => snowEnabled = v.NewValue, true);
            config.GetBindable<bool>(OsuSetting.ExpPetalsEnabled).BindValueChanged(v => petalsEnabled = v.NewValue, true);
            config.GetBindable<bool>(OsuSetting.ExpHeartsEnabled).BindValueChanged(v => heartsEnabled = v.NewValue, true);
        }

        public ExpAmbientOverlay()
        {
            RelativeSizeAxes = Axes.Both;
            Depth = -0.5f;
            for (int i = 0; i < 48; i++) createParticle(true);
        }

        public void SetScreenAllowed(bool allowed) => screenAllowed = allowed;

        private void createParticle(bool randomY)
        {
            float size = 2 + (float)random.NextDouble() * 4;
            var drawable = new Circle
            {
                Size = new Vector2(size),
                Colour = Color4.White,
                Alpha = 0.0f,
                Position = new Vector2((float)random.NextDouble() * 1920, randomY ? (float)random.NextDouble() * 1080 : -size)
            };
            AddInternal(drawable);
            particles.Add(new Particle
            {
                Drawable = drawable,
                Speed = 16 + (float)random.NextDouble() * 30,
                Drift = -8 + (float)random.NextDouble() * 16,
                Phase = (float)random.NextDouble() * 6.28f,
                Size = size,
                Kind = random.Next(0, 3)
            });
        }

        protected override void Update()
        {
            base.Update();
            bool visible = screenAllowed && effectsEnabled && (snowEnabled || petalsEnabled || heartsEnabled);
            Alpha = visible ? 1 : 0;
            if (!visible || DrawWidth <= 0 || DrawHeight <= 0) return;

            float elapsed = (float)Time.Elapsed / 1000f;
            foreach (Particle p in particles)
            {
                bool enabled = p.Kind == 0 ? snowEnabled : p.Kind == 1 ? petalsEnabled : heartsEnabled;
                p.Drawable.Alpha = enabled ? 0.68f : 0;
                if (!enabled) continue;
                p.Phase += elapsed;
                Vector2 pos = p.Drawable.Position;
                pos.Y += p.Speed * elapsed;
                pos.X += (p.Drift + (float)Math.Sin(p.Phase) * 5) * elapsed;
                if (pos.Y > DrawHeight + p.Size)
                {
                    pos.Y = -p.Size;
                    pos.X = (float)random.NextDouble() * DrawWidth;
                }
                if (pos.X < -p.Size) pos.X = DrawWidth;
                if (pos.X > DrawWidth + p.Size) pos.X = -p.Size;
                p.Drawable.Position = pos;
            }
        }
    }
}
