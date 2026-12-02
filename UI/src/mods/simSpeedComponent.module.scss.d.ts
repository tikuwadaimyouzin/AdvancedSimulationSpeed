export type Styles = {
  simSpeedControls: string;
  legacy: string;
  button: string;
  buttonLeft: string;
  buttonRight: string;
  centerBox: string;
  content: string;
  icon: string;
  iconRotated: string;
  legacyText: string;
  fitMode: string;
  paused: string;
};

export type ClassNames = keyof Styles;

declare const styles: Styles;

export default styles;
