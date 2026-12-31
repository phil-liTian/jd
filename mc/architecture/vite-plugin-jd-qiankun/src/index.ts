import type { PluginOption } from "vite";

// 检查是否在浏览器环境中
const isBrowser =
  typeof window !== "undefined" && typeof document !== "undefined";

// 动态导入jsdom，避免在浏览器环境中报错
let JSDOM: any = null;
if (!isBrowser) {
  import("jsdom")
    .then((module) => {
      JSDOM = module.JSDOM;
    })
    .catch(() => {
      // 在浏览器环境中忽略jsdom导入错误
    });
}

const createQiankunHelper = (qiankunName: string) => `
  const createDeffer = (hookName) => {
    const d = new Promise((resolve, reject) => {
      window.proxy && (window.proxy[\`vite\${hookName}\`] = resolve)
    })
    return props => d.then(fn => fn(props));
  }
  const bootstrap = createDeffer('bootstrap');
  const mount = createDeffer('mount');
  const unmount = createDeffer('unmount');
  const update = createDeffer('update');

  ;(global => {
    global.qiankunName = '${qiankunName}';
    global['${qiankunName}'] = {
      bootstrap,
      mount,
      unmount,
      update
    };
  })(window);
`;

const createImportFinallyResolve = (qiankunName: string) => {
  return `
    const qiankunLifeCycle = window.moudleQiankunAppLifeCycles && window.moudleQiankunAppLifeCycles['${qiankunName}'];
    if (qiankunLifeCycle) {
      window.proxy.vitemount((props) => qiankunLifeCycle.mount(props));
      window.proxy.viteunmount((props) => qiankunLifeCycle.unmount(props));
      window.proxy.vitebootstrap(() => qiankunLifeCycle.bootstrap());
      window.proxy.viteupdate((props) => qiankunLifeCycle.update(props));
    }
  `;
};

export type MicroOption = {
  useDevMode?: boolean;
};
type PluginFn = (
  qiankunName: string,
  microOption?: MicroOption
) => PluginOption;

const qiankun: PluginFn = (qiankunName, microOption = {}) => {
  // 检查是否在浏览器环境中运行
  if (isBrowser) {
    throw new Error(
      "vite-plugin-jd-qiankun is a Vite plugin and should only be used in Node.js environment (Vite build/development server). " +
        "It cannot be used directly in browser environments. " +
        "If you need to use Qiankun lifecycle functions in browser, import them from './helpers' instead."
    );
  }

  let isProduction: boolean;
  let base = "";

  const module2DynamicImport = (scriptElement: HTMLScriptElement) => {
    if (!scriptElement) {
      return;
    }
    const moduleSrc = scriptElement.getAttribute("src");
    let appendBase = "";
    if (microOption.useDevMode && !isProduction) {
      appendBase =
        "(window.proxy ? (window.proxy.__INJECTED_PUBLIC_PATH_BY_QIANKUN__ + '..') : '') + ";
    }
    scriptElement.removeAttribute("src");
    scriptElement.removeAttribute("type");
    scriptElement.textContent = `import(${appendBase}'${moduleSrc}')`;
    return scriptElement;
  };

  return {
    name: "qiankun-html-transform",
    configResolved(config) {
      isProduction = config.command === "build" || config.isProduction;
      base = config.base;
    },

    configureServer(server) {
      return () => {
        server.middlewares.use((req, res, next) => {
          if (isProduction || !microOption.useDevMode) {
            next();
            return;
          }
          const originalEnd = res.end.bind(res);
          res.end = (...args: any[]) => {
            let [htmlStr, ...rest] = args;
            if (typeof htmlStr === "string") {
              const dom = new JSDOM(htmlStr);
              const document = dom.window.document;
              const clientScript = document.querySelector(
                `script[src="${base}@vite/client"]`
              );
              if (clientScript) {
                module2DynamicImport(clientScript as HTMLScriptElement);
              }
              htmlStr = dom.serialize();
            }
            return originalEnd(htmlStr, ...rest);
          };
          next();
        });
      };
    },
    transformIndexHtml(html: string) {
      const dom = new JSDOM(html);
      const document = dom.window.document;
      const moduleTags = document.querySelectorAll(
        'body script[type=module], head script[crossorigin=""]'
      );
      if (!moduleTags || !moduleTags.length) {
        return;
      }
      const len = moduleTags.length;
      moduleTags.forEach((moduleTag: Element, i: number) => {
        const scriptElement = module2DynamicImport(
          moduleTag as HTMLScriptElement
        );
        if (len - 1 === i && scriptElement) {
          scriptElement.textContent = `${
            scriptElement.textContent
          }.finally(() => {
            ${createImportFinallyResolve(qiankunName)}
          })`;
        }
      });
      const helperScript = document.createElement("script");
      helperScript.textContent = createQiankunHelper(qiankunName);
      document.body.appendChild(helperScript);
      const output = dom.serialize();
      return output;
    },
  };
};

export default qiankun;
export { qiankun };

// Re-export helpers for external usage
export * from "./helpers";


