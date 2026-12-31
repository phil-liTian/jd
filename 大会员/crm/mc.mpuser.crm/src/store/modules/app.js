import Cookies from "js-cookie";

const state = {
  sidebar: {
    opened: Cookies.get("sidebarStatus")
      ? !!+Cookies.get("sidebarStatus")
      : true,
    withoutAnimation: false,
  },
  isShowDialog: false,
  device: "desktop",
  catch_components: [],
};

const mutations = {
  TOGGLE_SIDEBAR: (state) => {
    state.sidebar.opened = !state.sidebar.opened;
    state.sidebar.withoutAnimation = false;
    if (state.sidebar.opened) {
      Cookies.set("sidebarStatus", 1);
    } else {
      Cookies.set("sidebarStatus", 0);
    }
  },
  TOGGLE_PROJECT: (state) => {
    state.isShow = !state.isShow;
  },
  ON_PROJECT: (state) => {
    state.isShowDialog = true;
  },
  OFF_PROJECT: (state) => {
    state.isShowDialog = false;
  },
  CLOSE_SIDEBAR: (state, withoutAnimation) => {
    Cookies.set("sidebarStatus", 0);
    state.sidebar.opened = false;
    state.sidebar.withoutAnimation = withoutAnimation;
  },
  TOGGLE_DEVICE: (state, device) => {
    state.device = device;
  },
  ADDCACHE_COMPONENT: (state, data) => {
    state.catch_components = data
  },
  DELETECACHE_COMPONENT: (state, data) => {
    state.catch_components.some((item, index, arr) => {
      if (item === data) {
        arr.splice(index, 1);
      }
    });
  }
};

const actions = {
  toggleSideBar({ commit }) {
    commit("TOGGLE_SIDEBAR");
  },
  toggleProject({ commit }) {
    commit("TOGGLE_PROJECT");
  },
  onProject({ commit }) {
    commit("ON_PROJECT");
  },
  offProject({ commit }) {
    commit("OFF_PROJECT");
  },
  closeSideBar({ commit }, { withoutAnimation }) {
    commit("CLOSE_SIDEBAR", withoutAnimation);
  },
  toggleDevice({ commit }, device) {
    commit("TOGGLE_DEVICE", device);
  },
  cacheComponent({ commit }, data) {
    commit("ADDCACHE_COMPONENT", data);
  },
  deleteComponent({ commit }, data) {
    commit("DELETECACHE_COMPONENT", data);
  },
};

export default {
  namespaced: true,
  state,
  mutations,
  actions,
};
