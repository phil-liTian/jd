import Vue from 'vue'
import Vuex from 'vuex'
Vue.use(Vuex)

export default new Vuex.Store({
  state: {
    actors: [],
    userInfo: {},
    menus: [],
    migratePlan: null,
    behaviorMetadata: null,
    attrMetadata: null,
    scatterMetadata: null,
    trackUsrInfo: {}, // 圈选用户信息
  },
  mutations: {
    setActors(state, payload) {
      state.actors = payload
    },
    setUserInfo(state, payload) {
      state.userInfo = payload
    },
    setMenus(state, payload) {
      state.menus = payload
    },
    setMigratePlan(state, payload) {
      state.migratePlan = payload
    },
    setBehaviorMetadata(state, payload) {
      state.behaviorMetadata = payload
    },
    setAttrMetadata(state, payload) {
      state.attrMetadata = payload
    },
    setScatterMetadata(state, payload) {
      state.scatterMetadata = payload
    },
    setTrackUsrInfo(state, payload) {
      state.trackUsrInfo = payload
    },
  },
  actions: {},
  modules: {},
})
