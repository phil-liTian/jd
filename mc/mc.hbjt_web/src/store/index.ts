// TODO: 解决 vuex 类型定义问题
// @ts-expect-error: Unable to find type definitions for vuex
import { createStore, type ModuleTree } from 'vuex'
import getters from './getters'

// TODO: 如果 @/typedec/store 模块存在，请取消注释下面这行，并删除 StateInfo 和 Keys 的类型定义
// import type { StateInfo, Keys } from "@/typedec/store";
type StateInfo = Record<string, unknown>
type Keys = string

const modulesFiles = import.meta.glob('./modules/**/*.ts', { eager: true })

const modules: ModuleTree<Record<Keys, StateInfo>> = Object.entries(modulesFiles).reduce(
  (modules: ModuleTree<Record<Keys, StateInfo>>, [modulePath, moduleExport]: [string, unknown]) => {
    let moduleName: string = modulePath.replace(/^\.\/(.*)\.\w+$/, '$1')
    moduleName = moduleName.split('/')[1]
    if (typeof moduleExport === 'object' && moduleExport !== null && 'default' in moduleExport) {
      modules[moduleName] = moduleExport.default as StateInfo
    }
    return modules
  },
  {}
)

const store = createStore({
  modules,
  getters,
})

export default store
