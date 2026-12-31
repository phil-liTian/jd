const state = {
  mainClass: {
    home: 'wrap wrap_v2',
    custom: 'wrap wrap_v2',
    shopping: 'wrap wrap_v2',
    payvip: 'wrap wrap_v2',
  },
  bottomHeight: {
    home: `calc(10px + var(--safe-bottom))`,
    userCenter: `calc(10px + var(--safe-bottom))`,
    custom: `calc(10px + var(--safe-bottom))`,
    shopping: `calc(10px + var(--safe-bottom))`,
    payvip: `calc(10px + var(--safe-bottom))`,
  },
  disabledScrollPage: false,
  isReachBottom: {
    home: false,
    custom: false,
    shopping: false,
    user: false,
  },
  setMallStatus: 0,
  scene: '',
  mallInfoList: [],
  isAutoBackIcon: false,
  payVipCardSwiper: {
    CardLevelID: '',
    CardLevelName: '',
    hideComponent: false,
  },
  payvipShareData: {
    title: '付费会员',
    path: '',
    imageUrl: '',
  },
}

const mutations = {
  SET_MAINCLASS: (state, { mainClass, key }) => {
    state.mainClass[key] = mainClass
  },
  SET_BOTTOMHEIGHT: (state, { bottomHeight, key }) => {
    state.bottomHeight[key] = bottomHeight
  },
  SET_SCROLLPAGE: (state, disabledScrollPage) => {
    state.disabledScrollPage = disabledScrollPage
  },
  SET_REACHBOTTOM: (state, key) => {
    state.isReachBottom[key] = true
    setTimeout(() => {
      state.isReachBottom[key] = false
    }, 500)
  },
  SET_DEFAULTSTATE: (state, key = 'home') => {
    state.disabledScrollPage = false
    state.mainClass[key] = 'wrap wrap_v2'
  },
  SET_MALLSTATUS: (state, data) => {
    state.setMallStatus = data
  },
  SET_SCENE: (state, data) => {
    state.scene = data
  },
  SET_MALLINFOLIST: (state, data) => {
    state.mallInfoList = data
  },
  SET_AUTOBACKICON: (state, data) => {
    state.isAutoBackIcon = data
  },
  SET_PAYVIPCARDSWIPER: (state, data) => {
    state.payVipCardSwiper = data
  },
  SET_PAYVIPSHARE: (state, data) => {
    state.payvipShareData = data
  },
}

const actions = {
  setMainClass({ commit }, { mainClass, key }) {
    commit('SET_MAINCLASS', { mainClass, key })
  },
  setBottomHeight({ commit }, { bottomHeight, key }) {
    commit('SET_BOTTOMHEIGHT', { bottomHeight, key })
  },
  setDisScrollPage({ commit }, disabledScrollPage) {
    commit('SET_SCROLLPAGE', disabledScrollPage)
  },
  setReachBottom({ commit }, key) {
    commit('SET_REACHBOTTOM', key)
  },
  setDefaultHead({ commit }, key) {
    commit('SET_DEFAULTSTATE', key)
  },
  setMall_Status({ commit }, data) {
    commit('SET_MALLSTATUS', data)
  },
  setScene({ commit }, data) {
    commit('SET_SCENE', data)
  },
  setMallInfoList({ commit }, data) {
    commit('SET_MALLINFOLIST', data)
  },
  setAutoBackIcon({ commit }, data) {
    commit('SET_AUTOBACKICON', data)
  },
  setPayVipCardSwiper({ commit }, data) {
    commit('SET_PAYVIPCARDSWIPER', data)
  },
  setPayVipShare({ commit }, data) {
    commit('SET_PAYVIPSHARE', data)
  },
}

export default {
  namespaced: true,
  state,
  mutations,
  actions,
}
