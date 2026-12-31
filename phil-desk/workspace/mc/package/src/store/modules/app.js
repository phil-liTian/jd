import Cookies from "js-cookie";
function isSaas () {
  return !(window.location.hostname.includes('mp.mallcoo.cn') || window.location.hostname.includes('mp-t.mallcoo.cn'))
}
const state = {
  sidebar: {
    opened: true,
    isShowToggle: true,
    withoutAnimation: false
  },
  isSaas: isSaas(),
  propOptions: {
    baseUrl: "//mp.mallcoo.cn",
    menuApi: "//mp.mallcoo.cn", //本地代理到 //mp-t.mallcoo.cn
    signoutUrl: "//passport.mp.mallcoo.cn/LoginOut",
    passwordUrl: "//pmsn.mp.mallcoo.cn",
    handleUrl: "//mp.mallcoo.cn/a/publicpage/service",
    imgPath: "//i1.mallcoo.cn",
    authConfigApi: "https://mp.mallcoo.cn/api/pmsn/frame/authConfig/current"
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
  },
  SETPROPOPTIONS: (state, propOptions) => {
    state.propOptions = propOptions;
  }
};

const actions = {
  toggleSideBar ({ commit }) {
    commit("TOGGLE_SIDEBAR");
  },
  closeSideBar ({ commit }, { withoutAnimation }) {
    commit("CLOSE_SIDEBAR", withoutAnimation);
  },
  openSideBar ({ commit }) {
    commit("OPEN_SIDEBAR");
  },
  showToggle ({ commit }, { isShow }) {
    commit("SHOW_TOGGLE", isShow);
  },
  toggleDevice ({ commit }, device) {
    commit("TOGGLE_DEVICE", device);
  }
};

export default {
  namespaced: true,
  state,
  mutations,
  actions
};
