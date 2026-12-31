import Cookies from "js-cookie";

const state = {
  sidebar: {
    opened: true,
    isShowToggle: true,
    withoutAnimation: false
  },
  device: "desktop"
};

const mutations = {
  TOGGLE_SIDEBAR: state => {
    state.sidebar.opened = !state.sidebar.opened;
    state.sidebar.withoutAnimation = false;
    // if (state.sidebar.opened) {
    //   Cookies.set("sidebarStatus", 1);
    // } else {
    //   Cookies.set("sidebarStatus", 0);
    // }
  },
  OPEN_SIDEBAR: state => {
    //Cookies.set("sidebarStatus", 1);
    state.sidebar.opened = true;
    state.sidebar.withoutAnimation = true;
  },
  SHOW_TOGGLE: (state, isShow) => {
    state.sidebar.isShowToggle = isShow;
  },
  CLOSE_SIDEBAR: (state, withoutAnimation) => {
    Cookies.set("sidebarStatus", 0);
    state.sidebar.opened = false;
    state.sidebar.withoutAnimation = withoutAnimation;
  },
  TOGGLE_DEVICE: (state, device) => {
    state.device = device;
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
  showToggle({ commit }, { isShow }) {
    commit("SHOW_TOGGLE", isShow);
  },
  toggleDevice({ commit }, device) {
    commit("TOGGLE_DEVICE", device);
  }
};

export default {
  namespaced: true,
  state,
  mutations,
  actions
};
