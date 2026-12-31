// views/identity/index/index.js
const api = require("../../utils/config/api.js")
const common = require("../../utils/common.js")
const siteCommon = require("../../utils/config/site.js")
const { init } = require("../../utils/route/route.js")
const wxcard = require("./wxcard")
const getLightUser = require("../../utils/userInfo/lightUser.js")
const basicData = require("../../utils/app/basicData.js")
const statistics = require("../../utils/statistics/statistics.js")

Page({
  /**
   * 页面的初始数据
   */
  data: {
    flow: "classic",
    wxCard: {
      isWxCardOpen: false,
      isWxCardShowAct: false,
      waitTimeLoading: 3,
      mch_id: 0,
    },
    mallCardSetting: {
      HavePassword: false,
      IsThirdCRM: false,
      IsOpenCard: true,
      IsBindCard: false,
      RequiredFieldsList: [],
      BindCardFieldsList: [],
    },
    btnName1: "快捷登录",
    btnName2: "手机号登录",
    wxOpenID: "",
    wxMNPOpenID: "",
    viewHidden: false,
    // 非密码模式
    hidden: true,
    animatezoom: true,
    animateslide: true,
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    mallName: "商场名称",
    mallLogo:
      "https://i1-bms.cmsk1979.com/sp_mall/61g8y53f-5c8e-4eba-9c17-697111d25514.png",
    logodata: {},
    logodata_old: {},
    logodata_new: {},
    isGraphicVcode: false,
    graphicVcodeImg: null,
    graphicVcodeKeyword: null,
    mobile: null,
    graphicVcode: null,
    mobileVcode: null,
    disabledLoginBtn: "disabled",
    code: null,
    disabled: false,
    disabledLogin: false,
    redirectUrl: "",
    isRegisterOpenCard: false, //是否是注册即开卡
    currentID: "37",
    areaCode: [],
    selAreaCode: "86",
    internationalMobile: null,
    btnVcodeText: "获取验证码",
    btnVcodeDisabledCss: "disabled",
    btnVcodeDisabled: false,
    t_countdown: null,
    showadvice: true, //显示广告位
    imgheight: 0,
    openType: "",
    settings: "",
    params: {
      isGoSuccessPage: 1,
      businessSourceID: 0, //业务来源ID
      businessSourceData: null, //业务来源自定义数据
    },
    // 用户协议，手机号授权模式true, 密码|微信会员卡未false
    useUserAuthorize: true,
    agreement: {
      ID: "",
      IsEnable: false,
      TipsCopywritingPrefix: "",
      IsOpenUserAgreement: false,
      IsAgreementContent: false,
      AgreementName: "",
      AgreementShowType: 0,
      AgreementDiyContent: "",
      PrivacyAgreementName: "",
      IsForcedConfirmation: true,
      IsDefultChecked: false,
      Config: {},
      Config1: {},
    },
    isConfirmAgreement: false,
    agreementData: {
      userAgreementList: [],
      isShow: false,
    },
    acceptAgreementData: {},
    // 微信快捷登录开关
    quickLogin: {
      isOpen: true,
      mobileOpen: true,
      wxcardOpen: false,
    },
    countnum: 60,
    wxcardTip: false,
    isAutoChecked: false,
    isHarmony: getApp().globalData.isHarmony || false,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: async function(options) {
    let redirectUrl = options.redirectUrl || getApp().globalData.homePageUrl
    redirectUrl = decodeURIComponent(redirectUrl)
    redirectUrl = this.getCallbackUrl(redirectUrl)
    const mchid = common.getQueryString(redirectUrl, 'mchid')
    const opsdata = common.addParametsForLoginAndOpencard(
      getCurrentPages(),
      redirectUrl,
      options,
    )
    common.setCookie(
      siteCommon.Cookie_User_Login_BackUrl,
      encodeURIComponent(redirectUrl),
    )
    common.removeCookie(siteCommon.Cookie_User_OBC_Settings) // 进到登陆页先移除之前缓存的用户填写的信息
    this.setData({
      redirectUrl: redirectUrl,
      params: {
        businessSourceID: opsdata.ops_id || 0,
        businessSourceData: opsdata.ops_data || "",
        isGoSuccessPage: options.isGoSuccessPage == 0 ? 0 : 1,
      },
    })

    await basicData.getMiniOpenIdSync()
    const wxMNPOpenID = common.getCookie(
      siteCommon.Cookie_MiniProgramOpenIDName,
    )
    this.setData({ wxMNPOpenID })

    // 轻用户ID
    await getLightUser.getLigthUIDSync()

    // 获取微信openid, 1.查用户 2.关联小程序openid
    const mid = getApp().globalData.mallId
    let wxOpenID = common.getWxOpenId(mid) || ""
    if (!wxOpenID) {
      if (options && options._wxOpenIDX) {
        if (options._wxMiniOpenId === wxMNPOpenID) {
          wxOpenID = options._wxOpenID
          common.setWxOpenId(wxOpenID)
        } else {
          common.goRoutePage(this.getOpenUrl(), "redirectTo", true)
          return
        }
      } else {
        // step1 获取小程序openid自动登录，失败->去获取公众号openid
        this.loginForThird()
        return
      }
    }
    this.setData({ wxOpenID })
    this.getMall()

    // 用公众号、手机号查用户,查到就关联
    this.loginForThird({
      wxOpenID,
      mobile: common.getCookie(siteCommon.Cookie_Mobile),
    })
    // 商场配置，是否注册即开卡
    await this.getMallCardSetting()
    // 从 redirectUrl 解析 mchid，若已有则直接进入微信卡流程
    if (mchid && this.data.isRegisterOpenCard) {
      try {
        await requirePlugin.async('businessCirclePlugin')
        this.setData({
          'wxCard.mch_id': mchid,
          flow: 'wxcard',
          btnName1: '快捷注册登录并授权自动积分',
          btnName2: '仅手机验证码登录',
          useUserAuthorize: false,
          'quickLogin.wxcardOpen': true,
        })
      } catch (e) {
        // 插件不可用时保留普通登录流程
      }
    } else {
      // 会员卡配置
      await wxcard.getWxCard(this)
    }
    this.getAgreement()
    this.getMallConfig()
    await this.getPageSource()
    if (!this.data.quickLogin.wxcardOpen && !this.data.quickLogin.mobileOpen) {
      this.setData({ "quickLogin.isOpen": false })
    }
  },
  getCallbackUrl(url) {
    // 空值保护：url 为 undefined/null/非字符串时返回空串，避免抛 TypeError
    if (!url || typeof url !== "string") {
      return ""
    }

    // 1. 判断是否为目标 OAuth 授权链接
    if (url.indexOf("OAuth/LiteAppBaseInfo") === -1) {
      return url
    }

    // 2. 提取 CallbackUrl 参数值
    //    i 标志对参数名大小写不敏感，兼容 CallbackUrl / CallBackUrl 两种写法；
    //    参数值此时是百分号编码的，不含字面量 &，因此匹配到下一个 & 为止是安全的
    var match = url.match(/[?&]CallbackUrl=([^&]*)/i)
    if (!match || !match[1]) {
      return url // 是目标链接但没有 CallbackUrl 参数，原样返回
    }

    // 3. 解码，得到真实回调地址
    try {
      return decodeURIComponent(match[1])
    } catch (err) {
      console.error("CallbackUrl 解码失败:", err)
      return match[1] // 解码失败时返回原始参数值，避免阻塞流程
    }
  },
  // 设置快捷登录类型
  getBtnType() {
    if (this.data.flow === "classic") {
      return "getPhoneNumber"
    } else {
      return "wxcard"
    }
  },
  getOpenUrl() {
    let urlnew = `${getApp().globalData.authPageRoute}?${this._formatParams()}`
    let getOpenIDUrl = `${getApp().globalData.domain}a/passport/${
      getApp().globalData.mallId
    }/MP/AcceptWeiXinOpenID?_wxMiniOpenId=${this.data.wxMNPOpenID}&`
    getOpenIDUrl += `callbackUrl=${encodeURIComponent(urlnew)}`
    getOpenIDUrl += `&mng_homeUrl=${encodeURIComponent(
      getApp().globalData.goRoutePage,
    )}` //"/views/home/index/index"
    return getOpenIDUrl
  },
  getlogoScale(e) {
    let self = this
    let logodata_old = self.data.logodata_old
    const { width, height } = e.detail
    if (width / height > 1) {
      //图片横向，则以高度为168rpx，宽度自适应
      logodata_old.width = 168 * (width / height)
      logodata_old.height = 168
    } else {
      //图片纵向，则以宽度为168rpx，高度自适应
      logodata_old.width = 168
      logodata_old.height = 168 / (width / height)
    }
    self.setData({
      logodata: logodata_old,
    })
  },
  //获取对外接口数据
  getPageSource: function() {
    const appId = getApp().globalData.appId
    var data = {
      MallID: getApp().globalData.mallId,
      Platform: 11,
      pageType: 3,
      AppId: appId,
    }
    var self = this
    return new Promise(async resolve => {
      common.invokeAPI(`${api.ApiRootUrl_LiteApp}lapp/gethomepage`, data, {
        successCallback: function(res) {
          let page = JSON.parse(res.d)
          let blocks = page.ExItemList[0].Blocks[0]
          var imgurl = blocks.Contents[0].photoSrc
          const AppletLoginConfigs = page.Page?.AppletLoginConfigs || []
          const itemConfig = AppletLoginConfigs.find(item => {
            return item.AppletAppId === appId
          })
          if (itemConfig?.IsOpenQuickLogin === false) {
            self.data.quickLogin.mobileOpen = false
          }
          self.setData({
            imgUrl: imgurl,
          })
          resolve()
        },
        errorCallback: function() {
          resolve()
        },
      })
    })
  },

  //获取广告位图片高度
  imageLoad: function(e) {
    var $height = e.detail.height //获取图片真实高度
    this.setData({
      imgheight: $height,
    })
  },

  async wxLoginTap() {
    const self = this
    if (!this.checkIsConfirmAgreement()) {
      this.setData({
        disabled: false,
      })
    } else if (this.data.flow === "wxcard") {
      try {
        const myPluginInterface = await requirePlugin.async(
          "businessCirclePlugin",
        )
        Promise.resolve(myPluginInterface.getLocation(this.data.wxMNPOpenID)).catch(e => {
          console.error('微信商圈定位失败', e)
        })
        wxcard.open(self)
        this.setData({ viewHidden: false })
      } catch (e) {
        // 插件初始化失败：恢复主登录区，让用户能改用手机号登录
        common.showToast("授权初始化失败，请改用手机号登录")
        this.setData({ viewHidden: true })
      }
    }
  },

  getPhoneNumber: function(e) {
    var that = this
    that.setData({
      disabled: "disabled",
    })
    var pnEvent = e.detail
    if (pnEvent.errMsg.indexOf("ok") > 0) {
      var paramD = {
        Code: that.data.code,
        AppID: getApp().globalData.appId,
        EncryptedData: pnEvent.encryptedData,
        Iv: pnEvent.iv,
      }
      that.login(paramD)
    } else {
      that.setData({
        disabled: false,
        isConfirmAgreement: false,
      })
    }
  },

  loginForThird: function(param = {}) {
    var self = this
    common.getcode(function(code) {
      var paramD = {
        MallID: getApp().globalData.mallId,
        AppID: getApp().globalData.appId,
        Code: code,
        OpenID: "",
        WxOpenID: param.wxOpenID || "",
        NotVCodeAndGraphicVCode: true,
        SNSType: 8, //对于service，这个参数无用
        Mobile: param.mobile || "",
        LightUID: common.getCookie("_light_uid"),
      }
      common.invokeAPI(api.LiteAPPLoginForThird, paramD, {
        successCallback: function(res) {
          var uid = res.d.UID
          var redirectUrl = self.data.redirectUrl
          common.setCookie(
            siteCommon.Cookie_TokenName,
            `${res.d.Token},${res.d.ProjectType}`,
          )
          common.setCookie(siteCommon.Cookie_UidName, uid)
          common.setCookie(
            siteCommon.Cookie_MiniProgramUnionIDName,
            res.d.WeChatMiniProgramUnionID,
          )
          common.setCookie(siteCommon.Cookie_Mobile, res.d.Mobile || "")
          if (!res.d.Mobile) {
            wx.redirectTo({
              url: `/views/user/user/bindmobile/bindmobile?_type=identity?redirectUrl=${encodeURIComponent(
                redirectUrl,
              )}`,
            })
            return
          }
          self.getMallCardForMember(uid, redirectUrl)
        },
        errorCallback: function(res) {
          if (res?.d?.WeChatMiniProgramUnionID) {
            common.setCookie(
              siteCommon.Cookie_MiniProgramUnionIDName,
              res.d.WeChatMiniProgramUnionID,
            )
          }
          if (res.m == 330) {
            common.showToast(res.e)
            setTimeout(function() {
              common.goHomePage("reLaunch")
            }, 2000)
          } else if (res.m == 334) {
            self.setData({
              viewHidden: true,
            })
          } else {
            // 小程序openid自动登录，失败->去获取公众号openid
            if (!param.wxOpenID) {
              common.goRoutePage(self.getOpenUrl(), "redirectTo", true)
            } else {
              self.setData({
                viewHidden: true,
              })
            }
          }
        },
      })
    })
  },

  login: function(param = {}) {
    var self = this
    var wx_openid = common.getWxOpenId()
    var wx_mnp_openid = common.getCookie(
      siteCommon.Cookie_MiniProgramOpenIDName,
    )
    let wx_mnp_unionid = common.getCookie(
      siteCommon.Cookie_MiniProgramUnionIDName,
    )
    if (!(wx_openid && wx_openid != "null")) {
      common.goRoutePage(self.getOpenUrl(), "redirectTo", true)
      return
    }
    var _option = {
      MallID: getApp().globalData.mallId,
      InternationalMobileCode: self.data.selAreaCode,
      Mobile: self.data.internationalMobile,
      WeChatOpenID: wx_openid,
      WeChatMiniProgramOpenID: wx_mnp_openid,
      WeChatMiniProgramUnionID: wx_mnp_unionid,
      AppID: param.AppID || "",
      Code: param.Code || "",
      EncryptedData: param.EncryptedData || "",
      Iv: param.Iv || "",
      VCode: self.data.mobileVcode,
      SMSType: 1, //短信验证码类型
      Keyword: self.data.graphicVcodeKeyword,
      Scene: 1,
      GraphicType: 2,
      GraphicVCode: self.data.graphicVcode,
      BusinessSourceID: self.data.params.businessSourceID,
      BusinessSourceData: self.data.params.businessSourceData,
      LightUID: common.getCookie("_light_uid"),
    }
    common.invokeAPI(api.LiteAppLogin, _option, {
      successCallback: async function(res) {
        if (res.m == 311) {
          common.showToast(res.e)
          return false
        }
        var uid = res.d.UID
        common.setCookie(
          siteCommon.Cookie_TokenName,
          `${res.d.Token},${res.d.ProjectType}`,
        )
        common.setCookie(siteCommon.Cookie_UidName, uid)
        common.setCookie(siteCommon.Cookie_Mobile, res.d.Mobile || "")
        await self.acceptCurrentAgreement({
          detail: self.data.acceptAgreementData,
        })
        self.setData({
          disabled: false,
          disabledLogin: false,
        })
        var redirectUrl = self.data.redirectUrl
        // 同步邀请注册上报（await 确保跳转前完成，避免 reLaunch 中断请求）
        // 仅当 redirectUrl 中携带 h5redirect 路径时才上报，将完整 redirectUrl 作为 callbackUrl
        try {
          if (redirectUrl && redirectUrl.indexOf('h5redirect') > -1) {
            await common.invokeAPI(
              getApp().globalData.domain + "api/paas-custom/ZhaoShang/InviteRegisterReport",
              {
                MallID: getApp().globalData.mallId,
                callbackUrl: redirectUrl,
              },
              {},
            )
          }
        } catch (e) {}
        self.getMallCardForMember(uid, redirectUrl)
      },
      errorCallback: function(res) {
        self.setData({
          disabled: false,
          disabledLogin: false,
        })
        self.getPhoneCode()
        if (res.m == 330) {
          common.showToast("您的账号已冻结")
          return false
        }
        //334 这两个用户是 同一个用户
        if (res.m == 334) {
          self.setData({
            disabled: true,
            disabledLogin: true,
          })
          return false
        }
        // 2->公众号openid无效 328->用户不存在
        if (res.m == 328 || res.m == 2) {
          common.goRoutePage(self.getOpenUrl(), "redirectTo", true)
          return false
        }
        common.showToast(res.e)
      },
    })
  },

  back: function() {
    let logodata_old = this.data.logodata_old
    let useUserAuthorize = false
    if (this.data.flow === "classic") {
      useUserAuthorize = true
    }

    this.setData({
      hidden: true,
      animatezoom: true,
      animateslide: true,
      graphicVcodeKeyword: "",
      graphicVcode: "",
      mobileVcode: "",
      useUserAuthorize,
      logodata: logodata_old,
    })
  },

  showloginpg: function(e) {
    this.setData({
      viewHidden: true,
      hidden: false,
      animatezoom: false,
      animateslide: false,
      disabledLoginBtn: "disabled",
      useUserAuthorize: false,
    })
    let logodata_old = this.data.logodata_old
    let logodata_new = this.data.logodata_new
    //重新处理logo图片宽高
    if (logodata_old.width / logodata_old.height > 1) {
      //图片横向
      logodata_new.width = 150
      logodata_new.height = 150 / (logodata_old.width / logodata_old.height)
    } else {
      //图片纵向
      logodata_new.width = 150 * (logodata_old.width / logodata_old.height)
      logodata_new.height = 150
    }
    this.setData({
      logodata: logodata_new,
    })

    if (!!this.data.isGraphicVcode) {
      this.getGraphicVcode()
    }
  },

  //获取填写的手机号码
  getMobile: function(e) {
    this.setData({
      mobile: e.detail.value,
    })
    this.disabledLogin()
  },

  //获取填写的图形验证码
  getGraphicVCode: function(e) {
    this.setData({
      graphicVcode: e.detail.value,
    })
    this.disabledLogin()
  },

  //获取填写的手机短信验证码
  getMobileVCode: function(e) {
    this.setData({
      mobileVcode: e.detail.value,
    })
    this.disabledLogin()
  },

  disabledLogin: function() {
    var disabledLoginBtn = "disabled"
    if (!!this.data.mobile && !!this.data.mobileVcode) {
      if (this.data.isGraphicVcode && !!this.data.graphicVcode) {
        disabledLoginBtn = ""
      } else if (!this.data.isGraphicVcode && !this.data.graphicVcode) {
        disabledLoginBtn = ""
      }
    }
    this.setData({
      disabledLoginBtn: disabledLoginBtn,
    })
  },

  //获取图形验证码
  getGraphicVcode: function() {
    var self = this
    var paramD = {
      MallID: getApp().globalData.mallId,
      Scene: 1,
      Type: 2,
      Width: 60,
      Height: 30,
    }
    common.invokeAPI(api.UserGetGraphicVcode, paramD, {
      successCallback: function(res) {
        if (self.data.isGraphicVcode) {
          self.setData({
            graphicVcodeImg: res.d.Image || "",
            graphicVcodeKeyword: res.d.Keyword,
          })
        }
      },
    })
  },

  //发送（获取）短信验证码
  getVcode: function() {
    var self = this
    var int_mobile = common.getInternationalMobile(
      self.data.selAreaCode,
      self.data.mobile,
    )
    if (self.data.btnVcodeDisabled === "disabled") {
      return
    }
    self.setData({
      btnVcodeDisabled: "disabled",
    })
    if (!int_mobile || !common.isMobile(int_mobile)) {
      common.showToast("请输入正确的手机号")
      self.setData({
        btnVcodeDisabled: false,
      })
      return false
    }
    self.setData({
      internationalMobile: int_mobile,
    })
    if (self.data.isGraphicVcode && !self.data.graphicVcode) {
      common.showToast("请输入正确的图形验证码")
      self.setData({
        btnVcodeDisabled: false,
      })
      return false
    }
    var paramD = {
      MallID: getApp().globalData.mallId,
      Mobile: self.data.internationalMobile,
      SMSType: 1,
      Scene: 1,
      GraphicType: 2,
      Keyword: self.data.graphicVcodeKeyword,
      GraphicVCode: self.data.graphicVcode,
    }
    common.invokeAPI(api.UserGetCode, paramD, {
      successCallback: function(res) {
        self.countdown()
        common.showToast("验证码发送成功")
      },
      errorCallback: function(res) {
        self.setData({
          btnVcodeDisabled: false,
        })
        common.showToast(res.e)
      },
    })
  },

  countdown: function() {
    var self = this

    var n = this.data.countnum
    //开始倒计时时记录当前时间和倒计时结束时间
    const currentTime = Date.now()
    const targetTime = n * 1000 + currentTime
    wx.setStorageSync("currentTime", currentTime)
    wx.setStorageSync("targetTime", targetTime)

    self.data.t_countdown = setInterval(function() {
      if (n == 0) {
        clearInterval(self.data.t_countdown)
        n = self.data.countnum
        self.setData({
          btnVcodeText: "获取验证码",
          btnVcodeDisabled: false,
          countnum: 60,
        })
        return false
      }
      self.setData({
        btnVcodeText: `${n--}秒后重试`,
      })
    }, 1000)
  },

  checkForm: function() {
    var self = this
    if (self.data.disabledLoginBtn) {
      return false
    }
    self.setData({
      disabledLogin: "disabled",
    })
    var mobile = common.getInternationalMobile(
      self.data.selAreaCode,
      self.data.mobile,
    )
    if (!mobile || !common.isMobile(mobile)) {
      self.setData({
        disabledLogin: false,
      })
      common.showToast("请输入正确的手机号")
      return false
    }
    self.setData({
      internationalMobile: mobile,
    })
    var graphicVcode = self.data.graphicVcode
    if (self.data.isGraphicVcode) {
      if (!graphicVcode) {
        self.setData({
          disabledLogin: false,
        })
        common.showToast("请输入正确的图形验证码")
        return false
      }
    }
    var mobileCode = self.data.mobileVcode
    if (!mobileCode) {
      self.setData({
        disabledLogin: false,
      })
      common.showToast("请输入正确的短信验证码")
      return false
    }
    if (!this.checkIsConfirmAgreement()) {
      this.setData({
        disabledLogin: false,
      })
      return false
    }
    self.login()
  },

  /**
   * 获取商场信息（商场名称、Logo等）
   */
  getMall: function() {
    var that = this
    const mid = getApp().globalData.mallId
    common.invokeAPI(
      api.LiteAppGetMall,
      {
        ID: mid,
      },
      {
        successCallback: function(res) {
          that.setData({
            mallName: !common.isNullOrEmpty(res.d.Name)
              ? res.d.Name
              : that.data.mallName,
            mallLogo: !common.isNullOrEmpty(res.d.Logo)
              ? common.formatImgUrl(res.d.Logo)
              : that.data.mallLogo,
          })
        },
        errorCallback: function() {
          const url = `${getApp().globalData.domain}v/view/offline?mid=${mid}`
          wx.reLaunch({
            url: `/pages/index/index?url=${encodeURIComponent(
              url,
            )}&__direct=true`,
          })
        },
      },
    )
  },

  /**
   * 获取商场配置
   */
  getMallCardSetting: function() {
    var self = this
    return new Promise(function(resolve) {
      common.invokeAPI(
        api.UserGetMallCardSetting,
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function(res) {
            const isRegisterOpenCard = res.d.IsRegisterOpenCard
            const isGraphicVcode = res.d.IsRegVerifiCode
            self.setData({
              isRegisterOpenCard,
              isGraphicVcode,
              "mallCardSetting.HavePassword": res.d.HaveAppPassword,
              "mallCardSetting.IsThirdCRM": res.d.IsThirdCRM,
              "mallCardSetting.IsOpenCard": res.d.IsThirdCRM
                ? res.d.IsOpenCard
                : true,
              "mallCardSetting.IsBindCard": res.d.IsBindCard,
              "mallCardSetting.RequiredFieldsList": res.d.RequiredFieldsList,
              "mallCardSetting.BindCardFieldsList": res.d.BindCardFieldsList,
            })
            resolve()
          },
          errorCallback: function() {
            resolve()
          },
        },
      )
    })
  },

  /**
   * 国际手机号区号 触发按钮
   */
  showPicker: function() {
    if (this.data.areaCode.length == 0) return
    this.selectComponent("#areaCodeComponent").showAreaCodePop()
  },

  /**
   * 国际手机号区号 选中
   */
  confirmCodePicker: function(e) {
    this.setData({
      currentID: e.detail.codeData.ID,
      Code: e.detail.codeData.Code,
      selAreaCode: e.detail.codeData.Code,
    })
  },

  /**
   * 国际手机号区号
   */
  getMallConfig: function() {
    var self = this
    common.invokeAPI(
      api.HomeGetMallConfig,
      {
        MallID: getApp().globalData.mallId,
      },
      {
        successCallback: function(res) {
          if (!!res.d.IsInternationalMobileNumber) {
            self.setData({
              areaCode: res.d.InternationalMobileCodeList,
            })
          }
        },
      },
    )
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {},

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: async function() {
    this.getPhoneCode()
    // 监听从开卡页过来
    if (this.data.wxCard.isWxCardOpen) {
      this.setData({ viewHidden: false, "wxCard.isWxCardOpen": false })
      wx.showLoading({
        title: "正在处理中...",
        mask: true,
      })
      let time = 3
      const T = setInterval(() => {
        if (time < 1) {
          return clearInterval(T)
        }
        this.setData({ "wxCard.waitTimeLoading": --time })
      }, 1000)
      // 标记 wxcard.login 是否已正常返回；仅未返回时才需要兜底
      let done = false
      // 兜底：超时未完成则强制关 loading 并恢复主登录区，避免卡在“正在处理中…”
      const guard = setTimeout(() => {
        if (done) return
        wx.hideLoading()
        this.setData({ viewHidden: true, "wxCard.isWxCardOpen": false })
        common.showToast("登录处理超时，请重试")
      }, 8000)
      try {
        await wxcard.login(this)
        done = true
      } catch (e) {
        done = true
        wx.hideLoading()
        this.setData({ viewHidden: true, "wxCard.isWxCardOpen": false })
      } finally {
        clearTimeout(guard)
      }
    }
    //处理倒计时进入后台时仍继续倒计时
    this.showCountdown()
  },

  // 显示倒计时
  showCountdown() {
    const storedCurrentTime = wx.getStorageSync("currentTime")
    const storedTargetTime = wx.getStorageSync("targetTime")
    //用倒计时结束时间减去当前时间
    if (storedCurrentTime && storedTargetTime) {
      const remainingTime = storedTargetTime - Date.now()
      if (remainingTime > 0) {
        // 更新倒计时显示
        let countdownNum = Math.floor(remainingTime / 1000)
        this.setData({
          countnum: countdownNum,
          btnVcodeDisabled: "disabled",
        })
        this.countdown()
      } else {
        // 倒计时结束
        this.setData({
          btnVcodeText: "获取验证码",
          btnVcodeDisabled: false,
          countnum: 60,
        })
        clearInterval(this.data.t_countdown)
      }
    }
  },

  /**
   * 根据UID获取会员信息
   * 如果是注册即开卡，且没有开卡字段的时候，无需跳转至开卡页面，直接调开卡接口
   * 如果是注册即开卡，但是有开卡字段，跳开卡页面
   * @param {long} uid
   * @returns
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
        successCallback: async function(res) {
          if (
            self.data.isRegisterOpenCard &&
            (res.d.SyncState == 0 || res.d.SyncState == 3)
          ) {
            const setting = self.data.mallCardSetting
            // 开卡流程，开卡字段为空，走下一步
            if (!setting.IsThirdCRM) {
              fn()
            } else {
              // 未开启绑卡按钮
              if (!setting.IsBindCard) {
                return fn()
              }
              common.goRoutePage(
                `${getApp().globalData.domain}a/user/${
                  getApp().globalData.mallId
                }/obc?${self._formatParams()}`,
                "redirectTo",
              )
            }

            function fn() {
              if (!setting.IsOpenCard) {
                common.showToast("开卡按钮未开启")
                return
              }
              if (setting.RequiredFieldsList.length === 0) {
                if (setting.HavePassword) {
                  wx.redirectTo({
                    url: `/views/user/obc/password/password?${self._formatParams()}`,
                  })
                } else {
                  self.openOrBindCard()
                }
              } else {
                common.goRoutePage(
                  `${getApp().globalData.domain}a/user/${
                    getApp().globalData.mallId
                  }/obc?${self._formatParams()}`,
                  "redirectTo",
                )
              }
            }
          } else {
            common.goRoutePage(redirectUrl, "reLaunch")
          }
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
  //开卡 绑卡
  openOrBindCard: function() {
    var self = this
    var url = api.UserOpenOrBindCard
    var postData = {
      MallID: getApp().globalData.mallId,
      Mobile: common.getCookie(siteCommon.Cookie_Mobile),
      mcSetting: "{}",
      SNSType: 3,
      DataSource: 11,
      InvitedUID: common.getCookie(siteCommon.Cookie_InviterID),
      UnionID: common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName),
      BusinessSourceID: self.data.params.businessSourceID,
      BusinessSourceData: self.data.params.businessSourceData,
      OauthID: common.getWxOpenId(),
      MiniOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
    }

    common.invokeAPI(url, postData, {
      successCallback: function(res) {
        common.setCookie(
          siteCommon.Cookie_TokenName,
          `${res.d.Token},${res.d.ProjectType}`,
        )
        common.setCookie(siteCommon.Cookie_UidName, res.d.UID)
        // 动作埋点-开卡成功-携带外部渠道
        const ss = wx.getLaunchOptionsSync().query?.ss
        if (ss) {
          statistics.trackOpts.utm.sceneSource = ss
          statistics.trackOpts.user.uid = common.getUid()
          common.saAddEventArg({
            eventarg: "49de4b",
          })
        }
        self.setData({
          disabled: false,
        })
        // 跳过成功页，直接返回
        if (self.data.params.isGoSuccessPage == 0) {
          common.goRoutePage(self.data.redirectUrl, "reLaunch")
          return
        }
        let gotoUrl = `${getApp().globalData.domain}a/user/${
          getApp().globalData.mallId
        }/success`
        common.goRoutePage(gotoUrl, "reLaunch")
      },
      errorCallback: function(res) {
        self.setData({
          disabled: false,
        })
        if (res.m == 307) {
          common.showToast("已是本商场会员")
          common.goRoutePage(self.data.redirectUrl, "reLaunch")
        } else {
          common.showToast(res.e)
        }
      },
    })
  },

  _formatParams() {
    const {
      businessSourceID,
      businessSourceData,
      isGoSuccessPage,
    } = this.data.params
    let params = {
      redirectUrl: this.data.redirectUrl,
      isGoSuccessPage,
    }
    if (businessSourceID != 0) {
      params._ops_id = businessSourceID
    }
    if (!common.isNullOrEmpty(businessSourceData)) {
      params._ops_data = decodeURIComponent(businessSourceData)
    }
    return common.objToQueryString(params)
  },

  getPhoneCode: function() {
    var self = this
    common.getcode(function(code) {
      self.setData({
        code: code,
      })
    })
  },
  // 获取用户注册协议
  getAgreement() {
    common.invokeAPI(
      `${api.ApiRootUrl_User}Agreement/GetNewUserAgreementConfig`,
      {
        MallID: getApp().globalData.mallId,
      },
      {
        successCallback: res => {
          if (res.m === 1) {
            // 未开启协议
            if (common.isNullOrEmpty(res.d) || !res.d?.IsOpenUserAgreement) {
              this.setData({
                openType: this.getBtnType(),
              })
              return
            }
            let agreement = {}
            if (res.d.UserAgreement) {
              const { AgreementShowType } = res.d.UserAgreement
              const Type = res.d.Type
              if (AgreementShowType === 0 || AgreementShowType === 1) {
                const {
                  ID,
                  AgreementName,
                  AgreementDiyContent,
                  PrivacyAgreementName,
                  IsForcedConfirmation,
                  IsDefultChecked,
                } = res.d.UserAgreement
                agreement = {
                  ID,
                  IsEnable: true,
                  TipsCopywritingPrefix:
                    AgreementShowType === 0 ? "我已阅读并同意" : "",
                  IsOpenUserAgreement: true,
                  IsAgreementContent: true,
                  AgreementShowType,
                  AgreementDiyContent,
                  AgreementName,
                  PrivacyAgreementName,
                  IsForcedConfirmation,
                  IsDefultChecked,
                  Type,
                  UserAgreementID: ID,
                  Config: {
                    Title: AgreementName,
                    ID,
                    Type,
                    AgreementShowType,
                  },
                  Config1: {
                    Title: PrivacyAgreementName,
                    ID,
                    Type,
                    AgreementShowType,
                  },
                }
              } else if (AgreementShowType === 2) {
                if (res.d.CustomUserAgreementList?.length) {
                  if (res.d.CustomUserAgreementList.length === 1) {
                    const {
                      ID,
                      TipsCopywritingPrefix,
                      IsAgreementContent,
                      AgreementName,
                      IsForcedConfirmation,
                      IsDefultChecked,
                    } = res.d.CustomUserAgreementList[0]
                    agreement = {
                      ID,
                      IsEnable: true,
                      TipsCopywritingPrefix:
                        TipsCopywritingPrefix || "我已阅读并同意",
                      IsOpenUserAgreement: true,
                      IsAgreementContent,
                      AgreementShowType,
                      AgreementDiyContent: "",
                      AgreementName,
                      PrivacyAgreementName: "",
                      IsForcedConfirmation,
                      IsDefultChecked,
                      Type,
                      UserAgreementID: res.d.UserAgreement.ID,
                      Config: {
                        Title: AgreementName,
                        ID,
                        Type,
                        AgreementShowType,
                      },
                    }
                  } else {
                    res.d.CustomUserAgreementList.forEach(function(item) {
                      item.AgreementShowType = AgreementShowType
                      item.Type = Type
                      item.UserAgreementID = res.d.UserAgreement.ID
                      item.Config = {
                        Title: item.AgreementName,
                        ID: item.ID,
                        Type,
                        AgreementShowType,
                      }
                    })
                    this.setData({
                      "agreementData.userAgreementList":
                        res.d.CustomUserAgreementList,
                      openType: "",
                    })
                  }
                }
              }
              if (Object.keys(agreement).length) {
                this.setData(
                  {
                    agreement,
                    openType:
                      agreement.IsOpenUserAgreement &&
                      !agreement.IsDefultChecked
                        ? ""
                        : this.getBtnType(),
                  },
                  () => {
                    this.setSingleAgreementData()
                  },
                )
                return
              }
            }
          }
        },
      },
    )
  },
  // 检测协议是否勾选
  checkIsConfirmAgreement() {
    if (
      this.data.agreement.IsOpenUserAgreement &&
      !this.data.agreement.IsDefultChecked
    ) {
      this.showPopprotocol()
      return false
    }
    if (
      this.data.agreementData.userAgreementList.length &&
      !this.data.isConfirmAgreement
    ) {
      this.setData({
        "agreementData.isShow": true,
      })
      return false
    }
    return true
  },
  // 跳转至协议页
  showAgreement(e) {
    const { type, config } = e.currentTarget.dataset
    wx.navigateTo({
      url: `/views/identity/agreement/agreement?type=${type}&config=${encodeURIComponent(
        JSON.stringify(config),
      )}`,
    })
  },
  // 接收协议
  acceptLoginCallBack(e) {
    const proceedLogin = () => {
      // open-type=getPhoneNumber 直接拉起授权，无需定义事件
      if (!this.data.useUserAuthorize) {
        // 微信会员卡模式
        if (this.data.hidden !== false) {
          this.wxLoginTap()
        } else {
          this.login()
        }
      }
    }
    if (this.data.isAutoChecked) {
      // 自动勾选弹框：先确保 IsDefultChecked 已更新，再触发登录，避免读到旧值导致流程中断
      this.setData(
        {
          agreementData: {
            isShow: false,
            userAgreementList: [],
          },
          isAutoChecked: false,
        },
        () => {
          this.agreementClick(proceedLogin)
        },
      )
    } else {
      this.data.acceptAgreementData = e.detail
      this.setData(
        {
          isConfirmAgreement: true,
          "agreementData.isShow": false,
        },
        () => {
          proceedLogin()
        },
      )
    }
  },
  // 拒绝协议
  notAcceptLoginCallBack() {
    if (this.data.isAutoChecked) {
      this.setData(
        {
          agreementData: {
            isShow: false,
            userAgreementList: [],
          },
        },
        () => {
          this.setData({
            isAutoChecked: false,
          })
        },
      )
    } else {
      this.setData({
        "agreementData.isShow": false,
        isConfirmAgreement: false,
      })
    }
  },
  // 获取用户手机号
  getAcceptPhoneNumber(e) {
    this.getPhoneNumber(e.detail)
  },
  // 手动调用一次确认协议接口
  acceptCurrentAgreement(e) {
    return new Promise(resolve => {
      const {
        type,
        userAgreementID,
        agreementShowType,
        agreementIDList,
      } = e.detail
      let queryData = {}
      if (agreementShowType === 2) {
        // 自定义2.0
        queryData = {
          CustomAgreementIDList: agreementIDList,
          IsConfirmationCustomAgreement: true,
        }
      }
      const postData = {
        MallID: getApp().globalData.mallId,
        UserID: common.getUid(),
        Type: type,
        UserAgreementID: userAgreementID,
        ...queryData,
      }
      common.invokeAPI(
        `${api.ApiRootUrl_User}Agreement/NewUserAgreementConfirm`,
        postData,
        {
          successCallback: function(res) {
            resolve()
          },
          errorCallback: function(res) {
            resolve()
          },
        },
      )
    })
  },
  // 自定义2.0单选赋值
  setSingleAgreementData() {
    if (this.data.agreement.AgreementShowType === 2) {
      if (this.data.agreement.IsDefultChecked) {
        this.data.acceptAgreementData = {
          type: this.data.agreement.Type,
          userAgreementID: this.data.agreement.UserAgreementID,
          agreementShowType: this.data.agreement.AgreementShowType,
          agreementIDList: [this.data.agreement.ID],
        }
      } else {
        this.data.acceptAgreementData = {}
      }
    } else {
      if (this.data.agreement.IsDefultChecked) {
        this.data.acceptAgreementData = {
          type: this.data.agreement.Type,
          userAgreementID: this.data.agreement.UserAgreementID,
          agreementShowType: this.data.agreement.AgreementShowType,
        }
      } else {
        this.data.acceptAgreementData = {}
      }
    }
  },
  // 勾选协议
  agreementClick(cb) {
    this.setData(
      {
        "agreement.IsDefultChecked": !this.data.agreement.IsDefultChecked,
      },
      () => {
        this.setSingleAgreementData()
        this.setData({
          openType: this.data.agreement.IsDefultChecked ? this.getBtnType() : "",
        })
        cb && cb()
      },
    )
  },
  // 展示自动勾选协议弹框
  showPopprotocol() {
    const {
      ID,
      AgreementShowType,
      TipsCopywritingPrefix,
      IsAgreementContent,
      Type,
      UserAgreementID,
      AgreementName,
      PrivacyAgreementName,
      AgreementDiyContent,
    } = this.data.agreement
    this.setData({
      agreementData: {
        userAgreementList: [
          {
            TipsCopywritingPrefix,
            AgreementShowType,
            Type,
            AgreementName,
            PrivacyAgreementName,
            UserAgreementID,
            Config: {
              Title: AgreementName,
              ID,
              Type,
              AgreementShowType,
            },
            Config1: {
              Title: PrivacyAgreementName,
              ID,
              Type,
              AgreementShowType,
            },
            IsAgreementContent,
            AgreementDiyContent,
            IsDefultChecked: true,
          },
        ],
        isShow: true,
      },
      isAutoChecked: true,
    })
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function() {
    clearInterval(this.data.t_countdown)
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function() {
    clearInterval(this.data.t_countdown)
    wx.removeStorageSync("currentTime")
    wx.removeStorageSync("targetTime")
  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function() {},

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function() {},
  // 微信会员卡提示内容
  wxCardTipClick() {
    this.setData({
      wxcardTip: true,
    })
  },
  wxCardTipCancel() {
    this.setData({
      wxcardTip: false,
    })
  },
})
