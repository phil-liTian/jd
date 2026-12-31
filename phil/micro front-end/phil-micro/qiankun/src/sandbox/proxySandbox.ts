import { SandBox, SandBoxType } from "../interface";

type FakeWindow = Window & Record<PropertyKey, any>;
const rawObjectDefineProperty = Object.defineProperty;
function createFakeWindow(globalContext: Window, speedy?: boolean) {
  const propertiesWithGetter = new Map<PropertyKey, boolean>();
  const fakeWindow = {} as FakeWindow;

  // Object.getOwnPropertyNames(globalContext) 1241
  const a = Object.getOwnPropertyNames(globalContext)
    .filter((p) => {
      const descriptor = Object.getOwnPropertyDescriptor(globalContext, p);
      return !descriptor?.configurable;
    })
    // ['Infinity', 'NaN', 'undefined', 'window', 'document', 'location', 'top', 'chrome']
    .forEach((p) => {
      const descriptor = Object.getOwnPropertyDescriptor(globalContext, p);
      if (descriptor) {
        const hasGetter = Object.prototype.hasOwnProperty.call(
          descriptor,
          "get"
        );

        if (
          p === "top" ||
          p === "parent" ||
          p === "self" ||
          p === "window" ||
          // window.document is overwriting in speedy mode
          (p === "document" && speedy)
        ) {
          descriptor.configurable = true;
          if (!hasGetter) {
            descriptor.writable = true;
          }
        }

        if (hasGetter) propertiesWithGetter.set(p, true);
        rawObjectDefineProperty(fakeWindow, p, Object.freeze(descriptor));
      }
    });

  // console.log("a", a);

  return {
    fakeWindow,
    propertiesWithGetter,
  };
}

export default class ProxySandbox implements SandBox {
  name: string;
  type: SandBoxType;
  proxy: WindowProxy;
  globalContext: typeof window;
  sandboxRunning = true;
  private document = document;
  constructor(name, globalContext = window, opts?: { speedy: boolean }) {
    console.log("name", name, globalContext);
    this.name = name;
    this.globalContext = globalContext;
    this.type = SandBoxType.Proxy;
    const { speedy } = opts || {};
    const { fakeWindow, propertiesWithGetter } = createFakeWindow(
      globalContext,
      speedy
    );

    const proxy = new Proxy(fakeWindow, {
      get(target, p) {
        console.log("p", p);

        const actualTarget = propertiesWithGetter.has(p)
          ? globalContext
          : p in target
          ? target
          : globalContext;
        const value = actualTarget[p];

        return value;
      },
    });

    this.proxy = proxy;
  }

  public patchDocument(doc: Document) {
    this.document = doc;
  }
  active() {}
  inactive() {}
}
