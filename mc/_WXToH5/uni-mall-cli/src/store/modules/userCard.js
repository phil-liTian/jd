const state = {
  userInfo: null,
  quanNum: null,
  SeniorMember: null,
  MemberPlusInfo: null,
  codeJson: {
    barCodeUrl: '',
    //会员卡条形码
    qrCodeUrl: '',
    //会员卡二维码
    cardNo: '',
    //卡号
    cardTitle: '',
    //卡标题
    codeHide: true,
    //是否隐藏,
    qrCodeStyle: `margin-top: 32px`,
  },
  urlJson: {},
  cardInterval: null,
  noticeInfo: {
    BrandFavoriteCount: '',
    CheckinRewardRuleType: 0,
    IsCheckInToday: false,
    IsOpenCheckin: false,
    UnReadNoticeCount: '',
    checkinCount: ''
  },
  giftList: [],
  giftMemerberList: [],
  distributionData: null,
  watchToken: false,
}

const mutations = {
  SET_USERINFO: (state, data) => {
    state.userInfo = data
  },
  SET_NOTICEINFO: (state, data) => {
    if(data) {
      if(data.BrandFavoriteCount > 100) {
        data.BrandFavoriteCount = '100+'
      }
      if(data.UnReadNoticeCount > 100) {
        data.UnReadNoticeCount = '100+'
      }
      data.BrandFavoriteCount = String(data.BrandFavoriteCount)
      data.UnReadNoticeCount = String(data.UnReadNoticeCount)
      state.noticeInfo = data
    }
  },
  SET_QUANNUM: (state, data) => {
    state.quanNum = data
  },
  SET_SENIORMEMBER: (state, data) => {
    state.SeniorMember = data
  },
  SET_MEMBERPLUSINFO: (state, data) => {
    state.MemberPlusInfo = data
  },
  SET_CODEJSON: (state, data) => {
    state.codeJson = data
  },
  SET_URLJSON: (state, data) => {
    state.urlJson = data
  },
  SET_CARDINTERVAL: (state, data) => {
    state.cardInterval = data
  },
  SET_DEFAULTUSER: (state) => {
    state.userInfo = null
    state.quanNum = null
    state.SeniorMember = null
    state.MemberPlusInfo = null
    state.codeJson = {
      barCodeUrl: '',
      qrCodeUrl: '',
      cardNo: '',
      cardTitle: '',
      codeHide: true,
      qrCodeStyle: '',
    }
    state.cardInterval = null
    state.noticeInfo = {
      BrandFavoriteCount: '',
      CheckinRewardRuleType: 0,
      IsCheckInToday: false,
      IsOpenCheckin: false,
      UnReadNoticeCount: '',
      checkinCount: ''
    }
    state.giftList = []
    state.giftMemerberList = []
    state.distributionData = null
  },
  SET_GIFTLIST: (state, data) => {
    state.giftList = data
  },
  SET_GIFTMEMBERLIST: (state, data) => {
    state.giftMemerberList = data
  },
  SET_DISDATA: (state, data) => {
    state.distributionData = data
  },
  SET_WATCHTOKEN: (state) => {
    state.watchToken = true
    setTimeout(() => {
      state.watchToken = false
    }, 300)
  },
}

const actions = {
  setUserInfo({ commit }, data) {
    commit('SET_USERINFO', data)
  },
  setNoticeInfo({ commit }, data) {
    commit('SET_NOTICEINFO', data)
  },
  setQuanNum({ commit }, data) {
    commit('SET_QUANNUM', data)
  },
  setSeniorMember({ commit }, data) {
    commit('SET_SENIORMEMBER', data)
  },
  setMemberPlusInfo({ commit }, data) {
    commit('SET_MEMBERPLUSINFO', data)
  },
  setCodeJson({ commit }, data) {
    const _codeJson = state.codeJson
    commit('SET_CODEJSON', Object.assign(_codeJson, data))
  },
  setUrlJson({ commit }, data) {
    const _urlJson = state.urlJson
    commit('SET_URLJSON', Object.assign(_urlJson, data))
  },
  setCardInterval({ commit }, data) {
    commit('SET_CARDINTERVAL', data)
  },
  setDefaultUser({ commit }) {
    commit('SET_DEFAULTUSER')
  },
  setGiftList({ commit }, data) {
    commit('SET_GIFTLIST', data)
  },
  setGiftMemberList({ commit }, data) {
    commit('SET_GIFTMEMBERLIST', data)
  },
  setDisdata({ commit }, data) {
    commit('SET_DISDATA', data)
  },
  setWatchToken({ commit }) {
    commit('SET_WATCHTOKEN')
  },
}

export default {
  namespaced: true,
  state,
  mutations,
  actions,
}
