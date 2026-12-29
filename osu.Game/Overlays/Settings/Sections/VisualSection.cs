// Copyright (c) Exel!Osu contributors.
// Licensed under the MIT Licence.

using System.IO;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;
using osu.Game.Configuration;
using osu.Game.Graphics;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays.Settings;

namespace osu.Game.Overlays.Settings.Sections
{
    public partial class VisualSection : SettingsSection
    {
        public override LocalisableString Header => "Visual";

        public override Drawable CreateIcon() => new SpriteIcon
        {
            Icon = OsuIcon.Graphics
        };

        [BackgroundDependencyLoader]
        private void load(OsuConfigManager config)
        {
            var customBackgroundPath = config.GetBindable<string>(OsuSetting.CustomBackgroundPath);

            var backgroundPhoto = new FormFileSelector(".png", ".jpg", ".jpeg", ".bmp", ".webp")
            {
                Caption = "Menu background photo",
                HintText = "The menu keeps this photo and never changes it. Gameplay still uses the beatmap background.",
                PlaceholderText = "No photo selected",
                AllowClear = true,
            };

            if (!string.IsNullOrEmpty(customBackgroundPath.Value) && File.Exists(customBackgroundPath.Value))
                backgroundPhoto.Current.Value = new FileInfo(customBackgroundPath.Value);

            backgroundPhoto.Current.BindValueChanged(v => customBackgroundPath.Value = v.NewValue?.FullName ?? string.Empty);

            Children = new Drawable[]
            {
                new SettingsItemV2(new FormEnumDropdown<ExpVisualTheme>
                {
                    Caption = "Theme",
                    Current = config.GetBindable<ExpVisualTheme>(OsuSetting.ExpVisualTheme),
                }),
                new SettingsItemV2(new FormCheckBox
                {
                    Caption = "Enable visual effects",
                    Current = config.GetBindable<bool>(OsuSetting.ExpVisualEffectsEnabled),
                }),
                new SettingsItemV2(new FormCheckBox
                {
                    Caption = "Snow",
                    Current = config.GetBindable<bool>(OsuSetting.ExpSnowEnabled),
                }),
                backgroundPhoto,
                new SettingsButtonV2
                {
                    Text = "Edit UI",
                    Action = () => UiLayout.Editor?.ToggleVisibility(),
                },
            };
        }
    }
}
