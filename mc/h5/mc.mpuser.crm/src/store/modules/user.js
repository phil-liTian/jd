import { GetMenu, GetBasic, GetPermission, GetUserInfo } from "@/api/auth";
import { getBaseSettings } from "@/api/memberpool/index";
import { getToken, removeToken } from "@/utils/auth";
import { formatImgUrl } from "@/utils/index";
import { maintCheck } from "@/api/maintcheck/index";

const getDefaultState = () => {
  return {
    token: getToken(),
    name: "",
    // 菜单集合
    menus: {},
    menusKey: "",
    originmenus: [],
    // 系统层级(运营-商场-集团)
    appId: "4",
    groupId: "",
    projectId: "",
    userId: "",
    memberId: "",
    // 用户类型
    userType: "",
    mallInfo: {},
    userInfo: {},
    projectInfo: {},
    mallToDoList: [],
    GroupIDList: [],
    MallIDList: [],
    // 商场一级菜单高亮索引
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
    const user = {
      ...userInfo
    };
    state.name = user.Name;
    state.userType = user.IdentityType;
    if (user.Avatar) user.img = formatImgUrl(user.Avatar, 200, 200);
    state.userInfo = user;
    state.GroupIDList = user.GroupIDList;
    state.MallIDList = user.MallIDList;
  },
  SET_APPID: (state, { appId }) => {
    state.appId = appId;
  },
  SET_GROUPID: (state, { groupId }) => {
    groupId = groupId || "";
    state.groupId = groupId && Number(groupId);
  },
  SET_PROJECTID: (state, { projectId }) => {
    projectId = projectId || "";
    state.projectId = projectId && Number(projectId);
  },
  SET_USERID: (state, { userId }) => {
    userId = userId || "";
    state.userId = userId && Number(userId);
  },
  SET_MEMBERID: (state, { memberId }) => {
    memberId = memberId || "";
    state.memberId = memberId && Number(memberId);
  },
  SET_MENU: (state, { MenuList }) => {
    const { appId } = state;

    state.originmenus = MenuList;
    state.menusKey = appId;
    state.menus[appId] = MenuList;
  },
  RESET_MENU: state => {
    state.menusKey = "";
    state.menus = {};
  },
  SET_MALL: (state, { MallInfo, MallToDoList }) => {
    state.mallInfo = MallInfo;
    state.mallToDoList = MallToDoList;
  },
  // 集团或者项目基础信息
  SET_PROJECT: (state, project) => {
    const { appId } = state,
      { projectId, groupId } = project;
    if (appId == 5) {
      state.projectInfo[projectId] = project;
    } else if (appId == 9) {
      state.projectInfo[groupId] = project;
    }
  },
  // 商场一级菜单高亮
  SET_FIRSTMENU: (state, siteId) => {
    state.siteId = siteId;
  },
  SET_ROLES: (state, roles) => {
    state.roles = roles;
  }
};

const actions = {
  // get user info
  getMenu ({ commit }, data) {
    return new Promise((resolve, reject) => {
      GetMenu(data)
        .then(response => {
          const data = (response && response.d) || {};
          const { MenuList = [] } = data;
          commit("SET_MENU", { MenuList });
          resolve(data);
        })
        .catch(error => {
          reject(error);
        });
    });
  },
  // 获取用户信息
  getUserInfo ({ state, commit }, data) {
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
  getBasic ({ state, commit }, data) {
    return new Promise((resolve, reject) => {
      GetBasic(data).then(response => {
        const { MallInfo, MallToDoList, UserInfo } = response.d;
      });
    });
  },
  // 获取集团或者项目基础信息
  getBaseInfo ({ state, commit }, data) {
    return new Promise((resolve, reject) => {
      getBaseSettings(data)
        .then(response => {
          const data = (response && response.data) || [];
          // 获取基础信息失败，直接返回异常，显示异常页面或跳转登录页
          if (response.bizCode !== 1) {
            // throw response.msg;
          }
          commit("SET_PROJECT", { ...data });
          commit("SET_GROUPID", { groupId: data.groupId });
          resolve(data);
        })
        .catch(error => {
          reject(error);
        });
    });
  },

  setMenu({ commit }, data) {
    commit("SET_MENU", data);
  },
  // 权限点
  getPermission ({ commit }) {
    return new Promise((resolve, reject) => {
      GetPermission()
        .then(response => {
          let roles = (response && response.d) || [];
          roles = roles.filter(i => i.SiteID === 74);
          commit("SET_ROLES", roles);
          resolve(roles);
        })
        .catch(error => {
          reject(error);
        });
    });
  },
  // user logout
  logout ({ commit, state }) {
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
  // 销控检查
  maintCheck ({ commit }, data) {
    return new Promise((resolve, reject) => {
      maintCheck(data)
        .then(response => {
          const data = (response && response.data) || {};
          resolve(data);
        })
        .catch(error => {
          reject(error);
        });
    });
  },
  // remove token
  resetToken ({ commit }) {
    return new Promise(resolve => {
      removeToken(); // must remove  token  first
      commit("RESET_STATE");
      resolve();
    });
  },
  setGroupId ({ commit }, groupId) {
    return new Promise(resolve => {
      commit("SET_GROUPID", { groupId });
      resolve();
    });
  },
  setProjectId ({ commit }, projectId) {
    return new Promise(resolve => {
      commit("SET_PROJECTID", { projectId });
      resolve();
    });
  },
  setUserId ({ commit }, userId) {
    return new Promise(resolve => {
      commit("SET_USERID", { userId });
      resolve();
    });
  },
  setMemberId ({ commit }, memberId) {
    return new Promise(resolve => {
      commit("SET_MEMBERID", { memberId });
      resolve();
    });
  },
  setAppid ({ commit }, appId) {
    return new Promise(resolve => {
      commit("SET_APPID", { appId });
      resolve();
    });
  },
  resetMall ({ commit }) {
    return new Promise(resolve => {
      commit("SET_MALL", { MallInfo: {}, MallToDoList: [] });
      commit("RESET_MENU");
      resolve();
    });
  },
  // 获得一级菜单
  getFirstMenu ({ commit }, idx) {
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
