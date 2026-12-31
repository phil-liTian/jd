const getters = {
  sidebar: state => state.app.sidebar,
  device: state => state.app.device,
  token: state => state.user.token,
  name: state => state.user.name,
  menus: state => state.user.menus,
  appId: state => state.user.appId,
  userType: state => state.user.userType,
  mallInfo: state => state.user.mallInfo,
  mallToDoList: state => state.user.mallToDoList,
  siteId: state => state.user.siteId,
  roles: state => state.user.roles,
  env: state => state.settings.env,
  env_show: state => state.settings.env_show,
  permission_routes: state => state.permission.routes,
  routes_map: state => state.permission.routes_map,
  isInsideWechat: () => {
    // 是否在微信环境中
    return window.isInsideWechat
  },
  isInsideMcApp: () => {
    // 是否在猫酷APP
    let flag = false
    const params = new URL(window.location.href).searchParams
    const _type = params.get('_type')
    if ((_type === '2' && window?.webkit) || window?.MallcooJavaScriptInterface) {
      flag = true
    }
    return flag
  },
  isInsideMcApp_Android: () => {
    // 是否在猫酷APP android中
    let flag = false
    // const params = new URL(window.location.href).searchParams
    if (window?.MallcooJavaScriptInterface) {
      flag = true
    }
    return flag
  },
  isInsideMcApp_Ios: () => {
    // 是否在猫酷APP ios中
    let flag = false
    const params = new URL(window.location.href).searchParams
    const _type = params.get('_type')
    if (_type === '2' && window?.webkit) {
      flag = true
    }
    return flag
  },
}
export default getters
