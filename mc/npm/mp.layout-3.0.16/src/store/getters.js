const getters = {
  propOptions: state => state.app.propOptions,
  sidebar: state => state.app.sidebar,
  device: state => state.app.device,
  token: state => state.user.token,
  name: state => state.user.name,
  menus: state => state.user.menus,
  sysInfo: (state) => state.user.sysInfo,
  menusKey: (state) => state.user.menusKey,
  originmenus: (state) => state.user.originmenus,
  appId: state => state.user.appId,
  userType: state => state.user.userType,
  mallInfo: state => state.user.mallInfo,
  mallId: state => state.user.mallId,
  userInfo: state => state.user.userInfo,
  mallToDoList: state => state.user.mallToDoList,
  siteId: state => state.user.siteId,
  roles: state => state.user.roles,
  env: state => state.settings.env,
  env_show: state => state.settings.env_show,
  permission_routes: state => state.permission.routes,
  routes_map: state => state.permission.routes_map
};
export default getters;
