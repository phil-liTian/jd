import axios from '@/libs/utils/util/request.js'
import common from '@/libs/utils/common.js'
const actions = {
  async getWxMiniOpenIdSync({ commit, rootGetters, dispatch, state }) {
    return new Promise((resolve) => {
      let _miniOpenId = state.miniOpenId
      if (_miniOpenId) {
        resolve(_miniOpenId)
      } else {
        wx.login({
          success: async ({ code }) => {
            const d1 = await axios({
              url: `${process.env.VUE_APP_API_LITEAPP}/identitys/GetWxMiniOpenID`,
              data: {
                AppId: rootGetters.appId,
                MallId: rootGetters.mid,
                AuthCode: code,
              },
            })
            _miniOpenId = d1.d.WxMiniOpenId
            if (!_miniOpenId) {
              uni.showToast({
                title: '商场授权失败',
                icon: 'none',
                duration: 2000,
              })
              return
            }
            commit('setMnOpenId', _miniOpenId)
            resolve(_miniOpenId)
          },
        })
      }
    })
  },
  // 注册
  async wxRegister({ commit, rootGetters, state, rootState, dispatch }, param) {
    return new Promise(async (resolve) => {
      wx.login({
        success: async ({ code }) => {
          const { d, m } = await axios({
            url: `${process.env.VUE_APP_API_LITEAPP}/identitys/LoginV3`,
            data: {
              MallID: rootGetters.mid,
              WeChatMiniProgramOpenID: await dispatch('getWxMiniOpenIdSync'),
              AppID: rootGetters.appId,
              InternationalMobileCode: '',
              WeChatOpenID: state.wxOpenId,
              Code: code,
              EncryptedData: param.encryptedData,
              Iv: param.iv,
              SMSType: 1, //短信验证码类型
              Scene: 1,
              GraphicType: 2,
              BusinessSourceID: rootState.base.BusinessSourceID,
              BusinessSourceData: rootState.base.BusinessSourceData,
              LightUID: await dispatch('getLightUid'),
            },
          })
          if (m === 1) {
            // 取不到用户时，清除垃圾缓存
            if (!d.Token) {
              commit('cleanStorage')
            }
            commit('setMobile', d.Mobile)
            commit('setUid', d.UID)
            d.Token && commit('setToken', `${d.Token},${d.ProjectType}`)
            commit('setMnOpenId', d.OpenID)
            commit('setLightUid', d.LightUID)
          }
          resolve({ d, m })
        },
      })
    })
  },
  // 登录
  async wxLoginPost({ commit, rootGetters, state, rootState, dispatch }) {
    return new Promise(async (resolve) => {
      const _token = state.token
      if (_token) {
        // 已登录直接返回
        return resolve({ m: 1 })
      }
      // 前置获取轻用户
      const { d, m } = await axios({
        url: `${process.env.VUE_APP_API_LITEAPP}/identitys/LoginForThirdV2`,
        data: {
          MallID: rootGetters.mid,
          AppID: rootGetters.appId,
          OpenID: await dispatch('getWxMiniOpenIdSync'),
          // 公众号openid
          WxOpenID: rootGetters.wxOpenID,
          NotVCodeAndGraphicVCode: true,
          SNSType: rootState.base.snsType,
          Mobile: state.mobile,
          LightUID: await dispatch('getLightUid'),
        },
      })
      if (m === 1) {
        // 取不到用户时，清除垃圾缓存
        if (!d.Token) {
          commit('cleanStorage')
        }
        commit('setMobile', d.Mobile)
        commit('setUid', d.UID)
        d.Token && commit('setToken', `${d.Token},${d.ProjectType}`)
        commit('setMnOpenId', d.OpenID)
      }
      resolve({ d, m })
    })
  },
  // 开卡
  async openCard({ rootGetters, rootState, dispatch }, param) {
    return new Promise(async (resolve) => {
      const { d, m, e } = await axios({
        url: 'api/user/user/OpenOrBindCard',
        data: {
          MallID: rootGetters.mid,
          Mobile: param.mobileV,
          mcSetting: param.settings,
          RefID: param.refID,
          SNSType: rootState.base.snsType,
          DataSource: rootState.base.userDataSource,
          IsHavePwd: param.IsHavePwd,
          Pwd: param.pwd,
          OauthID: rootGetters.wxOpenId,
          MiniOpenID: rootGetters.miniOpenId,
          BusinessSourceID: rootState.base.bussinessSrc.BusinessSourceID,
          BusinessSourceData: rootState.base.bussinessSrc.BusinessSourceData,
          InvitedUID: common.getCookie('_inviterid'),
        },
      })
      if (m === 1) {
        // 跳过成功页，直接返回
        if (param.skipSuccessPage) {
          common.goRoutePage({ url: param.redirectUrl, routeType: 'replaceAll' })
          return
        }
        common.goRoutePage({ url: '/v/user/obc/success', query: { redirectUrl: param.redirectUrl }, routeType: 'replaceAll' })
        return
      } else if (m === 307) {
        uni.showToast({
          title: '已是本商场会员',
          icon: 'none',
          duration: 2000,
        })
      } else {
        uni.showToast({
          title: e,
          icon: 'none',
          duration: 2000,
        })
      }
      setTimeout(() => {
        common.goRoutePage({ url: param.redirectUrl, routeType: 'replaceAll' })
      }, 2000)
      resolve({ d, m, e })
    })
  },
}
export default {
  actions,
}
