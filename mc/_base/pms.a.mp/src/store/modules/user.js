import { GetMenu, GetBasic, GetPermission, GetUserInfo } from "@/api/auth";
import { getToken, removeToken } from "@/utils/auth";

const getDefaultState = () => {
  return {
    token: getToken(),
    name: "",
    // 菜单集合
    menus: {},
    // 系统层级(运营-项目-集团)
    appId: "4",
    groupId: "",
    mallId: "",
    // 用户类型
    userType: "",
    mallInfo: {},
    userInfo: {},
    sysInfo: {},
    mallToDoList: [],
    //咨询链接
    CustomerServiceUrl: "",
    // 项目一级菜单高亮索引
    siteId: 0,
    roles: []
  };
};

const state = getDefaultState();

const mutations = {
  RESET_STATE: state => {
    Object.assign(state, getDefaultState());
  },
  SET_TOKEN: (state, token) => {
    state.token = token;
  },
  SET_USER: (state, userInfo) => {
    state.userInfo = userInfo;
    state.name = userInfo.Name;
    state.userType = userInfo.AuthType;
  },
  SET_APPID: (state, { appId }) => {
    state.appId = appId;
  },
  SET_GROUPID: (state, { groupId }) => {
    groupId = groupId ? groupId : "";
    state.groupId = groupId && Number(groupId);
  },
  SET_MALLID: (state, { mallId }) => {
    mallId = mallId ? mallId : "";
    state.mallId = mallId && Number(mallId);
  },
  SET_MENU: (state, { menuList, sysInfo }) => {
    let { appId, groupId, projectId } = state,
      key = `${appId}-${groupId}-${projectId}`;

    state.originmenus = menuList;
    state.menusKey = key;
    state.menus[key] = menuList;
    state.menus[state.appId] = menuList;
    state.sysInfo = sysInfo;
    state.originmenus = menuList;
  },
  RESET_MENU: (state, { appId }) => {
    delete state.menus[appId];
  },
  SET_MALL: (state, { MallInfo, MallToDoList, CustomerServiceUrl }) => {
    state.mallInfo = MallInfo;
    state.mallToDoList = MallToDoList;
    state.CustomerServiceUrl = CustomerServiceUrl;
  },
  // 项目一级菜单高亮
  SET_FIRSTMENU: (state, siteId) => {
    state.siteId = siteId;
  },
  SET_ROLES: (state, roles) => {
    state.roles = roles;
  }
};
const actions = {
  setMenu({ commit }, data) { commit('SET_MENU', data); },
  // get user info
  getMenu({ commit }, data) {
    return new Promise((resolve, reject) => {
      GetMenu(data)
        .then(response => {
          const d = response.d || {};
          const { menuList, sysIcon, nameIcon, sysMenuType, sysName, sysUrl } = d;
          const sysInfo = { sysIcon, nameIcon, sysMenuType, sysName, sysUrl };
          commit("SET_MENU", { menuList, sysInfo });
          resolve(response.d);
        })
        .catch(error => {
          reject(error);
        });
    });
  },
  // 项目层 获取项目信息
  getBasic({ state, commit }, data) {
    return new Promise((resolve, reject) => {
      GetBasic(data)
        .then(response => {
          const { MallInfo, MallToDoList, UserInfo, CustomerServiceUrl } = response.d;
          if (state.appId === "5") {
            commit("SET_MALL", { MallInfo, MallToDoList, CustomerServiceUrl });
          }
          //commit('SET_USER', UserInfo)
          resolve(response.d);
        })
        .catch(error => {
          reject(error);
        });
    });
  },
  //获取用户信息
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
  // 权限点
  getPermission({ commit }) {
    return new Promise((resolve, reject) => {
      GetPermission()
        .then(response => {
          let roles = response.d;
          roles = roles.filter(i => i.SiteID === 78 || i.SiteID === 102);
          commit("SET_ROLES", roles);
          resolve(roles);
        })
        .catch(error => {
          reject(error);
        });
    });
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
    });
  },
  // remove token
  resetToken({ commit }) {
    return new Promise(resolve => {
      removeToken(); // must remove  token  first
      commit("RESET_STATE");
      resolve();
    });
  },
  setAppid({ commit }, appId) {
    return new Promise(resolve => {
      commit("SET_APPID", { appId });
      resolve();
    });
  },
  setGroupId({ commit }, groupId) {
    return new Promise(resolve => {
      commit("SET_GROUPID", { groupId });
      resolve();
    });
  },
  setMallId({ commit }, mallId) {
    return new Promise(resolve => {
      commit("SET_MALLID", { mallId });
      resolve();
    });
  },
  resetMall({ commit }) {
    return new Promise(resolve => {
      commit("SET_MALL", { MallInfo: {}, MallToDoList: [] });
      commit("RESET_MENU", { appId: "5" });
      resolve();
    });
  },
  // 获得一级菜单
  getFirstMenu({ commit }, idx) {
    return new Promise(resolve => {
      commit("SET_FIRSTMENU", idx);
      resolve();
    });
  }
};

export default {
  namespaced: true,
  state,
  mutations,
  actions
};
