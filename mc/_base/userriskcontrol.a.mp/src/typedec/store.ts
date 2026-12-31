import type { RouteRecordRaw } from 'vue-router'

export type Keys = 'app' | 'permission' | 'settings' | 'user'

export interface SideBarInfo {
  opened: boolean
  withoutAnimation: boolean
}

export interface ResPermissionInfo {
  e: string
  m: number
  d: RolesInfo[]
}
/**
 * @Author: fdb
 * @Date: 2021-11-19 16:20:33
 * @Desc: 获取用户信息
 */
export interface ResUserInfo {
  e: string
  m: number
  d: UserInfo
}
export interface ResUserInfo {
  e: string
  m: number
  d: UserInfo
}

/**
 * @Author: fdb
 * @Date: 2021-11-19 16:11:48
 * @Desc: 获取项目信息返回数据
 * @Params: 获取项目信息返回数据
 */
export interface ResBasicInfo {
  e: string
  m: number
  d: {
    CustomerServiceUrl: string
    MallInfo: MallInfo
    MallToDoList: MallToDoListInfo[]
    UserInfo: UserInfo
    MenuList: MenuItemInfo[]
  }
}

/**
 * @Author: fdb
 * @Date: 2021-11-19 15:47:50
 * @Desc: 获取菜单接口返回数据
 */
export interface ResMenuInfo {
  e: string
  m: number
  d: {
    AppId: number
    SiteID: number
    PlatFromName: string
    MenuList: MenuItemInfo[]
  }
}
/**
 * @Author: fdb
 * @Date: 2021-11-19 15:31:40
 * @Desc: 获取菜单的提交参数
 */
export interface MenuDataInfo {
  AppID: string
  SiteID: number
  GroupID: number
  SubGroupID: number
  MallID: number
  ShopID: number
}

/**
 * @Author: fdb
 * @Date: 2021-11-19 15:12:29
 * @Desc: 左边菜单显示的数据
 */
export interface MenuItemInfo {
  URL: string
  Title: string
  Target: string
  SiteID: string
  PermissionName: string
  IsDisPlay: boolean
  ID: number
  GroupID: string
  ChildMenuList: MenuItemInfo[]
}

/**
 * @Author: fdb
 * @Date: 2021-11-19 15:12:56
 * @Desc:  菜单数据
 */
export interface MenusInfo {
  [propName: string]: MenuItemInfo[]
}
export interface ResmemberPoolsInfo {
  [propName: string]: memberPoolsInfoItem[]
}
export interface memberPoolsInfoItem {
  businessType: unknown
  createTime: string
  groupId: unknown
  id: unknown
  name: string
  remark: unknown
}
//权限点
export interface RolesInfo {
  ID: number
  SiteID: number
  Name: string
}

/**
 * @Author: fdb
 * @Date: 2021-11-19 11:10:41
 * @Desc: router里的页面路由配置信息
 */
export interface RoutesInfo {
  path: string
  redirect?: string
  [propName: string]: any
}

/**
 * @Author: fdb
 * @Date: 2021-11-19 10:49:24
 * @Desc: 页面信息 （path,title等）
 */
export interface Routes_mapInfo {
  path: string
  name: string
  meta: { title: string; [propName: string]: string | boolean }
}

/**
 * @Author: fdb
 * @Date: 2021-11-19 10:47:53
 * @Desc: 待办事项
 */
export interface MallToDoListInfo {
  Count: number
  Url: number
  Name: string
}

/**
 * @Author: fdb
 * @Date: 2021-11-19 10:43:35
 * @Desc: 用户信息
 */
export interface UserInfo {
  ID: number
  NickName: string
  Name: string
  Email: string
  RealName: string
  AuthType: number

  [propName: string]: any
}

/**
 * @Author: fdb
 * @Date: 2021-11-19 10:43:50
 * @Desc: 项目信息
 * @Params: 项目信息
 */
export interface MallInfo {
  city: string
  enName: string
  groupId: number
  id: number
  logo: string
  name: string
}

/**
 * @Author: fdb
 * @Date: 2021-11-19 10:42:52
 * @Desc: 全局state
 */
export interface StateInfo {
  sidebar: SideBarInfo
  device: string

  env: string
  env_show: string
  routes: Array<RouteRecordRaw>
  routes_map: RouteRecordRaw[]

  token: string
  name: string
  userType: number
  mallInfo: MallInfo
  mallId: number
  appId: string
  userInfo: UserInfo
  mallToDoList: MallToDoListInfo[]
  siteId: number
  roles: RolesInfo[]

  [propName: string]: any
}
