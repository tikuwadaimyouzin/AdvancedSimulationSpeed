import { ModuleRegistryExtend } from "cs2/modding";
import { useEffect } from "react";
import { useValue, bindValue, trigger } from "cs2/api";
import { Button, Icon } from "cs2/ui";
import { time } from "cs2/bindings";
import { getModuleComponent, getModuleClasses } from "../mods/utils/utils";
import styles from "./simSpeedComponent.module.scss";
import mod from "../../mod.json";
import classNames from "classnames";

const toolbarFieldPath =
  "game-ui/game/components/toolbar/components/field/field.tsx";
const fieldStyles = getModuleClasses<{ field: any; content: any }>(
  "game-ui/game/components/toolbar/components/field/field.module.scss",
);
const Divider = getModuleComponent(toolbarFieldPath, "Divider");

// When pausing, time.simulationSpeed$ returns `m_SpeedBeforePause`.
// But we want raw selectedSpeed value. So use another binding.
const selectedSpeed$ = bindValue<number>(mod.id, "selectedSpeed");
const displayActualSpeed$ = bindValue<boolean>(mod.id, "displayActualSpeed");
const displayOnlyMode$ = bindValue<boolean>(mod.id, "displayOnlyMode");
const actualSpeed$ = bindValue<number>(mod.id, "actualSpeed");
const decimalPlaces$ = bindValue<number>(mod.id, "decimalPlaces");
const legacyUI$ = bindValue<boolean>(mod.id, "legacyUI");
const selectSpeed = (x: number) => trigger(mod.id, "selectSpeed", x);
const nextSpeed = selectSpeed.bind(null, 1);
const prevSpeed = selectSpeed.bind(null, -1);
const requestRefresh = () => trigger(mod.id, "refresh");

export const AdvancedTimeControls: ModuleRegistryExtend =
  (Component) => (props) => {
    const { children, ...otherProps } = props || {};

    const selectedSpeed = useValue(selectedSpeed$);
    const actualSpeed = useValue(actualSpeed$);
    const displayOnlyMode = useValue(displayOnlyMode$);
    const displayActualSpeed = useValue(displayActualSpeed$);
    const paused = useValue(time.simulationPaused$);
    const decimalPlaces = useValue(decimalPlaces$);
    const legacyUI = useValue(legacyUI$);
    useEffect(() => {
      const subscription = selectedSpeed$.subscribe(requestRefresh);
      return () => subscription.dispose();
    }, []);

    
function formatNumber(value: number, decimals: number) {
  const d =
    Number.isFinite(decimals) && !Number.isNaN(decimals)
      ? Math.max(0, Math.min(20, Math.floor(decimals)))
      : 6;
  if (!Number.isFinite(value)) return "0";
  return value.toFixed(d);
}

const playSrc = "Media/Glyphs/SimulationPlay.svg"

    
    const left = (
      <>
        <Button
          focusKey="ADVANCED_SIMULATION_SPEEED_PREV_SPEED"
          className={classNames(styles.button, styles.buttonLeft)}
          onSelect={prevSpeed}
        >
          <Icon
            className={classNames(styles.icon, {[styles.iconRotated]: !legacyUI})}
            tinted
            src={legacyUI ? "coui://uil/Standard/ArrowLeftTriangle.svg" : "Media/Glyphs/SimulationPlay.svg"}
          />
        </Button>
        <Divider />
      </>
    );
    const center = (
      <div className={styles.centerBox}>
          <>
            <span>{selectedSpeed}x</span>
            {displayActualSpeed && <span className={styles.fitMode}>({formatNumber(actualSpeed, decimalPlaces)})</span>}
          </>
      </div>
    );
    const right = (
      <>
        <Divider />
        <Button
          focusKey="ADVANCED_SIMULATION_SPEEED_NEXT_SPEED"
          className={classNames(styles.button, styles.buttonRight)}
          onSelect={nextSpeed}
        >
          <Icon
            className={styles.icon}
            tinted
            src={legacyUI ? "coui://uil/Standard/ArrowRightTriangle.svg" : "Media/Glyphs/SimulationPlay.svg"}
          />
        </Button>
      </>
    );
    return (
      <>
        <Component {...otherProps}>{children}</Component>
        <div className={classNames(styles.simSpeedControls, {[fieldStyles.field]: legacyUI, [styles.paused]: paused, [styles.legacy]: legacyUI})}>
          {!displayOnlyMode && left}
          {center}
          {!displayOnlyMode && right}
        </div>
      </>
    );
  };
