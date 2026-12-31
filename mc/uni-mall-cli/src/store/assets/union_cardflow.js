import axios from '@/libs/utils/util/request.js'
const actions = {
  // 获取云闪付开卡配置
  async getUnionConfig({ rootGetters }) {
    return new Promise(async (resolve) => {
      const { d } = await axios({
        url: 'api/user/Yunshanfu/GetOpenCardConfig',
        data: {
          MallID: rootGetters.mid,
        },
      })
      resolve(d)
    })
  },
  // 获取云闪付领卡地址
  async getUnionCardUrl({ rootGetters }) {
    return new Promise(async (resolve) => {
      const { d } = await axios({
        url: 'api/user/Yunshanfu/GetCardActivateUrl',
        data: {
          MallID: rootGetters.mid,
        },
      })
      resolve(d)
    })
  },
  // 查询用户开卡状态
  async getUnionCardStatus({ rootGetters, state }) {
    return new Promise(async (resolve) => {
      const { d, m, e } = await axios({
        url: 'api/user/Yunshanfu/GetOpenCardStatus',
        data: {
          MallID: rootGetters.mid,
          UID: state.uid,
          OpenID: state.miniOpenId,
        },
      })
      resolve({ d, m, e })
    })
  },
  unionCardLogin({ dispatch, state }) {
    return new Promise(async (resolve) => {
      const _miniOpenId = state.miniOpenId
      let res = null
      if (!_miniOpenId) {
        upsdk.appletAuth({
          success: async (res1) => {
            res = await dispatch('unionCardLoginPost', { AuthCode: res1.code })
            resolve(res)
          },
          fail: function () {},
        })
      } else {
        res = await dispatch('unionCardLoginPost')
        resolve(res)
      }
    })
  },
  async unionCardLoginPost({ commit, rootGetters, state }, params) {
    return new Promise(async (resolve) => {
      const miniOpenId = state.miniOpenId
      const SignID = state.signId
      const lightUid = state.lightUid
      const { d, m, e } = await axios({
        url: 'api/user/Yunshanfu/Login',
        data: {
          MallID: rootGetters.mid,
          AppID: rootGetters.appId,
          LightUID: lightUid,
          OpenID: miniOpenId,
          SignID,
          ...params,
        },
      })
      if (m === 1 || m === 328) {
        // 取不到用户时，清除垃圾缓存
        if (!d.Token) {
          commit('cleanStorage')
        }
        commit('setMobile', d.Mobile)
        commit('setSignId', d.SignID)
        commit('setUid', d.UID)
        d.Token && commit('setToken', `${d.Token},${d.ProjectType}`)
        commit('setMnOpenId', d.OpenID)
        commit('setLightUid', d.LightUID)
      } else {
        // signID 签名失败m:-2,  其他m:-1
        commit('cleanStorage')
        commit('cleanSignStorage')
      }
      resolve({ d, m, e })
    })
  },
  // 激活会员卡/Yunshanfu/CardActivate
  async cardActivate({ rootGetters, state }) {
    return new Promise(async (resolve) => {
      const { d, m, e } = await axios({
        url: 'api/user/Yunshanfu/CardActivate',
        data: {
          MallID: rootGetters.mid,
          UserID: state.uid,
          OpenID: state.miniOpenId,
          SignID: state.signId,
        },
      })
      resolve({ d, m, e })
    })
  },
  // 获取云闪付appid
  unionpayId({ commit, rootGetters }) {
    return new Promise(async (resolve) => {
      const res = await axios({
        url: 'api/user/Yunshanfu/GetAppID',
        data: { MallID: rootGetters.mid },
      })
      commit('base/setUnionpayId', res.d, { root: true })
      resolve({ d: res.d, m: res.m, e: res.e })
    })
  },
}
export default {
  actions,
}
