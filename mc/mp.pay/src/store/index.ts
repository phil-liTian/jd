import { createStore, ModuleTree } from 'vuex'
import { StateInfo, Keys } from '@/typedec/store'
import getters from './getters'

// 动态导入所有模块
const modules: ModuleTree<Record<Keys, StateInfo>> = {}

// 使用import.meta.glob来动态导入模块（Vite特有功能）
const moduleFiles = (import.meta as any).glob('./modules/*.ts', { eager: true })

Object.keys(moduleFiles).forEach((path) => {
  const moduleName = path.replace(/^\.\/modules\/(.*)\.\w+$/, '$1')
  const module = moduleFiles[path] as { default: any }
  modules[moduleName] = module.default
})

const store = createStore({
  modules,
  getters,
})

export default store
