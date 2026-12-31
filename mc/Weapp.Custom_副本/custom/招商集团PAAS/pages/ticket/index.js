var common = require('../../utils/common')
const { deepDecodeURIComponent } = require('../../utils/util/util.js')
import siteCommon from '../../utils/config/site.js'
const api = require('../../utils/config/api.js')

Page({
  data: {
    ticket: '',
    url: '',
    isVisible: false,
  },
  onShow: function () { },
  onLoad: async function (options) {
    let url = ''
    // 携带mid的url
    if (options.url !== 'mall') {
      await this.matchUrlMid(options.url)
      url = deepDecodeURIComponent(options.url)
      getApp().globalData.notSwitchMallByLocation = true
    } else {
      url = `https://m-bms.cmsk1979.com/a/home/${getApp().globalData.mallId}`
    }
    this.setData({ url, ticket: options.ticket })

    // 已登录
    if (common.getAuthToken()) {
      this.checkTicket()
      return
    }
    // 未登录
    try {
      await this.login()
    } catch (e) { }
  },
  // 校验ticket
  checkTicket() {
    const self = this
    // 获取ticket
    common.invokeAPI(
      `${getApp().globalData.domain}api/zssk/ticket/verify`,
      { mallId: getApp().globalData.mallId, thTickect: this.data.ticket },
      {
        successCallback: function (res) {
          // 不一致时弹窗,退出当前账号
          if (res.m === 1 && res?.d?.bizCode === 5010) {
            self.setData({ isVisible: true })
            return
          }
          common.goRoutePage(self.data.url, 'redirectTo')
        },
        errorCallback: function () {
          common.goRoutePage(self.data.url, 'redirectTo')
        },
      }
    )
  },
  // 登录
  login() {
    const self = this
    return new Promise((resolve, reject) => {
      try {
        common.getcode(function (code) {
          common.invokeAPI(
            `${getApp().globalData.domain}api/passport/wx/mp/login`,
            {
              mallId: getApp().globalData.mallId,
              mpAppId: getApp().globalData.appId,
              mpAuthCode: code,
            },
            {
              successCallback: function (res) {
                if (res.m == 1) {
                  res.d?.token && common.setCookie(siteCommon.Cookie_TokenName, `${res.d.token},${res.d.projectType}`)
                  res.d?.userId && common.setCookie(siteCommon.Cookie_UidName, res.d.userId)
                  res.d?.mpOpenId && common.setCookie(siteCommon.Cookie_MiniProgramOpenIDName, res.d.mpOpenId)
                  res.d?.unionId && common.setCookie(siteCommon.Cookie_MiniProgramUnionIDName, res.d.unionId)
                  res.d?.lightUid && common.setCookie(siteCommon.Cookie_LightUID, res.d.lightUid)
                  self.checkTicket()
                  return resolve()
                }
                common.goRoutePage(self.data.url, 'redirectTo')
                reject()
              },
              errorCallback: function () {
                common.goRoutePage(self.data.url, 'redirectTo')
                reject()
              },
            }
          )
        })
      } catch (err) {
        common.goRoutePage(self.data.url, 'redirectTo')
        reject()
      }
    })
  },
  // 匹配url mid（兼容旧版H5、v站点）
  matchUrlMid(url) {
    const urlRegex = /(?:^\/|cmsk1979\.com\/[^?]*)(\d{5})/
    const urlRegex2 = /cmsk1979\.com\/v\/.*mid=(\d{5})/
    var collect = deepDecodeURIComponent(url)?.match(urlRegex)
    var collect1 = deepDecodeURIComponent(url)?.match(urlRegex2)
    var tempMallId = undefined
    if (collect && collect.length > 1) {
      tempMallId = parseInt(collect[1])
      getApp().globalData.notSwitchMallByLocation = true
    }
    if (collect1 && collect1.length > 1) {
      tempMallId = parseInt(collect1[1])
      getApp().globalData.notSwitchMallByLocation = true
    }
    // 兼容集团版，添加直接入口更新缓存中的mallid
    return new Promise(resolve => {
      if (tempMallId && +tempMallId != getApp().globalData.mallId) {
        getApp().setMallId(tempMallId)
        common.setCookie('selectMallId', tempMallId)
        return common.switchMall(resolve, url)
      }
      resolve()
    })
  },
  // 切换
  change() {
    let self = this
    common.invokeAPI(
      `${api.ApiRootUrl_LiteApp}User/WxMinLoginOut`,
      { MallID: getApp().globalData.mallId },
      {
        successCallback: function (res) {
          if (res.m == 1) {
            common.removeCookie(siteCommon.Cookie_TokenName)
            common.removeCookie(siteCommon.Cookie_UidName)
            common.removeCookie(siteCommon.Cookie_WxOpenIDName) // 清除所有的wxopenid
            common.removeCookie(siteCommon.Cookie_Mobile)
            common.removeCookie(siteCommon.Cookie_MiniProgramUnionIDName)
            common.setCookie(siteCommon.Cookie_User_Checkin_Group, '0')
            common.goAuthPage(self.data.url, undefined, undefined, 'reLaunch')
          }
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
          common.showToast(res.e)
        },
      }
    )
  },
  nochange() {
    common.goRoutePage(this.data.url, 'redirectTo')
  },
})
