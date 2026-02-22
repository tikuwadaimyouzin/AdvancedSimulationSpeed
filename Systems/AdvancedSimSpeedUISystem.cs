using System;
using AdvancedSimulationSpeed.Extensions;
using AdvancedSimulationSpeed.Util;
using Colossal.UI.Binding;
using Game.SceneFlow;
using Game.Settings;
using Game.Simulation;
using Unity.Mathematics;
using Type = AdvancedSimulationSpeed.Domain.Type;

namespace AdvancedSimulationSpeed.Systems
{
    public partial class AdvancedSimSpeedUISystem : ExtendedUISystemBase
    {
        
        private IntervalTimer _IntervalTimer;
        private ValueBindingHelper<float> _actualSpeed;
        private ValueBindingHelper<bool> _displayActualSpeed;
        private ValueBindingHelper<bool> _displayOnlyMode;
        private ValueBindingHelper<int> _decimalPlaces;
        private ValueBindingHelper<bool> _isLegacyUI;
        private SimulationSystem _simulationSystem;

        private float SelectedSpeed
        {
            get => _simulationSystem.selectedSpeed;
            set => _simulationSystem.selectedSpeed = value;
        }

        private float GetActualSpeed() => _simulationSystem.smoothSpeed;
        private float GetSelectedSpeed() => _simulationSystem.selectedSpeed;

        private bool DisplayActualSpeed => Mod.setting.ActualSpeed;
        private bool DisplayOnlyMode => Mod.setting.Type == Type.Display;
        private int DecimalPlaces => Mod.setting.DecimalPlaces;
        InterfaceSettings _interfaceSettings= SharedSettings.instance.userInterface;
        
        private void Refresh()
        {
            _IntervalTimer.Trigger();
        }

        protected override void OnCreate()
        {
            base.OnCreate();
            
            _simulationSystem = World.GetOrCreateSystemManaged<SimulationSystem>();
            Mod.setting.onSettingsApplied += (Game.Settings.Setting setting) =>
            {
                _displayActualSpeed.Value =(DisplayActualSpeed);
                _displayOnlyMode.Value = (DisplayOnlyMode);
                _decimalPlaces.Value = (DecimalPlaces);
            };
            CreateBinding("selectedSpeed", GetSelectedSpeed);
            _displayActualSpeed = CreateBinding("displayActualSpeed", DisplayActualSpeed);
            _displayOnlyMode = CreateBinding("displayOnlyMode", DisplayOnlyMode);
            _actualSpeed = CreateBinding("actualSpeed", GetActualSpeed());
            _IntervalTimer = IntervalTimer.EveryMilliseconds(500, () => _actualSpeed.Value = GetActualSpeed());
            _decimalPlaces = CreateBinding("decimalPlaces", DecimalPlaces);
            _isLegacyUI = CreateBinding("legacyUI", _interfaceSettings.useLegacyInterface);
            
            CreateTrigger("refresh", _IntervalTimer.Trigger);
            CreateTrigger<float>("setSpeed", v => SelectedSpeed = v);
            CreateTrigger<float>("selectSpeed", n =>
            {
                var oldSpeed = GetSelectedSpeed();
                var newSpeed = Mod.setting.Type switch
                {
                    Type.Doubled => SelectedSpeed * math.pow(2, n),
                    Type.Fixed => SelectedSpeed + (n * ((oldSpeed, n) switch
                    {
                        (_, 0) => 0,
                        (1, > 0) => Mod.setting.Step - 1,
                        (1, < 0) => Mod.setting.IfLessThanOne,
                        ( > 1, _) => Mod.setting.Step,
                        ( < 1, _) => Mod.setting.IfLessThanOne,
                        (var x1, var x2) => throw new Exception($"Unreachable: ({x1}, {x2})")
                    })),
                    var e => throw new Exception($"Invalid enum value {e}")
                };
                if (math.min(oldSpeed, newSpeed) < 1 && math.max(oldSpeed, newSpeed) > 1)
                {
                    newSpeed = 1;
                }
                SelectedSpeed = math.clamp(newSpeed, 0, 8);
            });

            Mod.log.Info("UISystem OnCreate Done");
        }
        

        protected override void OnUpdate()
        {
            _IntervalTimer.Update(World.Time.DeltaTime);
            _isLegacyUI.Value = _interfaceSettings.useLegacyInterface;
            base.OnUpdate();
        }
    }
}