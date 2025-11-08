import { ModuleRegistryExtend } from "cs2/modding";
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

    selectedSpeed$.subscribe(requestRefresh);

    const left = (
      <>
        <Button
          focusKey="ADVANCED_SIMULATION_SPEEED_PREV_SPEED"
          className={classNames(styles.button, styles.buttonLeft)}
          onSelect={prevSpeed}
        >
          <Icon
            className={styles.icon}
            tinted
            src="coui://uil/Standard/ArrowLeftTriangle.svg"
          />
        </Button>
        <Divider />
      </>
    );
    const center = (
      <div className={styles.centerBox}>
        <span>{selectedSpeed}x</span>
        {displayActualSpeed && <span>({actualSpeed.toFixed(6)})</span>}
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
            src="coui://uil/Standard/ArrowRightTriangle.svg"
          />
        </Button>
      </>
    );
    return (
      <>
        <Component {...otherProps}>{children}</Component>
        <div className={classNames(fieldStyles.field, styles.simSpeedControls, {[styles.paused]: paused})}>
          {!displayOnlyMode && left}
          {center}
          {!displayOnlyMode && right}
        </div>
      </>
    );
  };