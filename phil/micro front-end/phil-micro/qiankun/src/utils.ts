/*
 * @Author: phil
 * @Date: 2025-10-24 10:29:31
 */
import { snakeCase, isFunction } from "lodash";
import { FrameworkConfiguration } from "./interface";
import { version } from "./version";

export const qiankunHeadTagName = "qiankun-head";

export function getDefaultTplWrapper(
  name: string,
  sandboxOpts: FrameworkConfiguration["sandbox"]
) {
  return (tpl: string) => {
    let tplWithSimulatedHead: string;

    if (tpl.indexOf("<head>") !== -1) {
      // We need to mock a head placeholder as native head element will be erased by browser in micro app
      tplWithSimulatedHead = tpl
        .replace("<head>", `<${qiankunHeadTagName}>`)
        .replace("</head>", `</${qiankunHeadTagName}>`);
    } else {
      // Some template might not be a standard html document, thus we need to add a simulated head tag for them
      tplWithSimulatedHead = `<${qiankunHeadTagName}></${qiankunHeadTagName}>${tpl}`;
    }

    return `<div id="${getWrapperId(
      name
    )}" data-name="${name}" data-version="${version}" data-sandbox-cfg=${JSON.stringify(
      sandboxOpts
    )}>${tplWithSimulatedHead}</div>`;
  };
}

export function getContainer(
  container: string | HTMLElement
): HTMLElement | null {
  return typeof container === "string"
    ? document.querySelector(container)
    : container;
}

export function getWrapperId(name: string) {
  return `__qiankun_microapp_wrapper_for_${snakeCase(name)}__`;
}

export function validateExportLifecycle(exports: any) {
  const { bootstrap, mount, unmount } = exports ?? {};
  return isFunction(bootstrap) && isFunction(mount) && isFunction(unmount);
}

export function toArray<T>(array: T | T[]): T[] {
  return Array.isArray(array) ? array : [array];
}

export function isEnableScopedCSS(sandbox: FrameworkConfiguration["sandbox"]) {
  if (typeof sandbox !== "object") {
    return false;
  }

  if (sandbox.strictStyleIsolation) {
    return false;
  }

  return !!sandbox.experimentalStyleIsolation;
}
