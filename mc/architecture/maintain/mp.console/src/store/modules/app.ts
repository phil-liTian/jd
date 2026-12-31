import Cookies from "js-cookie";

const sidebarstatus: any = Cookies.get("sidebarStatus");

const state = {
  sidebar: {
    isShowToggle: true,
    opened: sidebarstatus ? !!+sidebarstatus : true,
    withoutAnimation: false,
  },
  device: "desktop",
  catch_components: [],
  childAppRoute: {},
};

const mutations = {
  TOGGLE_SIDEBAR: (state: any) => {
    state.sidebar.opened = !state.sidebar.opened;
    state.sidebar.withoutAnimation = false;
    // if (state.sidebar.opened) {
    //   Cookies.set("sidebarStatus", "1");
    // } else {
    //   Cookies.set("sidebarStatus", "0");
    // }
  },
  OPEN_SIDEBAR: (state: any) => {
    //Cookies.set("sidebarStatus", 1);
    state.sidebar.opened = true;
    state.sidebar.withoutAnimation = true;
  },
  SHOW_TOGGLE: (state: any, isShow: boolean) => {
    state.sidebar.isShowToggle = isShow;
  },
  CLOSE_SIDEBAR: (state: any, withoutAnimation: any) => {
    Cookies.set("sidebarStatus", "0");
    state.sidebar.opened = false;
    state.sidebar.withoutAnimation = withoutAnimation;
  },
  TOGGLE_DEVICE: (state: any, device: string) => {
    state.device = device;
  },
  ADDCACHE_COMPONENT: (state: any, data: any) => {
    state.catch_components = data;
  },
  DELETECACHE_COMPONENT: (state: any, data: any) => {
    state.catch_components.some((item: string, index: number, arr: []) => {
      if (item === data) {
        arr.splice(index, 1);
      }
    });
  },
  SET_CHILDAPPROUTE: (state: any, data: any) => {
    state.childAppRoute = data
  }
};

const actions = {
  toggleSideBar(context: any) {
    context.commit("TOGGLE_SIDEBAR");
  },
  closeSideBar(context: any, data: any) {
    context.commit("CLOSE_SIDEBAR", data.withoutAnimation);
  },
  openSideBar(context: any) {
    context.commit("OPEN_SIDEBAR");
  },
  showToggle(context: any, data: any) {
    context.commit("SHOW_TOGGLE", data.isShow);
  },
  toggleDevice(context: any, device: string) {
    context.commit("TOGGLE_DEVICE", device);
  },
  cacheComponent(context: any, data: any) {
    context.commit("ADDCACHE_COMPONENT", data);
  },
  deleteComponent(context: any, data: any) {
    context.commit("DELETECACHE_COMPONENT", data);
  },
  setChildAppRoute(context: any, data: any) {
    context.commit("SET_CHILDAPPROUTE", data);
  },
};

export default {
  namespaced: true,
  state,
  mutations,
  actions,
};
