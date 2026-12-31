import { createStore } from 'vuex'
import getters from './getters'

const modulesFiles: any = import.meta.glob('./modules/**/*.ts', {eager: true})

const modules: any = Object.keys(modulesFiles).reduce((modules: any, modulePath) => {
  let moduleName: string = modulePath.replace(/^\.\/(.*)\.\w+$/, '$1')
  moduleName = moduleName.split('/')[1]
  const value = modulesFiles[modulePath]
  modules[moduleName] = value.default
  return modules
}, {})

const store = createStore({
  modules,
  getters,
})

export default store
