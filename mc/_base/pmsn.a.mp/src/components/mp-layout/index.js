import LayComponent from './laycomponent';
import setRouter from './router'
import $store from './store/index'

export default {
  install (Vue, options) {
    $store.commit('app/SETPROPOPTIONS', options.propOptions)
    $store.commit('permission/SET_ROUTELIST', options.router.options.routes)
    setRouter(options.router, options.menu_data, options.beforeEachCallback)
    Vue.component('LayComponent', LayComponent)
  }
}