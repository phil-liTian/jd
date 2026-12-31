import axios from 'libs/utils/util/request.js'
import store from 'store/index'
import Storage from 'libs/utils/util/storage'
import { executeRiskCheck } from '@/libs/utils/util/risk_helper'
const actions = {
  // 获取微信公众号appid
  async getWxAppid({ commit, rootGetters, state }) {
    return new Promise(async (resolve) => {
      let appid = ''
      if (state.wxAppid) {
        return resolve(state.wxAppid)
      }
      const res = await axios({
        url: 'api/home/MP/GetWxConfig?_type=5',
        data: {
          MallID: rootGetters.mid,
          SigUrl: location.href,
        },
      })
      if (res.m === 1) {
        appid = res.d.appid
        commit('setWxAppid', appid)
      }
      resolve(appid)
    })
  },
  // getCode
  wxGetCode({ dispatch, state }) {
    return new Promise(async (resolve) => {
      const wxAppid = await dispatch('getWxAppid')
      const u = encodeURIComponent(location.href)
      const url = `https://open.weixin.qq.com/connect/oauth2/authorize?appid=${wxAppid}&redirect_uri=${u}&response_type=code&scope=snsapi_base&state=login&component_appid=${store.getters.componentAppid}#wechat_redirect`
      const params = new URL(document.location).searchParams
      if (state.miniOpenId && state.signId) {
        return resolve(false)
      }
      const isLoginState = params.get('state') === 'login'
      const AuthCode = params.get('code')
      if (isLoginState && AuthCode) {
        return resolve(AuthCode)
      } else {
        // 跳转到 oauth2 授权页面
        window.location.replace(url)
      }
    })
  },
  // 微信公众号自动登录
  async wxH5LoginPost({ dispatch, commit, rootGetters }, params) {
    return new Promise(async (resolve) => {
      if (!params.AuthCode) {
        resolve()
        return
      }
      const { d = {}, m } = await executeRiskCheck({
        bizType: 'MEMBER',
        sendRequest: (tdHeader, riskVerifyData) =>
          axios({
            url: 'api/user/Wechat/LoginByAuthCode', // _Risk
            header: tdHeader,
            data: {
              MallID: rootGetters.mid,
              AuthCode: params.AuthCode,
              ...riskVerifyData,
            },
          }),
      })
      // 触发风控直接返回结果
      if (m === 354) {
        return resolve()
      }
      if (m === 1 || m === 328) {
        // 取不到用户时，清除垃圾缓存
        if (!d.Token) {
          commit('cleanStorage')
          commit('cleanSignStorage')
        }
        commit('setMobile', d.Mobile)
        commit('setUid', d.UID)
        d.Token && commit('setToken', `${d.Token},${d.ProjectType}`)
        commit('setSignId', d.SignID)
        commit('setMnOpenId', d.OpenID)
        //todo应该接口包好返回lightuid
        await dispatch('getLightUid')
      } else {
        //清除垃圾缓存
        commit('cleanStorage')
        commit('cleanSignStorage')
        if (m === -1 || m === 353 || m === 355) {
          if (d) {
            commit('setSignId', d.SignID)
            commit('setMnOpenId', d.OpenID)
          }
        }
      }
      resolve()
    })
  },
  // 验证集团商场登录态
  checkToken({ rootGetters }) {
    return new Promise(async (resolve) => {
      const isLogin = Storage.getCookie('_token')
      if (!isLogin) {
        return resolve(false)
      }
      const { d = {} } = await axios({
        url: 'api/user/User/CheckToken',
        data: {
          MallID: rootGetters.mid,
        },
        cancelAuth: true,
      })
      const flag = (d.IsGroup && d.IsAvailableMall && d.IsAvailableToken) || false
      resolve(flag)
    })
  },
}
export default {
  actions,
}
