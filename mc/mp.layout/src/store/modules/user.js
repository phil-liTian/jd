import { GetMenu, GetPermission, GetUserInfo, GetBasic } from '../../apis/auth'

const getDefaultState = () => {
  return {
    appId: '',
    menus: {},
    sysInfo: {},
    roles: [],
    
    // 用户信息
    userInfo: {},
    name: '',
    userType: '',

    // 商场信息
    mallInfo: {},
    mallToDoList: [],
    CustomerServiceUrl: '',

    // 商场一级菜单高亮索引
    siteId: 0,
  }
}

const state = getDefaultState()

const mutations = {
  SET_APP_ID(state, appId) {
    state.appId = appId
  },

  SET_MENU(state, { menuList, sysInfo }) {
    state.menus[state.appId] = menuList;
    state.sysInfo = sysInfo
  },

  SET_ROLES(state, roles) {
    state.roles = roles;
  },

  SET_USER(state, userInfo) {
    state.userInfo = userInfo;
    state.name = userInfo.Name;
    state.userType = userInfo.AuthType;
  },

  SET_MALL: (state, { MallInfo, MallToDoList, CustomerServiceUrl }) => {
    state.mallInfo = MallInfo;
    state.mallToDoList = MallToDoList;
    state.CustomerServiceUrl = CustomerServiceUrl;
  },

  // 商场一级菜单高亮
  SET_FIRSTMENU: (state, siteId) => {
    state.siteId = siteId;
  },
}

const actions = {
  setAppId({ commit }, appId) {
    commit('SET_APP_ID', appId)
  },

  getMenu({ commit }, data) {
    return new Promise((resolve, reject) => {
      GetMenu(data)
        .then(response => {
          let d = response.d || {};
          const { menuList = [], sysIcon, nameIcon, sysMenuType, sysName, sysUrl } = d;
          const sysInfo = { sysIcon, nameIcon, sysMenuType, sysName, sysUrl }
          commit("SET_MENU", { menuList, sysInfo });
          resolve(d);
        })
        .catch(error => {
          reject(error);
        });
    });
  },

  // 权限点
  getPermission({ commit }) {
    return new Promise((resolve, reject) => {
      GetPermission()
        .then(response => {
          let roles = response.d;
          roles = roles.filter(i => (i.SiteID === 5 || i.SiteID === 2));
          commit("SET_ROLES", roles);
          resolve(roles);
        })
        .catch(error => {
          reject(error);
        });
    });
  },

  // 获取用户信息
  getUserInfo({ state, commit }, data) {
    return new Promise((resolve, reject) => {
      GetUserInfo(data)
        .then(response => {
          const data = (response && response.d) || {};
          commit("SET_USER", data);
          resolve(data);
        })
        .catch(error => {
          reject(error);
        });
    });
  },

  // 商场层 获取商场信息
  getBasic({ state, commit }, data) {
    return new Promise((resolve, reject) => {
      GetBasic(data)
        .then(response => {
          let d = response.d || {};
          const { MallInfo = {}, MallToDoList = [], CustomerServiceUrl = "" } = d;
          if (state.appId === "5") {
            commit("SET_MALL", { MallInfo, MallToDoList, CustomerServiceUrl });
          }

          resolve(d);
        })
        .catch(error => {
          reject(error);
        });
    });
  },

  // 获得一级菜单
  getFirstMenu({ commit }, idx) {
    return new Promise(resolve => {
      commit("SET_FIRSTMENU", idx);
      resolve();
    });
  }

}

export default {
  namespaced: true,
  state,
  mutations,
  actions
}