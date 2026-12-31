// 类型定义简化，避免类型错误
interface StateInfo {
  token: string
  name: string
  menus: any
  appId: string
  mallId: string | number
  userType: string
  mallInfo: any
  userInfo: any
  sysInfo: any
  mallToDoList: any[]
  CustomerServiceUrl: string
  siteId: number
  roles: any[]
  memberPools: any[]
}

interface UserInfo {
  Name: string
  AuthType: string
  [key: string]: any
}

interface MenuItemInfo {
  [key: string]: any
}

interface RolesInfo {
  SiteID: number
  [key: string]: any
}

interface MenuDataInfo {
  appId?: string
  siteId?: number
  groupId?: number
  subGroupId?: number
  mallId?: number
  shopId?: number
  [key: string]: any
}

interface ResMenuInfo {
  d: {
    menuList: any[]
    sysIcon?: string
    nameIcon?: string
    sysMenuType?: string
    sysName?: string
    sysUrl?: string
    [key: string]: any
  }
}

interface ResBasicInfo {
  d: {
    MallInfo: any
    MallToDoList: any[]
    CustomerServiceUrl: string
    [key: string]: any
  }
}

interface ResUserInfo {
  d: UserInfo
}

interface ResPermissionInfo {
  d: RolesInfo[]
}

interface BasicInfo {
  MallID?: number
  [key: string]: any
}

import type { MutationTree, ActionTree } from 'vuex'

import { GetMenu, GetBasic, GetPermission, GetUserInfo } from '@/api/auth'
import { getToken, removeToken } from '@/utils/auth'
const getDefaultState = () => {
  return {
    token: getToken(),
    name: '',
    // 菜单集合
    menus: {},
    // 系统层级(运营-商场-集团)
    appId: '5',
    mallId: '',
    // 用户类型
    userType: '',
    mallInfo: {},
    userInfo: {},
    sysInfo: {},
    mallToDoList: [],
    // 咨询链接
    CustomerServiceUrl: '',
    // 商场一级菜单高亮索引
    siteId: 0,
    roles: [],
    memberPools: [],
  }
}

const state = getDefaultState()

const mutations: MutationTree<StateInfo> = {
  RESET_STATE: (state) => {
    Object.assign(state, getDefaultState())
  },
  SET_TOKEN: (state, token: string) => {
    state.token = token
  },
  SET_USER: (state, userInfo: UserInfo) => {
    state.userInfo = userInfo
    state.name = userInfo.Name
    state.userType = userInfo.AuthType
  },
  SET_GROWTH: (state, data: any) => {
    state.memberPools = data
  },
  SET_APPID: (state, data: { appId: string }) => {
    state.appId = data.appId
  },
  SET_MALLID: (state, data: { mallId: number }) => {
    const { mallId } = data
    //mallId = mallId || "";
    state.mallId = mallId && Number(mallId)
  },
  SET_MENU: (state, data: { MenuList: MenuItemInfo[]; sysInfo?: any }) => {
    const { MenuList: menuList, sysInfo } = data
    state.menus[state.appId] = menuList
    if (sysInfo) {
      state.sysInfo = sysInfo
    }
  },
  RESET_MENU: (state, data: { appId: string }) => {
    delete state.menus[data.appId]
  },
  SET_MALL: (state, data: ResBasicInfo['d']) => {
    const { MallInfo, MallToDoList, CustomerServiceUrl } = data
    state.mallInfo = MallInfo
    state.mallToDoList = MallToDoList
    state.CustomerServiceUrl = CustomerServiceUrl
  },
  /**
   * @Author: fdb
   * @Date: 2021-11-19 16:38:25
   * @Desc: 商场一级菜单高亮
   */
  SET_FIRSTMENU: (state, siteId: number) => {
    state.siteId = siteId
  },
  SET_ROLES: (state, roles: RolesInfo[]) => {
    state.roles = roles
  },
}

const actions: ActionTree<StateInfo, StateInfo> = {
  /**
   * @Author: fdb
   * @Date: 2021-11-19 16:09:25
   * @Desc: 获取菜单
   */
  getMenu({ commit }, data: MenuDataInfo) {
    return new Promise((resolve, reject) => {
      GetMenu(data)
        .then((response: ResMenuInfo | unknown) => {
          const res = response as ResMenuInfo
          const { menuList, sysIcon, nameIcon, sysMenuType, sysName, sysUrl } = res.d
          const sysInfo = { sysIcon, nameIcon, sysMenuType, sysName, sysUrl }
          commit('SET_MENU', { menuList, sysInfo })
          resolve(res.d)
        })
        .catch((error: ResMenuInfo | string) => {
          reject(error)
        })
    })
  },
  /**
   * @Author: fdb
   * @Date: 2021-11-19 16:09:52
   * @Desc: 获取商场信息
   * @Params: 获取商场信息
   */
  getBasic({ commit, state }, data: BasicInfo) {
    return new Promise((resolve, reject) => {
      GetBasic(data)
        .then((response: ResBasicInfo | unknown) => {
          const res = response as ResBasicInfo
          const { MallInfo, MallToDoList, CustomerServiceUrl } = res.d
          if (state.appId === '5') {
            commit('SET_MALL', {
              MallInfo,
              MallToDoList,
              CustomerServiceUrl,
            })
          }
          resolve(res.d)
        })
        .catch((error: ResBasicInfo | string) => {
          reject(error)
        })
    })
  },
  /**
   * @Author: fdb
   * @Date: 2021-11-19 16:10:11
   * @Desc: 获取用户信息
   */
  getUserInfo({ commit }) {
    return new Promise((resolve, reject) => {
      GetUserInfo()
        .then((response: ResUserInfo | unknown) => {
          const res = response as ResUserInfo
          const data = (response && res.d) || {}
          commit('SET_USER', data)
          resolve(data)
        })
        .catch((error: ResUserInfo | string) => {
          reject(error)
        })
    })
  },
  /**
   * @Author: fdb
   * @Date: 2021-11-19 16:10:11
   * @Desc: 获取用户信息
   */
  /**
   * @Author: fdb
   * @Date: 2021-11-19 16:18:26
   * @Desc: 获取权限点
   */
  getPermission({ commit }) {
    return new Promise((resolve, reject) => {
      GetPermission()
        .then((response: ResPermissionInfo | unknown) => {
          const res = response as ResPermissionInfo
          let roles = res.d
          //筛选 siteID132交投
          roles = roles.filter((i: RolesInfo) => [132, 1, 117, 2].includes(i.SiteID))
          commit('SET_ROLES', roles)
          resolve(roles)
        })
        .catch((error: ResPermissionInfo | string) => {
          reject(error)
        })
    })
  },
  resetToken({ commit }) {
    return new Promise((resolve) => {
      removeToken()
      commit('RESET_STATE')
      resolve(null)
    })
  },
  /**
   * @Author: system
   * @Date: 2026-01-19
   * @Desc: 设置菜单列表（用于mp-layout集成）
   */
  setMenu({ commit }, data: { MenuList: MenuItemInfo[] }) {
    return new Promise((resolve) => {
      commit('SET_MENU', data)
      resolve(null)
    })
  },
  setAppid({ commit }, appId: string) {
    return new Promise((resolve) => {
      commit('SET_APPID', { appId })
      resolve(null)
    })
  },
  setMallId({ commit }, mallId: number) {
    return new Promise((resolve) => {
      commit('SET_MALLID', { mallId })
      resolve(null)
    })
  },
  resetMall({ commit }) {
    return new Promise((resolve) => {
      commit('SET_MALL', { MallInfo: {}, MallToDoList: [] })
      commit('RESET_MENU', { appId: '5' })
      resolve(null)
    })
  },
  /**
   * @Author: fdb
   * @Date: 2021-11-19 16:33:46
   * @Desc: 获得一级菜单
   */
  getFirstMenu({ commit }, idx: number) {
    return new Promise((resolve) => {
      commit('SET_FIRSTMENU', idx)
      resolve(null)
    })
  },
}

export default {
  namespaced: true,
  state,
  mutations,
  actions,
}
