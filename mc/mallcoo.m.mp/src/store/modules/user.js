import { GetMenu, GetBasic, GetPermission } from '@/api/auth'
import { getToken, removeToken } from '@/utils/auth'

const getDefaultState = () => {
  return {
    token: getToken(),
    name: '',
    // 菜单集合
    menus: {},
    // 系统层级(运营-商场-集团)
    appId: '4',
    // 用户类型
    userType: '',
    mallInfo: {},
    mallToDoList: [],
    // 商场一级菜单高亮索引
    siteId: 0,
    roles: [],
  }
}

const state = getDefaultState()

const mutations = {
  RESET_STATE: state => {
    Object.assign(state, getDefaultState())
  },
  SET_TOKEN: (state, token) => {
    state.token = token
  },
  SET_USER: (state, { CMSUserType, UserName }) => {
    state.name = UserName
    state.userType = CMSUserType
  },
  SET_APPID: (state, { appId }) => {
    state.appId = appId
  },
  SET_MENU: (state, { MenuList }) => {
    state.menus[state.appId] = MenuList
  },
  RESET_MENU: (state, { appId }) => {
    delete state.menus[appId]
  },
  SET_MALL: (state, { MallInfo, MallToDoList }) => {
    state.mallInfo = MallInfo
    state.mallToDoList = MallToDoList
  },
  // 商场一级菜单高亮
  SET_FIRSTMENU: (state, siteId) => {
    state.siteId = siteId
  },
  SET_ROLES: (state, roles) => {
    state.roles = roles
  },
}

const actions = {
  // get user info
  getMenu({ commit }, data) {
    return new Promise((resolve, reject) => {
      GetMenu(data)
        .then(response => {
          // if (!resultData) {
          //   reject('Verification failed, please Login again.')
          // }
          const { MenuList } = response.d
          commit('SET_MENU', { MenuList })
          resolve(response.d)
        })
        .catch(error => {
          reject(error)
        })
    })
  },
  // 商场层 获取商场信息
  getBasic({ state, commit }, data) {
    return new Promise((resolve, reject) => {
      GetBasic(data)
        .then(response => {
          // if (!resultData) {
          //   reject('Verification failed, please Login again.')
          // }
          const { MallInfo, MallToDoList, UserInfo } = response.d
          if (state.appId === '5') {
            commit('SET_MALL', { MallInfo, MallToDoList })
          }
          commit('SET_USER', UserInfo)
          resolve(response.d)
        })
        .catch(error => {
          reject(error)
        })
    })
  },
  // 权限点
  getPermission({ commit }) {
    return new Promise((resolve, reject) => {
      GetPermission()
        .then(response => {
          let roles = response.d
          roles = roles.filter(i => i.SiteID === 49)
          commit('SET_ROLES', roles)
          resolve(roles)
        })
        .catch(error => {
          reject(error)
        })
    })
  },
  // user logout
  logout({ commit, state }) {
    return new Promise((resolve, reject) => {
      // logout(state.token)
      //   .then(() => {
      //     removeToken() // must remove  token  first
      //     resetRouter()
      //     commit('RESET_STATE')
      //     resolve()
      //   })
      //   .catch(error => {
      //     reject(error)
      //   })
    })
  },

  // remove token
  resetToken({ commit }) {
    return new Promise(resolve => {
      removeToken() // must remove  token  first
      commit('RESET_STATE')
      resolve()
    })
  },
  setAppid({ commit }, appId) {
    return new Promise(resolve => {
      commit('SET_APPID', { appId })
      resolve()
    })
  },
  resetMall({ commit }) {
    return new Promise(resolve => {
      commit('SET_MALL', { MallInfo: {}, MallToDoList: [] })
      commit('RESET_MENU', { appId: '5' })
      resolve()
    })
  },
  // 获得一级菜单
  getFirstMenu({ commit }, idx) {
    return new Promise(resolve => {
      commit('SET_FIRSTMENU', idx)
      resolve()
    })
  },
}

export default {
  namespaced: true,
  state,
  mutations,
  actions,
}
