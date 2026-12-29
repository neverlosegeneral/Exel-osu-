// Copyright (c) Exel!Osu contributors.
// Licensed under the MIT Licence.

#nullable enable

using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Framework.Localisation;
using osu.Game.Configuration;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Input.Bindings;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Overlays
{
    /// <summary>
    /// Overlay opened by the "Edit UI" button in the Visual settings section.
    ///
    /// <para>
    /// The interface underneath stays fully visible and at full brightness — there is deliberately no dimming layer —
    /// while the editor's own controls live in the top-right corner so they never cover the centre of the screen.
    /// </para>
    /// </summary>
    public partial class UiLayoutEditorOverlay : OverlayContainer, INamedOverlayComponent, IKeyBindingHandler<GlobalAction>
    {
        public IconUsage Icon => OsuIcon.Graphics;

        public LocalisableString Title => "UI Layout";

        public LocalisableString Description => "Drag interface elements to reposition them, resize with the corner handle or mouse wheel";

        /// <summary>
        /// Clicks and drags must pass through to the interface being edited.
        /// </summary>
        protected override bool BlockPositionalInput => false;

        protected override void PopIn()
        {
            UiLayout.EditMode.Value = true;
            this.FadeIn(200, Easing.OutQuint);
        }

        protected override void PopOut()
        {
            UiLayout.EditMode.Value = false;
            this.FadeOut(200, Easing.OutQuint);
        }

        [BackgroundDependencyLoader]
        private void load(OsuConfigManager config)
        {
            UiLayout.Load(config);
            UiLayout.Editor = this;

            RelativeSizeAxes = Axes.Both;

            // No full-screen backing box: the interface below must stay at its original colours and brightness.
            Children = new Drawable[]
            {
                new Container
                {
                    Anchor = Anchor.TopRight,
                    Origin = Anchor.TopRight,
                    Margin = new MarginPadding(12),
                    AutoSizeAxes = Axes.Both,
                    Masking = true,
                    CornerRadius = 16,
                    BorderThickness = 2,
                    BorderColour = OsuColour.Accent(0.65f),
                    Children = new Drawable[]
                    {
                        new Box
                        {
                            RelativeSizeAxes = Axes.Both,
                            Colour = new Color4(10, 6, 24, 235),
                        },
                        new FillFlowContainer
                        {
                            AutoSizeAxes = Axes.Both,
                            Direction = FillDirection.Vertical,
                            Padding = new MarginPadding(16),
                            Spacing = new Vector2(0, 10),
                            Children = new Drawable[]
                            {
                                new OsuSpriteText
                                {
                                    Text = "UI LAYOUT EDITOR",
                                    Font = OsuFont.GetFont(Typeface.Inter, size: 16, weight: FontWeight.Bold),
                                    Spacing = new Vector2(2, 0),
                                    Colour = OsuColour.Accent(0.96f),
                                },
                                new OsuSpriteText
                                {
                                    Text = "drag to move · corner handle or wheel to resize",
                                    Font = OsuFont.GetFont(Typeface.Inter, size: 12),
                                    Colour = OsuColour.Accent(0.7f),
                                },
                                new FillFlowContainer
                                {
                                    AutoSizeAxes = Axes.Both,
                                    Direction = FillDirection.Horizontal,
                                    Spacing = new Vector2(8, 0),
                                    Children = new Drawable[]
                                    {
                                        new RoundedButton
                                        {
                                            Text = "SAVE",
                                            Width = 108,
                                            Height = 34,
                                            Action = Hide,
                                        },
                                        new RoundedButton
                                        {
                                            Text = "RESET",
                                            Width = 108,
                                            Height = 34,
                                            Action = UiLayout.Reset,
                                        },
                                    },
                                },
                            },
                        },
                    },
                },
            };
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();
            UiLayout.Editor = this;
        }

        public bool OnPressed(KeyBindingPressEvent<GlobalAction> e)
        {
            if (e.Action == GlobalAction.Back)
            {
                Hide();
                return true;
            }

            return false;
        }

        public void OnReleased(KeyBindingReleaseEvent<GlobalAction> e)
        {
        }

        protected override void Dispose(bool isDisposing)
        {
            if (isDisposing && UiLayout.Editor == this)
                UiLayout.Editor = null;

            base.Dispose(isDisposing);
        }
    }
}
