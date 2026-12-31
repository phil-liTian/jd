import LayComponent from './src/laycomponent/index.vue';
import { setRouter } from './src/router';
import { error } from './src/utils/log'
import store from './src/store/index'
import './src/styles/index.scss'

const LayComponentPlugin = {
  version: '1.0.0',
  name: 'LayComponentPlugin',
  install(Vue, options = {}) {
    const {
      mpVersion = '2.1.0',
      appId = '',
      envConfig = {},
      constantRoutes = [], // 静态路由
      customPrefixUrl = '/api/pms',
      staticDefUrl = 'i1.mallcoo.cn',
    } = options
    Vue.component('LayComponent', LayComponent);
    
    // eventBus.on('mpVersion', mpVersion);
    // 设置mpVersion
    store.dispatch("app/setMpVersion", mpVersion);
    store.dispatch("app/setEnvConfig", envConfig);
    store.dispatch("app/setCustomPrefixUrl", customPrefixUrl);
    store.dispatch("app/setStaticDefUrl", staticDefUrl);
    
    // 这是初始化的appId, 如果appId发生变化, 需要重新设置
    
    if (!appId) {
      error('appId is required');
      return;
    }
    // // 设置appId
    store.dispatch("user/setAppId", appId);
    
    // 设置routes数据
    store.commit("permission/SET_ROUTES_MAP", constantRoutes);
  }
};

window.LayComponentPlugin = LayComponentPlugin;
window.setRouterHandler = setRouter;

