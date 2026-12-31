import { Keys, StateInfo, SideBarInfo, UserInfo, MallInfo, MallToDoListInfo, RolesInfo, MenusInfo } from '@/typedec/store'
import { RouteRecordRaw } from 'vue-router'

const getters = {
  sidebar: (state: any): any => state.app.sidebar,
  device: (state: any): any => state.app.device,
  token: (state: any): any => state.user.token,
  name: (state: any): any => state.user.name,
  menus: (state: any): any => state.user.menus,
  sysInfo: (state: any): any => state.user.sysInfo,
  appId: (state: any): any => state.user.appId,
  userType: (state: any): any => state.user.userType,
  mallInfo: (state: any): object => state.user.mallInfo,
  mallId: (state: any): number => state.user.mallId,
  userInfo: (state: any): any => state.user.userInfo,
  mallToDoList: (state: any): any => state.user.mallToDoList,
  siteId: (state: any): any => state.user.siteId,
  roles: (state: any): any => state.user.roles,
  env: (state: any): any => state.settings.env,
  env_show: (state: any): any => state.settings.env_show,
  permission_routes: (state: any): any => state.permission.routes,
  routes_map: (state: any): any => state.permission.routes_map,
}
export default getters
