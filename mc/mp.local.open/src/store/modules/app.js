import Cookies from "js-cookie";

const state = {
  sidebar: {
    opened: true,
    //opened: Cookies.get("sidebarStatus") ? !!+Cookies.get("sidebarStatus") : true,
    withoutAnimation: false,
    isShowToggle: true
  },
  device: "desktop"
};

const mutations = {
  TOGGLE_SIDEBAR: state => {
    state.sidebar.opened = !state.sidebar.opened;
    state.sidebar.withoutAnimation = false;
    // if (state.sidebar.opened) {
    //   Cookies.set("sidebarStatus", 1, { domain: "mp-t.mallcoo.cn/a/home" });
    // } else {
    //   Cookies.set("sidebarStatus", 0);
    // }
  },
  OPEN_SIDEBAR: state => {
    //Cookies.set("sidebarStatus", 1);
    state.sidebar.opened = true;
    state.sidebar.withoutAnimation = true;
  },
  CLOSE_SIDEBAR: (state, withoutAnimation) => {
    //Cookies.set("sidebarStatus", 0);
    state.sidebar.opened = false;
    state.sidebar.withoutAnimation = withoutAnimation;
  },
  TOGGLE_DEVICE: (state, device) => {
    state.device = device;
  },
  SHOW_TOGGLE: (state, isShow) => {
    state.sidebar.isShowToggle = isShow;
  }
};

const actions = {
  toggleSideBar({ commit }) {
    commit("TOGGLE_SIDEBAR");
  },
  closeSideBar({ commit }, { withoutAnimation }) {
    commit("CLOSE_SIDEBAR", withoutAnimation);
  },
  openSideBar({ commit }) {
    commit("OPEN_SIDEBAR");
  },
  toggleDevice({ commit }, device) {
    commit("TOGGLE_DEVICE", device);
  },
  showToggle({ commit }, { isShow }) {
    commit("SHOW_TOGGLE", isShow);
  }
};

export default {
  namespaced: true,
  state,
  mutations,
  actions
};
