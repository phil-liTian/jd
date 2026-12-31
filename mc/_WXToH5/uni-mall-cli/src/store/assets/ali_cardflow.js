import axios from '@/libs/utils/util/request.js'
import { executeRiskCheck, getTdHeaderSafe } from '@/libs/utils/util/risk_helper'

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

  // 获取支付宝开卡链接
  async getAliOpenCardUrl({ rootGetters, rootState, dispatch }, params = {}) {
    const appID = await dispatch('getAliAppID')
    // 同盾设备指纹 header(失败自动降级为空对象)
    const tdHeader = await getTdHeaderSafe()
    // 风控相关请求参数
    const riskParams = {
      LoginType: params.loginType, // 会员卡登录传2、领卡传3
      UseRiskControl: 1, // 开启风控
      TDBlackBox: tdHeader['TD-Requested-BlackBox'], // 同盾设备指纹标识
    }
    const { d } = await axios({
      url: 'api/user/Alipay/GetCardActivateUrl',
      header: tdHeader, // 同盾设备指纹 header
      data: {
        MallID: rootGetters.mid,
        AppID: appID,
        CallbackUrl: '/api/user/Alipay/OpenCardFromAli',
        BusinessSourceID: rootState.base.bussinessSrc.BusinessSourceID,
        BusinessSourceData: rootState.base.bussinessSrc.BusinessSourceData,
        DataSource: rootState.base.userDataSource,
        ...riskParams,
      },
    })
    return d.CardActivateUrl
  },

  // 支付宝会员卡
  async registry({ dispatch }, params) {
    return new Promise(async (resolve) => {
      const aliCardUrl = await dispatch('getAliOpenCardUrl', { loginType: params.loginType })
      // eslint-disable-next-line no-undef
      const plugin = requirePlugin('alipassToolKit') // 引用名称需与 app.json 中定义名称相同
      // 支付宝开卡插件开卡
      plugin.openCard({
        url: aliCardUrl, // 商家从卡包服务端获取到的开卡链接
        callback: function (res) {
          // https://opendocs.alipay.com/mini/0137q9
          // 10000：'用户领卡成功'；10001：'用户主动退出'
          typeof params.cb === 'function' && params.cb(res)
        },
      })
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

  aliCardLogin({ dispatch, state }, params = {}) {
    return new Promise(async (resolve) => {
      const _miniOpenId = state.miniOpenId
      let res = null
      if (!_miniOpenId) {
        my.getAuthCode({
          scopes: 'auth_base',
          success: async (res1) => {
            res = await dispatch('aliCardLoginPost', { AuthCode: res1.authCode, ...params })
            resolve(res)
          },
        })
      } else {
        res = await dispatch('aliCardLoginPost', params)
        resolve(res)
      }
    })
  },
  async aliCardLoginPost({ commit, rootGetters, state }, params) {
    return new Promise(async (resolve) => {
      const miniOpenId = state.miniOpenId
      const SignID = state.signId
      const lightUid = state.lightUid
      const { d, m, e } = await executeRiskCheck({
        bizType: 'MEMBER',
        sendRequest: (tdHeader, riskVerifyData) =>
          axios({
            url: 'api/user/Alipay/Login', // _Risk
            header: tdHeader,
            data: {
              MallID: rootGetters.mid,
              AppID: rootGetters.appId,
              LightUID: lightUid,
              OpenID: miniOpenId,
              SignID,
              ...params,
              ...riskVerifyData,
            },
          }),
      })
      // 触发风控直接返回结果
      if (m === 354) {
        return resolve({ d, m, e })
      }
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
        //黑名单拦截，手机号登录需要这两个参数
        if (m === -1 || m === 353 || m === 355) {
          if (d) {
            commit('setSignId', d.SignID)
            commit('setMnOpenId', d.OpenID)
          }
        }
      }
      resolve({ d, m, e })
    })
  },
}
export default {
  actions,
}
