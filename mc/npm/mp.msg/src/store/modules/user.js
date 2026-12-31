const getDefaultState = () => {
  return {
    name: "",
    // 菜单集合
    menus: {},
    // 系统层级(运营-商场-集团)
    appId: "4",
    mallId: "",
    groupId: "",
    // 用户类型
    userType: "",
    mallInfo: {},
    userInfo: {},
    mallToDoList: [],
    //咨询链接
    CustomerServiceUrl: "",
    // 商场一级菜单高亮索引
    siteId: 0,
    roles: []
  };
};

const state = getDefaultState();

const mutations = {
  SET_MALLID: (state, { mallId }) => {
    mallId = mallId ? mallId : "";
    state.mallId = mallId && Number(mallId);
  },
  SET_GROUPID: (state, { groupId }) => {
    groupId = groupId ? groupId : "";
    state.groupId = groupId && Number(groupId);
  }
};

const actions = {
  setMallId({ commit }, mallId) {
    return new Promise(resolve => {
      commit("SET_MALLID", { mallId });
      resolve();
    });
  },
  setGroupId({ commit }, groupId) {
    return new Promise(resolve => {
      commit("SET_GROUPID", { groupId });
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
