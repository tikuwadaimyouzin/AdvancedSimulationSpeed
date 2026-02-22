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
        
        [SettingsUISection(mainSection, controlGroup)]
        [SettingsUISlider(min = 1, max = 6, step = 1f, unit = Unit.kInteger)]
        public int DecimalPlaces { get; set; }
        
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
            DecimalPlaces = 3;
        }
        public Setting(IMod mod) : base(mod)
        {
            SetDefaults();
        }
        public void Unload()
        {
        }
    }
}