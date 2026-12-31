import axios from '@/libs/utils/util/request.js'
import Storage from '@/libs/utils/util/storage'
import guid from '@/libs/utils/extra_library/guid'
//
import ali_cardflow from '../assets/ali_cardflow'
import wx_login from '../assets/wx_login'
import wx_h5_login from '../assets/wx_h5_login'
import union_cardflow from '../assets/union_cardflow'
import add_lightuid from '../assets/add_lightuid'
import { executeRiskCheck } from '@/libs/utils/util/risk_helper'
const state = {
  uuid: '',
  token: '',
  miniOpenId: '',
  //轻用户（无手机号）
  lightUid: '',
  mobile: '',
  uid: '',
  //openid签名
  signId: '',
  // 微信公众号openid
  wxOpenId: '',
  // 微信公众号appid
  wxAppid: '',
}
const mutations = {
  init(state) {
    // 旧版mobile
    let _u_mobile = Storage.getCookie('_userInfo')
    if (_u_mobile) {
      _u_mobile = _u_mobile.split('=')[1]
    }
    state.mobile = Storage.getCookie('_mobile') || _u_mobile
    state.signId = Storage.getCookie('_signId')
    state.uid = Storage.getCookie('_uid')
    state.uuid = Storage.getCookie('_uuid')
    state.token = Storage.getCookie('_token')
    state.miniOpenId = Storage.getCookie('_miniOpenId') || Storage.getCookie('_wx_authid')
    state.lightUid = Storage.getCookie('_lightUid')
    state.wxOpenId = Storage.getCookie('_wxOpenId')
    state.wxAppid = Storage.getCookie('_wxAppid')
  },
  /**
   * 游客标识，把埋点数据关联到登录后的user上，仅用于BI
   * uuid + mid组合产生唯一，切换商场时无需重置uuid，可继续使用缓存中
   */
  createUuid(state) {
    let uuid = Storage.getCookie('UUID')
    if (!uuid) {
      uuid = guid.createUuid().ToString('N')
      Storage.setCookie('_uuid', uuid)
    }
    state.uuid = uuid
  },
  setMobile(state, v) {
    if (v) {
      Storage.setCookie('_mobile', v)
      state.mobile = v
      // 旧版h5
      Storage.setCookie('_userInfo', `mobile=${v}`)
    }
  },
  setSignId(state, v) {
    if (v) {
      Storage.setCookie('_signId', v)
      state.signId = v
    }
  },
  setUid(state, id) {
    if (id) {
      Storage.setCookie('_uid', id)
      state.uid = id
    }
  },
  setToken(state, token) {
    if (token) {
      Storage.setCookie('_token', token)
      state.token = token
    }
  },
  setMnOpenId(state, id) {
    if (id) {
      Storage.setCookie('_miniOpenId', id)
      Storage.setCookie('_wx_authid', id)
      state.miniOpenId = id
    }
  },
  setLightUid(state, id) {
    if (id) {
      Storage.setCookie('_lightUid', id)
      state.lightUid = id
    }
  },
  setWxOpenId(state, id) {
    if (id) {
      Storage.setCookie('_wxOpenId', id)
      state.wxOpenId = id
    }
  },
  // 清除用户身份
  cleanStorage(state) {
    state.uid = ''
    state.token = ''
    state.mobile = ''
    Storage.removeCookie('_uid')
    Storage.removeCookie('_token')
    Storage.removeCookie('_mobile')
    Storage.removeCookie('_userInfo')
  },
  // 签名失败、mid切换
  cleanSignStorage() {
    state.signId = ''
    Storage.removeCookie('_signId')
    state.miniOpenId = ''
    Storage.removeCookie('_miniOpenId')
    Storage.removeCookie('_wx_authid')
    state.wxAppid = ''
    Storage.removeCookie('_wxAppid')
    state.lightUid = ''
    Storage.removeCookie('_lightUid')
  },
  /**
   * 退出登录，后端需解除用户关联openid、miniopenid、redis _token删除
   * 不解绑就会出现根据openid自动登录的情况
   */
  logOut() {},
  // 公众号appid
  setWxAppid(state, id) {
    if (id) {
      state.wxAppid = id
      Storage.setCookie('_wxAppid', id)
    }
  },
}
const actions = {
  ...ali_cardflow.actions,
  ...wx_login.actions,
  ...add_lightuid.actions,
  ...union_cardflow.actions,
  ...wx_h5_login.actions,
  // 经典注册即登录
  async classicsReg({ commit, rootGetters, state, rootState }, param) {
    let res, d
    /**
     * 登录渠道channel
     * 纯H5: h5
     * 支付宝短信：ali
     * 云闪付快捷/短信：yun
     * 微信快捷(小程序)：wx1
     * 微信短信(小程序/公众号)：wx2
     * 账号：pwd
     */
    let channel = 'h5'
    const pf = rootGetters.platform
    if (pf === 'mp-alipay') {
      channel = 'ali'
    }
    if (rootGetters.isInsideWallet) {
      channel = 'yun'
    }
    if (rootGetters.isInsideWechat) {
      channel = 'wx2'
    }
    if (param?.isAccountLog) {
      channel = 'pwd'
    }
    // 支付宝经典
    if (channel === 'ali') {
      res = await executeRiskCheck({
        bizType: 'MEMBER',
        sendRequest: (tdHeader, riskVerifyData) => {
          uni.showLoading({
            title: '登录中...',
            mask: true,
          })
          return axios({
            url: 'api/user/Alipay/RegisterIsLogin', // _Risk
            header: tdHeader,
            data: {
              MallID: rootGetters.mid,
              OpenID: state.miniOpenId,
              AppID: rootGetters.appId,
              SignID: state.signId,
              Mobile: param.mobile,
              VCode: param.vcode || '',
              LoginType: param.loginType,
              LightUID: state.lightUid,
              BusinessSourceID: rootState.base.bussinessSrc.BusinessSourceID,
              BusinessSourceData: rootState.base.bussinessSrc.BusinessSourceData,
              DataSource: rootState.base.userDataSource,
              ...riskVerifyData,
            },
          })
        },
      })
    }
    // 云闪付
    if (channel === 'yun') {
      res = await axios({
        url: 'api/user/Yunshanfu/RegisterIsLogin',
        data: {
          MallID: rootGetters.mid,
          OpenID: state.miniOpenId,
          AppID: rootGetters.appId,
          SignID: state.signId,
          Mobile: param.mobile,
          VCode: param.vcode || '',
          LoginType: param.loginType,
          LightUID: state.lightUid,
          BusinessSourceID: rootState.base.bussinessSrc.BusinessSourceID,
          BusinessSourceData: rootState.base.bussinessSrc.BusinessSourceData,
          DataSource: rootState.base.userDataSource,
          AuthCode: param.AuthCode,
        },
      })
    }
    // 公众号短信验证码注册登录
    if (channel === 'wx2') {
      res = await executeRiskCheck({
        bizType: 'MEMBER',
        sendRequest: (tdHeader, riskVerifyData) =>
          axios({
            url: 'api/user/Wechat/RegisterIsLogin', // _Risk
            header: tdHeader,
            data: {
              MallID: rootGetters.mid,
              Mobile: param.mobile,
              VCode: param.vcode,
              AuthCode: '',
              OpenID: state.miniOpenId,
              SignID: state.signId,
              LoginType: param.loginType,
              LightUID: state.lightUid,
              BusinessSourceID: rootState.base.bussinessSrc.BusinessSourceID,
              BusinessSourceData: rootState.base.bussinessSrc.BusinessSourceData,
              DataSource: rootState.base.userDataSource,
              ...riskVerifyData,
            },
          }),
      })
    }
    // 纯H5短信验证码登录
    if (channel === 'h5') {
      // 普通H5手机登录
      res = await executeRiskCheck({
        bizType: 'MEMBER',
        sendRequest: (tdHeader, riskVerifyData) =>
          axios({
            url: 'api/user/User/RegisterIsLogin', // _Risk
            header: tdHeader,
            data: {
              MallID: rootGetters.mid,
              Mobile: param.mobile,
              SNSType: rootState.base.snsType,
              OauthID: null,
              Pwd: '',
              VCode: param.vcode,
              LoginType: param.loginType,
              Scene: 4,
              // 备注：验证码参数后端没处理，本次不需要改造
              GraphicType: 2,
              GraphicVCode: param.graphicvcode,
              Keyword: param.keyword,
              BusinessSourceID: rootState.base.bussinessSrc.BusinessSourceID,
              BusinessSourceData: rootState.base.bussinessSrc.BusinessSourceData,
              DataSource: rootState.base.userDataSource,
              ...riskVerifyData,
            },
          }),
      })
    }
    // 密码登录
    if (channel === 'pwd') {
      res = await axios({
        url: 'api/passport/v2/user/Login',
        data: {
          MallID: rootGetters.mid,
          Mobile: param.Mobile,
          SNSType: rootState.base.snsType,
          OauthID: state.miniOpenId,
          Pwd: param.Pwd,
          Keyword: param.Keyword,
          VCode: param.VCode,
          LoginType: param.LoginType,
          Scene: 4,
          GraphicType: 2,
          GraphicVCode: param.GraphicVCode,
          DataSource: rootState.base.userDataSource,
          BusinessSourceID: rootState.base.bussinessSrc.BusinessSourceID,
          BusinessSourceData: rootState.base.bussinessSrc.BusinessSourceData,
        },
      })
    }
    d = res?.d
    // 触发风控直接返回结果
    if (['ali', 'wx2', 'h5'].includes(channel) && [354].includes(res.m)) {
      return { d, m: res.m, e: res.e }
    }
    if (res.m === 1) {
      // 取不到用户时，清除垃圾缓存
      if (!d.Token) {
        commit('cleanStorage')
      }
      commit('setMobile', channel === 'pwd' ? param.Mobile : d.Mobile)
      commit('setUid', d.UID)
      d.Token && commit('setToken', `${d.Token},${d.ProjectType}`)
      commit('setMnOpenId', d.OpenID)
      commit('setLightUid', d.LightUID)
    } else {
      // 取不到用户时，清除垃圾缓存
      if (!d?.Token) {
        commit('cleanStorage')
      }
      if (res?.m === -1 || res?.m === 353 || res?.m === 355) {
        if (d) {
          commit('setMnOpenId', d.OpenID)
          commit('setLightUid', d.LightUID)
        }
      }
    }
    return { d, m: res.m, e: res.e }
  },
  async getLightUid({ commit, rootGetters, state }) {
    let _lightUid = state.lightUid
    return new Promise(async (resolve) => {
      if (_lightUid) {
        return resolve(_lightUid)
      }
      if (state.miniOpenId) {
        try {
          const res = await axios({
            url: `${process.env.VUE_APP_API_LITEAPP}/identitys/GetLightUID`,
            data: {
              MallID: rootGetters.mid,
              APPUUID: state.miniOpenId,
            },
          })
          if (res.m === 1) {
            _lightUid = res.d.LightUID
            commit('setLightUid', _lightUid)
          }
        } catch (e) {}
      }
      resolve(_lightUid)
    })
  },
}
export default {
  namespaced: true,
  state,
  mutations,
  actions,
}
