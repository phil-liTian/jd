import { Keys, StateInfo, SideBarInfo, UserInfo, MallInfo, MallToDoListInfo, RolesInfo, MenusInfo } from '@/typedec/store'
import { RouteRecordRaw } from 'vue-router'

const getters = {
  sidebar: (state: Record<Keys, StateInfo>): SideBarInfo => state.app.sidebar,
  device: (state: Record<Keys, StateInfo>): string => state.app.device,
  env: (state: Record<Keys, StateInfo>): string => state.settings.env,
  env_show: (state: Record<Keys, StateInfo>): string => state.settings.env_show,
  routes: (state: Record<Keys, StateInfo>): Array<RouteRecordRaw> => state.permission.routes,
  routes_map: (state: Record<Keys, StateInfo>): RouteRecordRaw[] => state.permission.routes_map,
  token: (state: Record<Keys, StateInfo>): string => state.user.token,
  name: (state: Record<Keys, StateInfo>): string => state.user.name,
  menus: (state: Record<Keys, StateInfo>): MenusInfo => state.user.menus,
  appId: (state: Record<Keys, StateInfo>): string => state.user.appId,
  userType: (state: Record<Keys, StateInfo>): number => state.user.userType,
  mallInfo: (state: Record<Keys, StateInfo>): MallInfo => state.user.mallInfo,
  mallId: (state: Record<Keys, StateInfo>): number => state.user.mallId || Number(localStorage.getItem('mallId') || 0),
  userInfo: (state: Record<Keys, StateInfo>): UserInfo => state.user.userInfo,
  mallToDoList: (state: Record<Keys, StateInfo>): MallToDoListInfo[] => state.user.mallToDoList,
  siteId: (state: Record<Keys, StateInfo>): number => state.user.siteId,
  roles: (state: Record<Keys, StateInfo>): RolesInfo[] => state.user.roles,
  sysInfo: (state) => state.user.sysInfo,
}
export default getters
