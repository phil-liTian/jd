/**
 * Ticket 登录空白页
 * 第三方小程序跳转过来，携带 ticket 参数
 * 流程：获取 authCode + miniOpenId + lightUid → 组装调用 ticket 登录接口
 */
const api = require("../../utils/config/api.js")
const common = require("../../utils/common.js")
const siteCommon = require("../../utils/config/site.js")
const { getMiniOpenIdSync } = require("../../utils/app/basicData.js")

Page({
  data: {
    ticket: "",
    redirectUrl: "",
    wxOpenCode: "",
    errorMsg: "",
    isRegisterOpenCard: false,
    mallCardSetting: {
      HavePassword: false,
      IsThirdCRM: false,
      IsOpenCard: true,
      IsBindCard: false,
      RequiredFieldsList: [],
      BindCardFieldsList: [],
    },
    params: {
      isGoSuccessPage: 1,
      businessSourceID: 0,
      businessSourceData: null,
    },
  },

  onLoad: async function(options) {
    common.logInfo(`ticketAuth-options:${JSON.stringify(options)}`, 1)

    let redirectUrl = options.redirectUrl || getApp().globalData.homePageUrl
    redirectUrl = decodeURIComponent(redirectUrl)

    this.setData({ redirectUrl })

    const ticket = options.ticket
    // 容错：没有 ticket 直接跳 redirectUrl 或首页
    if (!ticket) {
      this.goRedirectOrHome()
      return
    }

    // 容错：已登录直接跳 redirectUrl 或首页
    if (common.getCookie(siteCommon.Cookie_TokenName)) {
      this.goRedirectOrHome()
      return
    }

    this.setData({
      ticket,
      params: {
        businessSourceID: options.businessSourceID || 0,
        businessSourceData: options.businessSourceData || "",
        isGoSuccessPage: options.isGoSuccessPage == 0 ? 0 : 1,
      },
    })

    // 判断是否已携带 authcode（从 H5 中间页回调）
    const wxOpenCode = options.authcode
    if (wxOpenCode) {
      this.setData({ wxOpenCode })
      this.startTicketLogin()
    } else {
      // 先尝试静默登录获取 authCode，失败则跳 H5 中间页
      this.tryAutoOrRedirect()
    }
  },

  /**
   * 尝试先走自动静默登录，如果失败则跳转 H5 中间页获取 authCode
   */
  tryAutoOrRedirect: function() {
    const self = this
    common.getcode(function(code) {
      common.invokeAPI(
        `${getApp().globalData.domain}api/passport/wx/mp/login`,
        {
          mallId: getApp().globalData.mallId,
          mpAppId: getApp().globalData.appId,
          mpAuthCode: code,
        },
        {
          successCallback: function(res) {
            // 静默登录成功，直接跳转目标页
            common.setUserCookie(res)
            self.getMallCardForMember(res.d.userId, self.data.redirectUrl)
          },
          errorCallback: function(res) {
            common.setUserCookie(res)
            // 静默登录失败，跳转 H5 中间页获取公众号 authCode
            common.goRoutePage(self.getOpenUrl(), "redirectTo", true)
          },
        },
      )
    })
  },

  /**
   * 构造 H5 中间页地址（获取公众号 authCode）
   * 回调地址指向本页面，携带 ticket 参数
   */
  getOpenUrl: function() {
    const params = `ticket=${this.data.ticket}&redirectUrl=${encodeURIComponent(
      this.data.redirectUrl,
    )}`
    const callbackUrl = `/pages/identity/ticketAuth?${params}`
    let getOpenIDUrl = `${getApp().globalData.domain}v/view/getopenid?mid=${
      getApp().globalData.mallId
    }&`
    getOpenIDUrl += `callbackUrl=${encodeURIComponent(callbackUrl)}`
    getOpenIDUrl += `&mng_homeUrl=${encodeURIComponent(
      getApp().globalData.goRoutePage,
    )}`
    return getOpenIDUrl
  },

  /**
   * 开始 Ticket 登录流程
   * 1. 获取 miniOpenId
   * 2. 获取 lightUid
   * 3. 获取 wx.login code
   * 4. 调用 ticket 登录接口
   */
  startTicketLogin: async function() {
    const self = this
    try {
      // 获取 miniOpenId
      await getMiniOpenIdSync()
    } catch (e) {
      console.log("getMiniOpenIdSync error", e)
      this.goRedirectOrHome()
      return
    }

    const miniOpenId =
      common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || ""
    const lightUid = common.getCookie(siteCommon.Cookie_LightUID) || ""

    common.getcode(function(code) {
      // TODO: 接口地址待替换为实际地址
      common.invokeAPI(
        `${getApp().globalData.domain}api/user/MallCard/GetUserByTicket`,
        {
          Ticket: self.data.ticket,
          AuthCode: self.data.wxOpenCode,
          MallID: getApp().globalData.mallId,
          MiniAppID: getApp().globalData.appId,
          mpAuthCode: code,
          MiniOpenID: miniOpenId,
          LightUID: lightUid,
        },
        {
          successCallback: function(res) {
            console.log(res, ">>>>>>>登录接口返回")
            common.setUserCookie(res)
            self.getMallCardForMember(res.d.userId, self.data.redirectUrl)
          },
          errorCallback: function(res) {
            self.setData({ errorMsg: res.e || "登录失败，请稍后重试" })
            setTimeout(function() {
              self.goRedirectOrHome()
            }, 2000)
          },
        },
      )
    })
  },

  /**
   * 跳转 redirectUrl，如果没有则跳首页
   */
  goRedirectOrHome: function() {
    var redirectUrl = this.data.redirectUrl
    if (redirectUrl) {
      common.goRoutePage(redirectUrl, "reLaunch")
    } else {
      common.goHomePage("reLaunch")
    }
  },

  /**
   * 登录成功后：获取会员信息，判断是否注册即开卡
   * 逻辑完全参考 identity.js 中的 getMallCardForMember
   */
  getMallCardForMember: function(uid, redirectUrl) {
    var self = this
    if (!common.getCookie(siteCommon.Cookie_TokenName)) {
      return false
    }
    common.invokeAPI(
      api.UserGetMallCardForMember,
      {
        MallID: getApp().globalData.mallId,
        UserID: uid,
      },
      {
        successCallback: function(res) {
          // 不涉及注册即开卡，直接跳转
          common.goRoutePage(redirectUrl, "reLaunch")
        },
        errorCallback: function(res) {
          if (res.m === 416) {
            common.showToast(res.e)
            setTimeout(() => {
              common.goRoutePage(redirectUrl, "reLaunch")
            }, 2000)
          }
        },
      },
    )
  },
})
