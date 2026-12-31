
export const getters = {
  sidebar: state => state.app.sidebar,
  appId: state => state.user.appId,
  mpVersion: state => state.app.mpVersion,
  customPrefixUrl: state => state.app.customPrefixUrl,
  staticDefUrl: state => state.app.staticDefUrl,
  menus: state => state.user.menus,
  envConfig: state => state.app.envConfig,
  VUE_APP_LOCAL: state => state.app.envConfig.VUE_APP_LOCAL,
  VUE_APP_BASE_API: state => '/api' || state.app.envConfig.VUE_APP_BASE_API,
  VUE_APP_PIC_ROOT: state => state.app.envConfig.VUE_APP_PIC_ROOT,
  userInfo: state => state.user.userInfo,
  userName: state => state.user.name,
  sysInfo: state => state.user.sysInfo,
  mallInfo: state => state.user.mallInfo,
  roles: state => state.user.roles,
  routes_map: state => state.permission.routes_map,
}
