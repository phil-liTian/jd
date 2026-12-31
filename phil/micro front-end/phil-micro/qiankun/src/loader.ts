/*
 * @Author: phil
 * @Date: 2025-10-24 10:14:59
 */
import { LifeCycles, ParcelConfigObject } from "single-spa";
import { mergeWith, forEach } from "lodash";
import {
  FrameworkConfiguration,
  HTMLContentRender,
  LoadableApp,
  ObjectType,
  LifeCycleFn,
} from "./interface";
import { createSandboxContainer, css } from "./sandbox/index";
import { importEntry } from "import-html-entry";
import {
  getContainer,
  getDefaultTplWrapper,
  isEnableScopedCSS,
  toArray,
  validateExportLifecycle,
} from "./utils";
import getAddOns from "./addons";
import { QiankunError } from "./error";

const rawAppendChild = HTMLElement.prototype.appendChild;
export type ParcelConfigObjectGetter = (
  remountContainer?: string | HTMLElement
) => ParcelConfigObject;

const supportShadowDOM =
  !!document.head.attachShadow || !!(document.head as any).createShadowRoot;
function createElement(
  appContent: string,
  strictStyleIsolation: boolean,
  scopedCSS: boolean,
  appInstanceId: string
) {
  const containerElement = document.createElement("div");
  containerElement.innerHTML = appContent;
  const appElement = containerElement.firstChild as HTMLElement;
  if (strictStyleIsolation) {
    if (!supportShadowDOM) {
      console.warn(
        "[qiankun]: As current browser not support shadow dom, your strictStyleIsolation configuration will be ignored!"
      );
    } else {
      const { innerHTML } = appElement;
      appElement.innerHTML = "";
      let shadow: ShadowRoot;

      if (appElement.attachShadow) {
        shadow = appElement.attachShadow({ mode: "open" });
      } else {
        // createShadowRoot was proposed in initial spec, which has then been deprecated
        shadow = (appElement as any).createShadowRoot();
      }
      shadow.innerHTML = innerHTML;
    }
  }

  if (scopedCSS) {
    const attr = appElement.getAttribute(css.QiankunCSSRewriteAttr);
    if (!attr) {
      appElement.setAttribute(css.QiankunCSSRewriteAttr, appInstanceId);
    }

    const styleNodes = appElement.querySelectorAll("style") || [];

    forEach(styleNodes, (stylesheetElement: HTMLStyleElement) => {
      css.process(appElement!, stylesheetElement, appInstanceId);
    });
  }

  return appElement;
}

function getRender(
  appInstanceId: string,
  appContent: string,
  legacyRender?: HTMLContentRender
) {
  const render = ({ element, loading, container }) => {
    if (legacyRender) {
      return;
    }

    const containerElement = getContainer(container!);
    if (containerElement && !containerElement.contains(element)) {
      if (element) {
        rawAppendChild.call(containerElement, element);
      }
    }
  };

  return render;
}

function execHooksChain<T extends ObjectType>(
  hooks: Array<LifeCycleFn<T>>,
  app: LoadableApp<T>,
  global = window
): Promise<any> {
  if (hooks.length) {
    return hooks.reduce(
      (chain, hook) => chain.then(() => hook(app, global)),
      Promise.resolve()
    );
  }

  return Promise.resolve();
}

function getLifecyclesFromExports(
  scriptExports: LifeCycles<any>,
  appName: string
): any {
  if (validateExportLifecycle(scriptExports)) {
    return scriptExports;
  }
  throw new QiankunError(
    `You need to export lifecycle functions in ${appName} entry`
  );
}

function getAppWrapperGetter(
  appInstanceId: string,
  strictStyleIsolation: boolean,
  elementGetter: () => HTMLElement | null
) {
  const element = elementGetter();

  if (strictStyleIsolation && supportShadowDOM) {
    return element?.shadowRoot;
  }

  return element;
}

export async function loadApp<T extends ObjectType>(
  app: LoadableApp<T>,
  configuration: FrameworkConfiguration = {}
) {
  const { entry, name: appName } = app;
  const appInstanceId = appName;

  const {
    sandbox = true,
    globalContext = window,
    ...importEntryOpts
  } = configuration;

  const { template, getExternalScripts, execScripts, assetPublicPath } =
    await importEntry(entry, importEntryOpts);

  console.log("getExternalScripts", getExternalScripts);
  // await getExternalScripts();

  const appContent = getDefaultTplWrapper(appInstanceId, sandbox)(template);

  const strictStyleIsolation =
    typeof sandbox === "object" && !!sandbox.strictStyleIsolation;

  const scopedCSS = isEnableScopedCSS(sandbox);

  let initialAppWrapperElement = createElement(
    appContent,
    strictStyleIsolation,
    scopedCSS,
    appInstanceId
  );

  const initialContainer = "container" in app ? app.container : undefined;
  const legacyRender = "render" in app ? app.render : undefined;
  const render = getRender(appInstanceId, appContent, legacyRender);

  render({
    element: initialAppWrapperElement,
    loading: true,
    container: initialContainer,
  });

  let global = globalContext;
  const useLooseSandbox = typeof sandbox === "object" && !!sandbox.loose;

  let sandboxContainer;
  if (sandbox) {
    console.log("sandbox", sandbox);
    if (sandbox) {
      sandboxContainer = createSandboxContainer(appInstanceId);

      // global = sandboxContainer.instance.proxy as typeof window;
    }
  }

  const { beforeLoad = [] } = mergeWith({}, getAddOns(global, assetPublicPath));
  await execHooksChain(toArray(beforeLoad), app, global);

  const scriptExports: any = await execScripts(
    global,
    sandbox && useLooseSandbox,
    {
      scopedGlobalVariables: [],
    }
  );

  const { mount } = getLifecyclesFromExports(scriptExports, appName);

  const parcelConfigGetter: ParcelConfigObjectGetter = (rootmountContainer) => {
    let appWrapperElement: HTMLElement | null;
    let appWrapperGetter: ReturnType<typeof getAppWrapperGetter>;
    const parcelConfig: ParcelConfigObject = {
      bootstrap: [],
      mount: [
        async () => {
          appWrapperElement = initialAppWrapperElement;
          appWrapperGetter = getAppWrapperGetter(
            appInstanceId,
            strictStyleIsolation,
            () => appWrapperElement
          );
        },

        async (props) => mount({ ...props, container: appWrapperGetter }),
      ],
      unmount: [],
    };

    return parcelConfig;
  };

  return parcelConfigGetter;
}
