import type { Keys, StateInfo, SideBarInfo, UserInfo, MallInfo, MallToDoListInfo, RolesInfo, MenusInfo, ResmemberPoolsInfo } from '@/typedec/store'
import type { RouteRecordRaw } from 'vue-router'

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
  sysInfo: (state: any): any => state.user.sysInfo,
  appId: (state: Record<Keys, StateInfo>): string => state.user.appId,
  userType: (state: Record<Keys, StateInfo>): number => state.user.userType,
  mallInfo: (state: Record<Keys, StateInfo>): MallInfo => state.user.mallInfo,
  mallId: (state: Record<Keys, StateInfo>): number => state.user.mallId,
  groupId: (state: Record<Keys, StateInfo>): number => state.user.groupId,
  shopId: (state: Record<Keys, StateInfo>): number => state.user.shopId,
  mallConfig: (state: Record<Keys, StateInfo>): any => state.user.mallConfig,
  userInfo: (state: Record<Keys, StateInfo>): UserInfo => state.user.userInfo,
  memberPools: (state: Record<Keys, StateInfo>): ResmemberPoolsInfo => state.user.memberPools,
  mallToDoList: (state: Record<Keys, StateInfo>): MallToDoListInfo[] => state.user.mallToDoList,
  siteId: (state: Record<Keys, StateInfo>): number => state.user.siteId,
  roles: (state: Record<Keys, StateInfo>): RolesInfo[] => state.user.roles,
}

export default getters
