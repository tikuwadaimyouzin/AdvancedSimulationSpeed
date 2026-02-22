import { ModRegistrar } from "cs2/modding";
import { AdvancedTimeControls } from "mods/simSpeedComponent";


const register: ModRegistrar = (moduleRegistry) => {
  
    moduleRegistry.extend(
    "game-ui/game/components/toolbar/bottom/time-controls/time-controls.tsx",
    "TimeControls",
    AdvancedTimeControls
  );
  
  
  
  moduleRegistry.extend(
    "game-ui/game/components/toolbar/bottom/time-controls/time-controls-new.tsx",
    "TimeControlsNew",
    AdvancedTimeControls
  );
}

export default register;
