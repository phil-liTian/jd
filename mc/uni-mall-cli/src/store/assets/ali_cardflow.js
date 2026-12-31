import axios from '@/libs/utils/util/request.js'
const actions = {
  // 获取支付宝开卡配置
  async getAliConfig({ rootGetters }) {
    return new Promise(async (resolve) => {
      const { d } = await axios({
        url: 'api/user/Alipay/GetConfig',
        data: {
          MallID: rootGetters.mid,
        },
      })
      resolve(d)
    })
  },

  // 获取支付宝 AppID
  async getAliAppID({ rootGetters }) {
    const { d } = await axios({
      url: 'api/user/Alipay/GetAppID',
      data: {
        MallID: rootGetters.mid,
        AppType: 0,
      },
    })
    return d.AppID
  },

  // 获取支付宝开卡参数
  async getAliOpenCardUrl({ rootGetters, rootState }) {
    const { m, d } = await axios({
      url: 'api/user/Alipay/GetOpenCardParams',
      data: {
        MallID: rootGetters.mid,
        BusinessSourceID: rootState.base.bussinessSrc.BusinessSourceID,
        BusinessSourceData: rootState.base.bussinessSrc.BusinessSourceData,
        DataSource: rootState.base.userDataSource,
      },
    })
    return { m, d }
  },

  // 获取支付宝开卡链接(老接口，新开卡参数获取失败时降级使用)
  async getAliCardActivateUrl({ rootGetters, rootState, dispatch }) {
    const appID = await dispatch('getAliAppID')
    const { d } = await axios({
      url: 'api/user/Alipay/GetCardActivateUrl',
      data: {
        MallID: rootGetters.mid,
        AppID: appID,
        CallbackUrl: '/api/user/Alipay/OpenCardFromAli',
        BusinessSourceID: rootState.base.bussinessSrc.BusinessSourceID,
        BusinessSourceData: rootState.base.bussinessSrc.BusinessSourceData,
        DataSource: rootState.base.userDataSource,
      },
    })
    return (d && d.CardActivateUrl) || ''
  },

  // 支付宝会员卡
  async registry({ dispatch }, params) {
    return new Promise(async (resolve) => {
      const { m, d } = await dispatch('getAliOpenCardUrl')
      // eslint-disable-next-line no-undef
      const plugin = requirePlugin('alipassToolKit') // 引用名称需与 app.json 中定义名称相同
      // 开卡调用(新接口传模板参数、老接口传 url)
      const openCard = (cardParams) => {
        plugin.openCard({
          ...cardParams,
          callback: function (res) {
            // https://opendocs.alipay.com/mini/0137q9
            // 10000：'用户领卡成功'；10001：'用户主动退出'
            typeof params.cb === 'function' && params.cb(res)
          },
        })
      }
      if (m === 1) {
        openCard({
          cardParams: {
            templateId: d.TemplateId,
            templateAppId: d.TemplateAppId,
            outString: d.OutString,
            pageType: d.PageType,
          },
        })
      } else {
        // 新开卡参数获取失败时，降级走老接口获取开卡链接
        const aliCardUrl = await dispatch('getAliCardActivateUrl')
        if (!aliCardUrl) {
          return resolve()
        }
        // url: 商家从卡包服务端获取到的开卡链接
        openCard({ url: aliCardUrl })
      }
      resolve()
    })
  },

  // 查询用户开卡状态
  async getOpenCardStatus({ rootGetters, state }) {
    return new Promise(async (resolve) => {
      const { d, m, e } = await axios({
        url: 'api/user/Alipay/GetOpenCardStatus',
        data: {
          MallID: rootGetters.mid,
          UID: state.uid,
          OpenID: state.miniOpenId,
        },
      })
      resolve({ d, m, e })
    })
  },

  aliCardLogin({ dispatch, state }) {
    return new Promise(async (resolve) => {
      const _miniOpenId = state.miniOpenId
      let res = null
      if (!_miniOpenId) {
        my.getAuthCode({
          scopes: 'auth_base',
          success: async (res1) => {
            res = await dispatch('aliCardLoginPost', { AuthCode: res1.authCode })
            resolve(res)
          },
        })
      } else {
        res = await dispatch('aliCardLoginPost')
        resolve(res)
      }
    })
  },
  async aliCardLoginPost({ commit, rootGetters, state }, params) {
    return new Promise(async (resolve) => {
      const miniOpenId = state.miniOpenId
      const SignID = state.signId
      const lightUid = state.lightUid
      const { d, m, e } = await axios({
        url: 'api/user/Alipay/Login',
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
}
export default {
  actions,
}
