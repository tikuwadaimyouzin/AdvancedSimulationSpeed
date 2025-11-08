using System;
using AdvancedSimulationSpeed.Extensions;
using AdvancedSimulationSpeed.Util;
using Colossal.UI.Binding;
using Game.Simulation;
using Unity.Mathematics;
using Type = AdvancedSimulationSpeed.Domain.Type;

namespace AdvancedSimulationSpeed.Systems
{
    public partial class AdvancedSimSpeedUISystem : ExtendedUISystemBase
    {
        private IntervalTimer _IntervalTimer;
        private ValueBinding<float> _actualSpeed;
        private ValueBinding<bool> _displayActualSpeed;
        private ValueBinding<bool> _displayOnlyMode;

        private SimulationSystem _simulationSystem;

        private float SelectedSpeed
        {
            get => _simulationSystem.selectedSpeed;
            set => _simulationSystem.selectedSpeed = value;
        }

        public string BindGroupName => Mod.modName;

        private float GetActualSpeed() => _simulationSystem.smoothSpeed;
        private float GetSelectedSpeed() => _simulationSystem.selectedSpeed;

        private bool DisplayActualSpeed => Mod.setting.ActualSpeed;
        private bool DisplayOnlyMode => Mod.setting.Type == Type.Display;

        private void Refresh()
        {
            _IntervalTimer.InvokeAction();
        }

        protected override void OnCreate()
        {
            base.OnCreate();

            _simulationSystem = World.GetOrCreateSystemManaged<SimulationSystem>();

            Mod.setting.onSettingsApplied += (Game.Settings.Setting setting) =>
            {
                _displayActualSpeed.Update(DisplayActualSpeed);
                _displayOnlyMode.Update(DisplayOnlyMode);
            };

            AddUpdateBinding(new GetterValueBinding<float>(BindGroupName, "selectedSpeed", GetSelectedSpeed));
            AddBinding(_displayActualSpeed = new ValueBinding<bool>(BindGroupName, "displayActualSpeed", DisplayActualSpeed));
            AddBinding(_displayOnlyMode = new ValueBinding<bool>(BindGroupName, "displayOnlyMode", DisplayOnlyMode));
            AddBinding(_actualSpeed = new ValueBinding<float>(BindGroupName, "actualSpeed", GetActualSpeed()));
            _IntervalTimer = IntervalTimer.ByMilliSeconds(500, () => { _actualSpeed.Update(GetActualSpeed()); });

            AddBinding(new TriggerBinding(BindGroupName, "refresh", Refresh));
            AddBinding(new TriggerBinding<float>(BindGroupName, "setSpeed", (v) => SelectedSpeed = v));
            AddBinding(new TriggerBinding<float>(BindGroupName, "selectSpeed", (n) =>
            {
                var oldSpeed = GetSelectedSpeed();
                var newSpeed = Mod.setting.Type switch
                {
                    Type.Doubled => SelectedSpeed * math.pow(2, n),
                    Type.Fixed => SelectedSpeed + (n * ((oldSpeed, n) switch
                    {
                        (_, 0) => 0, // No Change
                        (1, > 0) => Mod.setting.Step - 1, // FixedStep Mode is 0-based step. like 1 2 4 6 8. So when value == 1, add StepValue - 1 
                        (1, < 0) => Mod.setting.IfLessThanOne,
                        ( > 1, _) => Mod.setting.Step,
                        ( < 1, _) => Mod.setting.IfLessThanOne,
                        (var x1, var x2) => throw new Exception($"Unreachable: ({x1}, {x2})")
                    })),
                    var e => throw new Exception($"Invalid enum value {e}")
                };
                if (math.min(oldSpeed, newSpeed) < 1 && math.max(oldSpeed, newSpeed) > 1)
                {
                    // Stop once at 1x speed.
                    newSpeed = 1;
                }
                SelectedSpeed = math.clamp(newSpeed, 0, 8);
            }
          ));

            Mod.log.Info("UISystem OnCreate Done");
        }

        protected override void OnUpdate()
        {
            _IntervalTimer.Update(World.Time.DeltaTime);
             base.OnUpdate();
        }
    }
}
