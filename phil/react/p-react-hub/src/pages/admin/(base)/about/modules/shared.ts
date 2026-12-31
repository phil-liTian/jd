export type CardInfo = {
  content: PkgVersionInfo[];
  title: string;
};

export interface PkgVersionInfo {
  label: string;
  name: string;
  render?: (record: PkgVersionInfo) => React.ReactNode;
}
