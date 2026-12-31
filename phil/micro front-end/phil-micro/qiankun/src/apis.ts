import { noop } from "lodash";
import { registerApplication, start as startSingleSpa } from "single-spa";
import {
  FrameworkLifeCycles,
  ObjectType,
  RegistrableApp,
  FrameworkConfiguration,
} from "./interface";
import { loadApp } from "./loader";
import { toArray } from "./utils";

/*
 * @Author: phil
 * @Date: 2025-10-24 10:01:57
 */

let microApps: Array<RegistrableApp<Record<string, unknown>>> = [];
export let frameworkConfiguration: FrameworkConfiguration = {};

export function registerMicroApps<T extends ObjectType>(
  apps: Array<RegistrableApp<T>>,
  lifeCycles?: FrameworkLifeCycles<T>
) {
  const unregisteredApps = apps.filter(
    (app) => !microApps.some((registeredApp) => registeredApp.name === app.name)
  );
  microApps = [...microApps, ...unregisteredApps];

  unregisteredApps.forEach((app) => {
    const { name, activeRule, loader = noop, props, ...appConfig } = app;

    registerApplication({
      name,
      app: async () => {
        const { mount, ...otherMicroAppConfigs } = (
          await loadApp({ name, props, ...appConfig }, frameworkConfiguration)
        )();

        return {
          mount: [...toArray(mount)],
          ...otherMicroAppConfigs,
        };
      },
      activeWhen: activeRule,
      customProps: props,
    });
  });
}

export function start(opt) {
  frameworkConfiguration = { sandbox: true, ...opt };
  startSingleSpa();
}
