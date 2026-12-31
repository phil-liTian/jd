import { createStore, ModuleTree } from "vuex";
import { StateInfo, Keys } from "@/typedec/store";
import getters from "./getters";

// const modulesFiles = import.meta.globEager('./modules/**/*.ts');
const modulesFiles = require.context("./modules", true, /\.ts$/);

const modules: ModuleTree<Record<Keys, StateInfo>> = modulesFiles
  .keys()
  .reduce((modules: ModuleTree<Record<Keys, StateInfo>>, modulePath) => {
    //console.log(modules);
    const moduleName: string = modulePath.replace(/^\.\/(.*)\.\w+$/, "$1");
    const value = modulesFiles(modulePath);
    modules[moduleName] = value.default;
    return modules;
  }, {});

const store = createStore({
  modules,
  getters,
});

export default store;
