using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;
using osu.Game.Configuration;
using osu.Game.Graphics;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays.Settings;
using osu.Game.Overlays.Settings.Sections;

namespace osu.Game.Overlays.Settings.Sections
{
    public partial class VisualSection : SettingsSection
    {
        public override LocalisableString Header => "Visual";

        public override Drawable CreateIcon() => new SpriteIcon { Icon = OsuIcon.Graphics };

        public VisualSection()
        {
            Children = new Drawable[] { new VisualSettings() };
        }

        private partial class VisualSettings : SettingsSubsection
        {
            protected override LocalisableString Header => "Exel!Osu appearance";

            [osu.Framework.Allocation.BackgroundDependencyLoader]
            private void load(OsuConfigManager config)
            {
                Children = new Drawable[]
                {
                    new SettingsItemV2(new FormEnumDropdown<ExpVisualTheme>
                    {
                        Caption = "Theme",
                        Current = config.GetBindable<ExpVisualTheme>(OsuSetting.ExpVisualTheme)
                    }),
                    new SettingsItemV2(new FormCheckBox
                    {
                        Caption = "Enable ambient effects",
                        Current = config.GetBindable<bool>(OsuSetting.ExpVisualEffectsEnabled)
                    }),
                    new SettingsItemV2(new FormCheckBox
                    {
                        Caption = "Snowfall",
                        Current = config.GetBindable<bool>(OsuSetting.ExpSnowEnabled)
                    }),
                    new SettingsItemV2(new FormCheckBox
                    {
                        Caption = "Sakura petals",
                        Current = config.GetBindable<bool>(OsuSetting.ExpPetalsEnabled)
                    }),
                    new SettingsItemV2(new FormCheckBox
                    {
                        Caption = "Hearts",
                        Current = config.GetBindable<bool>(OsuSetting.ExpHeartsEnabled)
                    })
                };
            }
        }
    }
}
