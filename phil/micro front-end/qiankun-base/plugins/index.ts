import type { PluginOption } from "vite";
import { JSDOM } from "jsdom";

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

// const replaceSomeScript = (
//   document: Document,
//   findStr: string,
//   replaceStr: string = ""
// ) => {
//   const scripts = document.querySelectorAll("script");
//   scripts.forEach((script, i) => {
//     console.log("i", i);
//
//     if (script.textContent?.includes(findStr)) {
//       script.textContent = replaceStr;
//     }
//   });
// };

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

const htmlPlugin: PluginFn = (qiankunName, microOption = {}) => {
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
      moduleTags.forEach((moduleTag, i) => {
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
      console.log("output", output);
      return output;
    },
  };
};

export default htmlPlugin;
