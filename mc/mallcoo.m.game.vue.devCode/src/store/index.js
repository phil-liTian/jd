import Vue from 'vue'
import Vuex from 'vuex'
import router from '@/router/index'
// import share from '../utils/share'

Vue.use(Vuex)

export default new Vuex.Store({
  state: {
    isShare: false,
    isLogin: false,
    getJifenStatus: false,
    jifenText: '积分',
    details: {},
    app: 'wx',
    domain: '/views',
    appMain: '/pages/index/index?url=',
    // appIdentity: '/pages/identity/identity',
    appIdentity: `/pages/index/index?url=`,
    appHome: '/views/home/index/index',
    token: '',
    cloudpay: false,
    trackOpts: {},
  },
  mutations: {
    setShare (state, shareObj) {
      state.isShare = shareObj
    },
    setLogin (state, loginStatus) {
      state.isLogin = loginStatus
    },
    setJifenStatus (state, status) {
      state.getJifenStatus = status
    },
    setJifenText (state, text) {
      state.jifenText = text
    },
    setDetails (state, shareData) {
      state.details = shareData
    },
    setApp (state, data) {
      state.app = data
      state.domain = data == 'alipay' ? '/v' : '/views'
      state.appMain =
        data == 'alipay' ? '/v/index/index?url=' : '/pages/index/index?url='
      // state.appIdentity = data == 'alipay' ? '/v/index/identity': '/pages/identity/identity'
      state.appIdentity = data == 'alipay' ? '/v/index/index?url=' : `/pages/index/index?url=`
      state.appHome =
        data == 'alipay' ? '/v/index/index' : '/views/home/index/index'
    },
    setToken (state, token) {
      state.token = token
    },
    setCloudPay (state) {
      var agent = navigator.userAgent.toLowerCase()
      state.cloudpay =
        new RegExp(/(com.unionpay.chsp)/).test(agent) ||
        new RegExp(/(com.unionpay.mobilepay)/).test(agent)
    },
    setTrackOpts (state, data) {
      state.trackOpts = data
    },
  },
  actions: {
    setActionDetails ({ state, commit }, that) {
      // mcv.trackView({ name: that.$route.meta.name, $self: that, st_rid: that.$route.query.id, st_title: that.shareData.Name })
      commit('setDetails', that.shareData)
    },
  },
  modules: {
    modulesA: {
      state: {
        test: 'moduleA/test',
      },
      setA (state, test) {
        state.test = test
      },
    },
  },
})
