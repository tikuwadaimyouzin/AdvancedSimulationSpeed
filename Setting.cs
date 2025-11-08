using Colossal;
using Colossal.IO.AssetDatabase;
using Game.Modding;
using Game.Settings;
using Game.UI;
using Game.UI.Widgets;
using System.Collections.Generic;
using AdvancedSimulationSpeed.Domain;

namespace AdvancedSimulationSpeed
{
    [FileLocation(nameof(AdvancedSimulationSpeed))]
    [SettingsUIGroupOrder(controlGroup, otherGroup)]
    [SettingsUIShowGroupName(controlGroup, otherGroup)]
    public class Setting : ModSetting
    {
        public const string mainSection = "Main";

        public const string controlGroup = "Controls";
        public const string otherGroup = "other";
        
        
        [SettingsUISection(mainSection, controlGroup)]
        public Type Type { get; set; }

        [SettingsUISlider(min = 0, max = 8, step = 1f, unit = Unit.kInteger)]
        [SettingsUISection(mainSection, controlGroup)]
        [SettingsUIDisableByCondition(typeof(Setting), nameof(StepValueDisabled))]
        public float Step { get; set; }
        public float IfLessThanOne => Step / 10;
        
        [SettingsUISection(mainSection, controlGroup)]
        public bool ActualSpeed { get; set; }
        
        [SettingsUISection(mainSection, otherGroup)]
        [SettingsUIButton]
        [SettingsUIConfirmation]
        public bool Reset
        {
            set
            {
                SetDefaults();
                ApplyAndSave();
            }
        }
        private bool StepValueDisabled => Type != Type.Fixed;
        public override void SetDefaults()
        {
            Type = Type.Doubled;
            Step = 2;
            ActualSpeed = true;
        }
        public Setting(IMod mod) : base(mod)
        {
            SetDefaults();
        }
    }

    public class LocaleEN : IDictionarySource
    {
        private readonly Setting settings;

        public LocaleEN(Setting setting)
        {
            settings = setting;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { settings.GetSettingsLocaleID(), "Advanced Simulation Speed" },
                { settings.GetOptionTabLocaleID(Setting.mainSection), "Main" },

                { settings.GetOptionGroupLocaleID(Setting.controlGroup), "Controls" },
                { settings.GetOptionGroupLocaleID(Setting.otherGroup), "Other" },
                
                { settings.GetOptionLabelLocaleID(nameof(Setting.Type)), "Type" },
                { settings.GetOptionDescLocaleID(nameof(Setting.Type)), "Type of simulation speed (Doubled/half if less than one, Fixed so it will stay constant, or just for display only)" },
                { settings.GetOptionLabelLocaleID(nameof(Setting.Step)), "Step Increment" },
                { settings.GetOptionDescLocaleID(nameof(Setting.Step)), "Step increment for simulation speed (Only used if type is fixed)" },
                { settings.GetOptionLabelLocaleID(nameof(Setting.ActualSpeed)), "Smooth Speed" },
                { settings.GetOptionDescLocaleID(nameof(Setting.ActualSpeed)), "Shows smooth simulation speed of the game" },
                
                { settings.GetOptionLabelLocaleID(nameof(Setting.Reset)), "Reset" },
                { settings.GetOptionDescLocaleID(nameof(Setting.Reset)), "Reset to default settings" },

                { settings.GetEnumValueLocaleID(Type.Doubled), "Doubled/Halved" },
                { settings.GetEnumValueLocaleID(Type.Fixed), "Fixed" },
                { settings.GetEnumValueLocaleID(Type.Display), "Display" },
            };
        }

        public void Unload()
        {
        }
    }
}