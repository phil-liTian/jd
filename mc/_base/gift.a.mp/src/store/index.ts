import { createStore } from "vuex";
import type { ModuleTree } from "vuex";
import type { StateInfo, Keys } from "@/typedec/store";
import getters from "./getters";

const modulesFiles = import.meta.globEager('./modules/**/*.ts');

const modules: ModuleTree<Record<Keys, StateInfo>> = Object.keys(modulesFiles)
  .reduce((modules: ModuleTree<Record<Keys, StateInfo>>, modulePath: any) => {

    let moduleName: string = modulePath.replace(/^\.\/(.*)\.\w+$/, "$1");
    moduleName = moduleName.split('/')[1]
    const value = modulesFiles[modulePath];
    modules[moduleName] = value.default;
    return modules;
  }, {});

const store = createStore({
  modules,
  getters,
});

export default store;
