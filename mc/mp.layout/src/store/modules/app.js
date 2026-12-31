const state = {
  sidebar: {
    opened: true,
    withoutAnimation: false,
    isShowToggle: true
  },
  mpVersion: '',
  customPrefixUrl: '',
  staticDefUrl: 'i1.mallcoo.cn',
  envConfig: {},
}

const mutations = {
  SET_MP_VERSION(state, mpVersion) {
    state.mpVersion = mpVersion
  },

  SET_ENV_CONFIG(state, envConfig) {
    state.envConfig = envConfig
    for (const key in envConfig) {
      if ( key ) {
        state[key] = envConfig[key]
      }
    }
  },

  TOGGLE_SIDEBAR: state => {
    state.sidebar.opened = !state.sidebar.opened;
    state.sidebar.withoutAnimation = false;
  },

  SHOW_TOGGLE: (state, isShow) => {
    state.sidebar.isShowToggle = isShow;
  },

  OPEN_SIDEBAR: state => {
    //Cookies.set("sidebarStatus", 1);
    state.sidebar.opened = true;
    state.sidebar.withoutAnimation = true;
  },

  CLOSE_SIDEBAR: (state, withoutAnimation) => {
    state.sidebar.opened = false;
    state.sidebar.withoutAnimation = withoutAnimation;
  },

  SET_CUSTOM_PREFIX_URL: (state, customPrefixUrl) => {
    state.customPrefixUrl = customPrefixUrl;
  },

  SET_STATIC_DEF_URL: (state, staticDefUrl) => {
    state.staticDefUrl = staticDefUrl;
  }
}

const actions = {
  setMpVersion({ commit }, mpVersion) {
    commit('SET_MP_VERSION', mpVersion)
  },

  setEnvConfig({ commit }, envConfig) {
    commit('SET_ENV_CONFIG', envConfig)
  },

  toggleSideBar({ commit }) {
    commit("TOGGLE_SIDEBAR");
  },

  showToggle({ commit }, { isShow }) {
    commit("SHOW_TOGGLE", isShow);
  },

  openSideBar({ commit }) {
    commit("OPEN_SIDEBAR");
  },

  closeSideBar({ commit }, { withoutAnimation }) {
    commit("CLOSE_SIDEBAR", withoutAnimation);
  },

  setCustomPrefixUrl({ commit }, customPrefixUrl) {
    commit("SET_CUSTOM_PREFIX_URL", customPrefixUrl);
  },

  setStaticDefUrl({ commit }, staticDefUrl) {
    commit("SET_STATIC_DEF_URL", staticDefUrl);
  }
}

export default {
  namespaced: true,
  state,
  mutations,
  actions
}
