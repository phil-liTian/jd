import { GetMenu, getCurrentUser, GetPermission } from "@/api/auth";
import { getToken, removeToken } from "@/utils/auth";
import { formatImgUrl } from "@/utils/index";

const getDefaultState = () => {
  return {
    token: getToken(),
    name: "",
    // 菜单集合
    menus: {},
    // 系统层级(运营-项目-集团)
    appId: "0",
    groupId: "",
    // 用户类型
    userType: 0,
    mallInfo: {},
    userInfo: {},
    mallToDoList: [],
    // 项目一级菜单高亮索引
    siteId: 0,
    roles: [],
  };
};

const state = getDefaultState();

const mutations = {
  RESET_STATE: (state) => {
    Object.assign(state, getDefaultState());
  },
  SET_TOKEN: (state, token) => {
    state.token = token;
  },
  SET_USER: (state, userInfo) => {
    const user = {
      ...userInfo,
    };
    state.name = user.Name;
    state.userType = user.IdentityType;
    if (user.Avatar) user.img = formatImgUrl(user.Avatar, 200, 200);
    state.userInfo = user;
  },
  SET_APPID: (state, { appId }) => {
    state.appId = appId;
  },
  SET_GROUPID: (state, { groupId }) => {
    groupId = groupId || "";
    state.groupId = groupId && Number(groupId);
  },
  SET_MENU: (state, { MenuList }) => {
    state.menus[state.appId] = MenuList;
  },
  RESET_MENU: (state, { appId }) => {
    delete state.menus[appId];
  },
  SET_MALL: (state, { MallInfo, MallToDoList }) => {
    state.mallInfo = MallInfo;
    state.mallToDoList = MallToDoList;
  },
  // 项目一级菜单高亮
  SET_FIRSTMENU: (state, siteId) => {
    state.siteId = siteId;
  },
  SET_ROLES: (state, roles) => {
    state.roles = roles;
  },
};

const actions = {
  setMenu({ commit }, data) { commit('SET_MENU', data); },
  // get menu
  getMenu({ commit }, data) {
    return new Promise((resolve, reject) => {
      GetMenu(data)
        .then((response) => {
          const data = response.d || { MenuList: [] };

          const { MenuList } = data;
          commit("SET_MENU", {
            MenuList,
          });
          resolve(data);
        })
        .catch((error) => {
          reject(error);
        });
    });
  },
  // get user info
  getCurrentUser({ state, commit }, data) {
    return new Promise((resolve, reject) => {
      getCurrentUser()
        .then((response) => {
          const user = response.d || {};
          commit("SET_USER", user);
          resolve(response.d);
        })
        .catch((error) => {
          reject(error);
        });
    });
  },
  // 权限点
  getPermission({ commit }) {
    return new Promise((resolve, reject) => {
      GetPermission()
        .then((response) => {
          const roles = response.d || [];
          commit("SET_ROLES", roles);
          resolve(roles);
        })
        .catch((error) => {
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
    return new Promise((resolve) => {
      removeToken(); // must remove  token  first
      commit("RESET_STATE");
      resolve();
    });
  },
  setAppid({ commit }, appId) {
    return new Promise((resolve) => {
      commit("SET_APPID", {
        appId,
      });
      resolve();
    });
  },
  setGroupId({ commit }, groupId) {
    return new Promise((resolve) => {
      commit("SET_GROUPID", { groupId });
      resolve();
    });
  },
  resetMall({ commit }) {
    return new Promise((resolve) => {
      commit("SET_MALL", {
        MallInfo: {},
        MallToDoList: [],
      });
      commit("RESET_MENU", {
        appId: "0",
      });
      resolve();
    });
  },
  // 获得一级菜单
  getFirstMenu({ commit }, idx) {
    return new Promise((resolve) => {
      commit("SET_FIRSTMENU", idx);
      resolve();
    });
  },
};

export default {
  namespaced: true,
  state,
  mutations,
  actions,
};
