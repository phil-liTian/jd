import { SandBox } from "src/interface";
import ProxySandbox from "./proxySandbox";
import SnapshotSandbox from "./snapshotSandbox";

export { css } from "./patchers";

export function createSandboxContainer(
  appName: string,
  globalContext?: typeof window,
  speedySandBox?: boolean
) {
  let sandbox: SandBox;

  if (window.Proxy) {
    sandbox = new ProxySandbox(appName, globalContext, {
      speedy: speedySandBox ?? true,
    });
  } else {
    sandbox = new SnapshotSandbox(appName);
  }

  return {
    instance: sandbox,
  };
}
