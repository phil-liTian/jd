import LayComponent from './src/laycomponent';
import setRouter from './src/router'
import $store from './src/store/index'
// export { LayComponent }
export default {
  install (Vue, options) {
    $store.commit('app/SETPROPOPTIONS', options.propOptions)
    $store.commit('permission/SET_ROUTELIST', options.router.options.routes)
    // $store.commit('permission/SET_ROUTELIST', options.constantRoutes)
    setRouter(options.router, options.menu_data, options.beforeEachCallback)
    Vue.component('LayComponent', LayComponent)
  }
}