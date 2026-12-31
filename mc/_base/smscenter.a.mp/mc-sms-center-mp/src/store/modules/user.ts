import { GetMenu, GetBasic, GetPermission, GetUserInfo } from '@/api/auth'
import { getToken, removeToken } from '@/utils/auth'

const getDefaultState = () => {
  return {
    token: getToken(),
    name: '',
    // 菜单集合
    menus: {},
    // 系统层级(运营-项目-集团)
    appId: '17',
    groupId: '',
    mallId: '',
    projectId: 0,
    // 用户类型
    userType: '',
    mallInfo: {},
    userInfo: {},
    sysInfo: {},
    mallToDoList: [],
    // 咨询链接
    CustomerServiceUrl: '',
    // 项目一级菜单高亮索引
    siteId: 0,
    roles: [],
  }
}

const state = getDefaultState()

const mutations = {
  RESET_STATE: (state: any) => {
    Object.assign(state, getDefaultState())
  },
  SET_TOKEN: (state: any, token: any) => {
    state.token = token
  },
  SET_USER: (state: any, userInfo: any) => {
    state.userInfo = userInfo
    state.name = userInfo.Name
    state.userType = userInfo.AuthType
  },
  SET_APPID: (state: any, data: any) => {
    state.appId = data.appId
  },
  SET_GROUPID: (state: any, data: any) => {
    state.groupId = data.groupId
  },
  SET_MALLID: (state: any, data: any) => {
    let { mallId } = data
    mallId = mallId || ''
    state.mallId = (mallId && Number(mallId)) || 1
    state.projectId = (mallId && Number(mallId)) || 1
  },
  SET_MENU: (state: any, data: any) => {
    const { menuList, sysInfo } = data
    state.menus[state.appId] = menuList
    state.sysInfo = sysInfo
  },
  RESET_MENU: (state: any, data: any) => {
    delete state.menus[data.appId]
  },
  SET_MALL: (state: any, data: any) => {
    const { MallInfo, MallToDoList, CustomerServiceUrl } = data
    state.mallInfo = MallInfo
    state.mallToDoList = MallToDoList
    state.CustomerServiceUrl = CustomerServiceUrl
  },
  // 项目一级菜单高亮
  SET_FIRSTMENU: (state: any, siteId: any) => {
    state.siteId = siteId
  },
  SET_ROLES: (state: any, roles: any) => {
    state.roles = roles
  },
}

const actions = {
  setMenu({ commit }: any, data: any) {
    commit('SET_MENU', data)
  },
  // get user info
  getMenu(context: any, data: any) {
    return new Promise((resolve, reject) => {
      GetMenu(data)
        .then((response: any) => {
          const d = response.d || {}
          const { menuList, sysIcon, nameIcon, sysMenuType, sysName, sysUrl } = d
          const sysInfo = { sysIcon, nameIcon, sysMenuType, sysName, sysUrl }
          context.commit('SET_MENU', { menuList, sysInfo })

          resolve(d)
        })
        .catch((error: any) => {
          reject(error)
        })
    })
  },
  // 项目层 获取项目信息
  getBasic(context: any, data: any) {
    return new Promise((resolve, reject) => {
      GetBasic(data)
        .then((response: any) => {
          const { MallInfo, MallToDoList, CustomerServiceUrl } = response.d
          if (context.state.sysInfo.sysMenuType == '2') {
            context.commit('SET_MALL', {
              MallInfo,
              MallToDoList,
              CustomerServiceUrl,
            })
          }
          // commit('SET_USER', UserInfo)
          resolve(response.d)
        })
        .catch((error: any) => {
          reject(error)
        })
    })
  },
  // 获取用户信息
  getUserInfo(context: any) {
    return new Promise((resolve, reject) => {
      GetUserInfo()
        .then((response: any) => {
          const data = (response && response.d) || {}
          context.commit('SET_USER', data)
          resolve(data)
        })
        .catch((error: any) => {
          reject(error)
        })
    })
  },
  // 权限点
  getPermission(context: any) {
    return new Promise((resolve, reject) => {
      GetPermission({})
        .then((response: any) => {
          let roles = response.d
          roles = roles.filter((i: any) => i.SiteID === 86)
          context.commit('SET_ROLES', roles)
          resolve(roles)
        })
        .catch((error: any) => {
          reject(error)
        })
    })
  },
  // remove token
  resetToken(context: any) {
    return new Promise((resolve) => {
      removeToken() // must remove  token  first
      context.commit('RESET_STATE')
      resolve(null)
    })
  },
  setAppId(context: any, appId: any) {
    return new Promise((resolve) => {
      context.commit('SET_APPID', { appId })
      resolve(null)
    })
  },
  setGroupId(context: any, groupId: any) {
    return new Promise((resolve) => {
      context.commit('SET_GROUPID', { groupId })
      resolve(null)
    })
  },
  setMallId(context: any, mallId: any) {
    return new Promise((resolve) => {
      context.commit('SET_MALLID', { mallId })
      resolve(null)
    })
  },
  resetMall(context: any, appId: string) {
    return new Promise((resolve) => {
      context.commit('SET_MALL', { MallInfo: {}, MallToDoList: [] })
      context.commit('RESET_MENU', { appId })
      resolve(null)
    })
  },
  // 获得一级菜单
  getFirstMenu(context: any, idx: any) {
    return new Promise((resolve) => {
      context.commit('SET_FIRSTMENU', idx)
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
