// views/identity/index/index.js
const api = require('../../utils/config/api.js')
const common = require('../../utils/common.js')
const siteCommon = require('../../utils/config/site.js')
// const { init } = require('../../utils/route/route.js')
const wxcard = require('./wxcard')
const getLightUser = require('../../utils/userInfo/lightUser.js')
const basicData = require('../../utils/app/basicData.js')
import {isDoubleMember} from '../../extra/apis/user/index'
const { getMallExtentionConfig, getCustomConfig } = require('../../extra/apis/common')
const master = require('../../utils/app/master.js')
const { shouldHideMemberAgreement } = require('../../extra/extraUtils/mallConfig')
Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {    quickLogin: {
    isOpen: true,
    mobileOpen: true,
    wxcardOpen: true,
  },

  flow: 'classic',
  wxCard: {
    isWxCardOpend: false,
    isWxCardShowAct: false,
    waitTimeLoading: 3,
    mch_id: 0,
  },
  mallCardSetting: {
    HavePassword: false, IsThirdCRM: false, IsOpenCard: true, IsBindCard: false, RequiredFieldsList: [], BindCardFieldsList: [],
  },
  btnName1: '快捷登录',
  btnName2: '手机号登录',
  wxOpenID: '',
  wxMNPOpenID: '',
  viewHidden: false,
  // 非密码模式
  hidden: true,
  animatezoom: true,
  animateslide: true,
  navigationBarHeight: getApp().globalData.statusBarHeight + 44,
  mallName: '商场名称',
  mallLogo: 'https://i1.mallcoo.cn/sp_mall/61g8y53f-5c8e-4eba-9c17-697111d25514.png',
  logodata: {},
  logodata_old: {},
  logodata_new: {},
  isGraphicVcode: false,
  graphicVcodeImg: null,
  graphicVcodeKeyword: null,
  mobile: null,
  graphicVcode: null,
  mobileVcode: null,
  disabledLoginBtn: 'disabled',
  code: null,
  disabled: false,
  disabledLogin: false,
  redirectUrl: '',
  isRegisterOpenCard: false, // 是否是注册即开卡
  currentID: '37',
  areaCode: [],
  selAreaCode: '86',
  internationalMobile: null,
  btnVcodeText: '获取验证码',
  btnVcodeDisabledCss: 'disabled',
  btnVcodeDisabled: false,
  t_countdown: null,
  showadvice: true, // 显示广告位
  imgheight: 0,
  openType: '',
  settings: '',
  params: {
    isGoSuccessPage: 1,
    businessSourceID: 0, // 业务来源ID
    businessSourceData: null, // 业务来源自定义数据
  },
  // 用户协议，手机号授权模式true, 密码|微信会员卡未false
  useUserAuthorize: true,
  agreement: {
    ID: '',
    IsEnable: false,
    TipsCopywritingPrefix: '',
    IsOpenUserAgreement: false,
    IsAgreementContent: false,
    AgreementName: '',
    AgreementShowType: 0,
    AgreementDiyContent: '',
    PrivacyAgreementName: '',
    IsForcedConfirmation: true,
    IsDefultChecked: false,
  },
  isConfirmAgreement: false,
  agreementData: {
    userAgreementList: [],
    isShow: false,
  },
  acceptAgreementData: {},
  //极验
  isHaveJY: false, // 暂时只有12799上海荟聚支持极验
  captchald: '',
  loadCaptcha: false,
  showMobileLogin: false,
  // 隐私协议列表（从配置中心读取）
  privacyAgreementList: [],
  },

  /**
   * 生命周期函数--监听页面加载
   */
  getCustomConfig () {
    // 获取会员路由配置（用于《会员章程》跳转链接）
    getMallExtentionConfig({
      ConfigKey: 'HJ_Member_Routes',
    }).then(res => {
      this.setData({
        urlJson: JSON.parse(res.d.ConfigValue || '{}'),
      })
    })
    // 获取隐私协议列表（配置中心）
    getCustomConfig({ key: 'HJPrivacyAgreements' })
      .then(res => {
        const raw = res?.data?.configValuesJson
        if (!raw) return
        const cfg = JSON.parse(raw)
        const list = cfg.privacyAgreementList || []
        this.setData({
          privacyAgreementList: list,
        })
      })
      .catch(err => {
        console.warn('[identity] 配置读取失败', err)
      })
  },
  onLoad: async function (options) {
    this.getCustomConfig()

    let redirectUrl = options.redirectUrl || getApp().globalData.homePageUrl
    redirectUrl = decodeURIComponent(redirectUrl)
    const mchid = common.getQueryString(redirectUrl, 'mchid')
    const opsdata = common.addParametsForLoginAndOpencard(getCurrentPages(), redirectUrl, options)
    common.setCookie(siteCommon.Cookie_User_Login_BackUrl, encodeURIComponent(redirectUrl))
    common.removeCookie(siteCommon.Cookie_User_OBC_Settings) // 进到登陆页先移除之前缓存的用户填写的信息
    this.setData({
      redirectUrl: redirectUrl,
      params: {
        businessSourceID: opsdata.ops_id || 0,
        businessSourceData: opsdata.ops_data || '',
        isGoSuccessPage: options.isGoSuccessPage == 0 ? 0 : 1,
      },
      isHaveJY: getApp().globalData.mallId == 12799,
    })

    await basicData.getMiniOpenIdSync()
    const wxMNPOpenID = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
    this.setData({ wxMNPOpenID })
    // 轻用户ID
    await getLightUser.getLigthUIDSync()

    // 获取微信openid, 1.查用户 2.关联小程序openid
    const mid = getApp().globalData.mallId
    let wxOpenID = common.getWxOpenId(mid)
    if (!wxOpenID) {
      if (options && options._wxOpenIDX) {
        if (options._wxMiniOpenId === wxMNPOpenID) {
          wxOpenID = options._wxOpenID
          common.setWxOpenId(wxOpenID)
        } else {
          common.goRoutePage(this.getOpenUrl(), 'redirectTo', true)
          return
        }
      } else {
        // step1 获取小程序openid自动登录，失败->去获取公众号openid
        this.loginForThird({ openID: wxMNPOpenID })
        return
      }
    }
    this.setData({ wxOpenID })
    this.getMall()

    // 用公众号、手机号查用户,查到就关联
    this.loginForThird(
      {
        openID: wxMNPOpenID,
        wxOpenID,
        mobile: common.getCookie(siteCommon.Cookie_Mobile),
      }
    )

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
    // 设置是否隐藏会员章程
    const mallId = getApp().globalData.mallId
    this.setData({
      hideMemberAgreement: shouldHideMemberAgreement(mallId),
    })
    this.getAgreement()
    this.getMallConfig()
    this.getPageSource()
    this.getCaptchaId()
  },
  getCaptchaId () {
    if(!this.data.isHaveJY) {
      return
    }
    getMallExtentionConfig({
      ConfigKey: 'HuiJu_JiYan_Geetest_Validate',
    }).then(res => {
      if (res.d) {
        let configValue = JSON.parse(res.d.ConfigValue)
        this.setData({ loadCaptcha:true, captchaId:configValue.captchald})
      }
    }).catch(console.log)
  },
  captchaSuccess: function (result){
    console.log('captcha-Success!')
    // 获取完成验证码时存储的验证结果
    if(typeof result !== 'object'){
      console.log('请先完成验证！')
      return
    }
    let postData = {
      MallID: getApp().globalData.mallId,
      ...result.detail,
    }
    let that = this
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/HJ/Validate`, postData, {
      successCallback (res) {
        if (res.d?.bizCode == 1 && res.d.data) {
          that.setData({
            showMobileLogin: true,
          })
          return
        }
        common.showToast(res.m != 1 ? res.e : res.d.msg)
      },
      errorCallback (err) {},
    })
  },
  // 设置快捷登录类型
  getBtnType () {
    if (this.data.flow === 'classic') {
      return 'getPhoneNumber'
    } else {
      return 'wxcard'
    }
  },
  getOpenUrl () {
    let urlnew = `${getApp().globalData.authPageRoute}?${this._formatParams()}`
    let getOpenIDUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/MP/AcceptWeiXinOpenID?_wxMiniOpenId=${this.data.wxMNPOpenID}&`
    getOpenIDUrl += `callbackUrl=${encodeURIComponent(urlnew)}`
    getOpenIDUrl += `&mng_homeUrl=${encodeURIComponent(getApp().globalData.goRoutePage)}` // "/views/home/index/index"
    return getOpenIDUrl
  },
  getlogoScale (e) {
    let self = this
    let logodata_old = self.data.logodata_old
    const { width, height } = e.detail
    if (width / height > 1) {
      // 图片横向，则以高度为168rpx，宽度自适应
      logodata_old.width = 168 * (width / height)
      logodata_old.height = 168
    } else {
      // 图片纵向，则以宽度为168rpx，高度自适应
      logodata_old.width = 168
      logodata_old.height = 168 / (width / height)
    }
    self.setData({
      logodata: logodata_old,
    })
  },
  // 获取对外接口数据
  getPageSource: function () {
    var data = {
      MallID: getApp().globalData.mallId,
      Platform: 11,
      pageType: 3,
      AppId: getApp().globalData.appId,
    }
    var self = this
    common.invokeAPI(`${api.ApiRootUrl_LiteApp}lapp/gethomepage`, data, {
      successCallback: function (res) {
        let page = JSON.parse(res.d)
        let blocks = page.ExItemList[0].Blocks[0]
        var imgurl = blocks.Contents[0].photoSrc

        self.setData({
          imgUrl: imgurl,
        })
      },
      errorCallback: function () { },
      retryCount: 2,
    })
  },

  // 获取广告位图片高度
  imageLoad: function (e) {
    var $height = e.detail.height // 获取图片真实高度
    this.setData({
      imgheight: $height,
    })
  },

  async wxLoginTap () {
    if (!this.checkIsConfirmAgreement()) {
      this.setData({
        disabled: false,
      })
    } else if (this.data.flow === 'wxcard') {
      wxcard.getLocation(this.data.wxMNPOpenID)
      wxcard.open(this)
      this.setData({ viewHidden: false })
    }
  },

  getPhoneNumber: function (e) {
    var that = this
    that.setData({
      disabled: 'disabled',
    })
    var pnEvent = e.detail
    if (pnEvent.errMsg.indexOf('ok') > 0) {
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

  loginForThird: function (param = {}) {
    var self = this
    var paramD = {
      MallID: getApp().globalData.mallId,
      AppID: getApp().globalData.appId,
      OpenID: param.openID || '',
      WxOpenID: param.wxOpenID || '',
      NotVCodeAndGraphicVCode: true,
      SNSType: 8,// 对于service，这个参数无用
      Mobile: param.mobile || '',
      LightUID: common.getCookie('_light_uid'),
    }
    common.invokeAPI(`${getApp().globalData.domain}/a/liteapp/api/identitys/LoginForThirdV2`, paramD, {
      successCallback: async function (res) {
        var uid = res.d.UID
        var redirectUrl = self.data.redirectUrl
        common.setCookie(siteCommon.Cookie_TokenName, `${res.d.Token},${res.d.ProjectType}`)
        common.setCookie(siteCommon.Cookie_UidName, uid)
        common.setCookie(siteCommon.Cookie_MiniProgramUnionIDName, res.d.WeChatMiniProgramUnionID)
        common.setCookie(siteCommon.Cookie_Mobile, res.d.Mobile || '')
        try {
          await self.openMember()
        }catch (e) {
          console.log('%c ===>openMember', 'font-size:20px;color:#5c5c;', e)
        }

        if (!res.d.Mobile) {
          wx.redirectTo({
            url: `/views/user/user/bindmobile/bindmobile?_type=identity?redirectUrl=${encodeURIComponent(redirectUrl)}`,
          })
          return
        }
        self.getMallCardForMember(uid, redirectUrl)
      },
      errorCallback: function (res) {
        if (res.m == 330) {
          common.showToast(res.e)
          setTimeout(function () {
            common.goHomePage('reLaunch')
          }, 2000)
        } else if (res.m == 334) {
          self.setData({
            viewHidden: true,
          })
        } else {
          // 小程序openid自动登录，失败->去获取公众号openid
          if (!param.wxOpenID) {
            common.goRoutePage(self.getOpenUrl(), 'redirectTo', true)
          } else {
            self.setData({
              viewHidden: true,
            })
          }
        }
      },
    })
  },

  openMember () {
    return new Promise((resolve) => {
      if(!/a\/custom\/\d+\/member/.test(decodeURIComponent(this.data.redirectUrl))) {
        resolve()
        return
      }
      isDoubleMember().then(res => {
        const ismember = res.d
        if (!ismember) {
          const postData = {
            Mallid: getApp().globalData.mallId,
            AppID: getApp().globalData.mallId,
            AppName: decodeURIComponent(this.options.appName || ''),
          }
          common.invokeAPI(`${getApp().globalData.domain}api/custom/yjhj/BingYJMemberCard`, postData, {
            successCallback: res => {
              console.log(res)
              resolve()
            },
            errorCallback: err => {
              console.warn(err)
              resolve()
            },
          })
        }else {
          resolve()
        }
      }).catch(() => resolve())
    })
  },
  async _authPortal (PhoneNumber, wxMNPOpenID, serviceCode) {
    try {
      const getInstance = await require.async('../../newPackage/portal/sdk/getInstance')
      await getInstance.default({
        openId: wxMNPOpenID,
        userId: PhoneNumber,
        token: '123456',
        serviceCode,
      })
        .then(secureNetwork => {
          const option = { userRole: 1 }
          secureNetwork
            .auth(option)
            .then(ret => {
              console.log('注册页面是否认证成功', ret)
              if (ret.status) {
                this.portalSuccess()
              } else {
                common.showToast(`认证失败${ret.status}`)
              }
            })
            .catch(e => {
              if (e.code === 50013) {
                common.showToast('请在设置中允许微信访问-本地网络', 'none', 4000)
              } else {
                common.showToast(`${e.message}`, 'none', 4000)
              }
            })
        })
        .catch(err => {
          common.showToast(`${err.message}`, 'none', 4000)
          console.log('注册页--认证失败', err)
        })
    }catch (e){
      console.log(e)
    }
  },
  portalSuccess () {
    this.data.authPortal = true
    const backUrl = this.data.redirectUrl || ''
    const redirectUrl = `${backUrl}${backUrl.includes('?') ? '&' : '?'}authPortal=1`
    this.setData({
      redirectUrl,
    })
    common.setCookie(siteCommon.Cookie_User_Login_BackUrl, encodeURIComponent(redirectUrl))
  },
  login: function (param = {}) {
    var self = this
    var wx_openid = common.getWxOpenId()
    var wx_mnp_openid = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
    let wx_mnp_unionid = common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName)
    if (!(wx_openid && wx_openid != 'null')) {
      common.goRoutePage(self.getOpenUrl(), 'redirectTo', true)
      return
    }
    var _option = {
      MallID: getApp().globalData.mallId,
      InternationalMobileCode: self.data.selAreaCode,
      Mobile: self.data.internationalMobile,
      WeChatOpenID: wx_openid,
      WeChatMiniProgramOpenID: wx_mnp_openid,
      WeChatMiniProgramUnionID: wx_mnp_unionid,
      AppID: param.AppID || '',
      Code: param.Code || '',
      EncryptedData: param.EncryptedData || '',
      Iv: param.Iv || '',
      VCode: self.data.mobileVcode,
      SMSType: 1, // 短信验证码类型
      Keyword: self.data.graphicVcodeKeyword,
      Scene: 1,
      GraphicType: 2,
      GraphicVCode: self.data.graphicVcode,
      BusinessSourceID: self.data.params.businessSourceID,
      BusinessSourceData: self.data.params.businessSourceData,
      LightUID: common.getCookie('_light_uid'),
    }
    common.invokeAPI(`${getApp().globalData.domain}/a/liteapp/api/identitys/LoginV3`, _option, {
      successCallback: async function (res) {
        if (res.m == 311) {
          common.showToast(res.e)
          return false
        }
        var uid = res.d.UID
        common.setCookie(siteCommon.Cookie_TokenName, `${res.d.Token},${res.d.ProjectType}`)
        common.setCookie(siteCommon.Cookie_UidName, uid)
        common.setCookie(siteCommon.Cookie_Mobile, res.d.Mobile || '')
        self.acceptCurrentAgreement({ detail: self.data.acceptAgreementData })
        self.setData({
          disabled: false,
          disabledLogin: false,
        })
        var redirectUrl = self.data.redirectUrl
        try {
          await self.openMember()
        }catch (e) {
          console.log('%c ===>openMember', 'font-size:20px;color:#5c5c;', e)
        }
        const userMobile = res.d.Mobile
        const serviceCode = wx.getStorageSync('serviceCode')

        if (serviceCode) {
          const wxMNPOpenID = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
          self._authPortal(userMobile, wxMNPOpenID, serviceCode)
        }
        self.getMallCardForMember(uid, redirectUrl)
      },
      errorCallback: function (res) {
        self.setData({
          disabled: false,
          disabledLogin: false,
        })
        self.getPhoneCode()
        if (res.m == 330) {
          common.showToast('您的账号已冻结')
          return false
        }
        // 334 这两个用户是 同一个用户
        if (res.m == 334) {
          self.setData({
            disabled: true,
            disabledLogin: true,
          })
          return false
        }
        if (res.m == 328) {
          common.goRoutePage(getOpenIDUrl, 'redirectTo', true)
          return false
        }
        common.showToast(res.e)
      },
    })
  },

  back: function () {
    let logodata_old = this.data.logodata_old
    let useUserAuthorize = false
    if (this.data.flow === 'classic') {
      useUserAuthorize = true
    }

    this.setData({
      hidden: true,
      animatezoom: true,
      animateslide: true,
      graphicVcodeKeyword: '',
      graphicVcode: '',
      mobileVcode: '',
      useUserAuthorize,
      logodata: logodata_old,
    })
  },

  showloginpg: function (e) {
    this.setData({
      viewHidden: true,
      hidden: false,
      animatezoom: false,
      animateslide: false,
      disabledLoginBtn: 'disabled',
      useUserAuthorize: false,
    })
    let logodata_old = this.data.logodata_old
    let logodata_new = this.data.logodata_new
    // 重新处理logo图片宽高
    if (logodata_old.width / logodata_old.height > 1) {
      // 图片横向
      logodata_new.width = 150
      logodata_new.height = 150 / (logodata_old.width / logodata_old.height)
    } else {
      // 图片纵向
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

  // 获取填写的手机号码
  getMobile: function (e) {
    this.setData({
      mobile: e.detail.value,
    })
    this.disabledLogin()
  },

  // 获取填写的图形验证码
  getGraphicVCode: function (e) {
    this.setData({
      graphicVcode: e.detail.value,
    })
    this.disabledLogin()
  },

  // 获取填写的手机短信验证码
  getMobileVCode: function (e) {
    this.setData({
      mobileVcode: e.detail.value,
    })
    this.disabledLogin()
  },

  disabledLogin: function () {
    var disabledLoginBtn = 'disabled'
    if (!!this.data.mobile && !!this.data.mobileVcode) {
      if (this.data.isGraphicVcode && !!this.data.graphicVcode) {
        disabledLoginBtn = ''
      } else if (!this.data.isGraphicVcode && !this.data.graphicVcode) {
        disabledLoginBtn = ''
      }
    }
    this.setData({
      disabledLoginBtn: disabledLoginBtn,
    })
  },

  // 获取图形验证码
  getGraphicVcode: function () {
    var self = this
    var paramD = {
      MallID: getApp().globalData.mallId,
      Scene: 1,
      Type: 2,
      Width: 60,
      Height: 30,
    }
    common.invokeAPI(api.UserGetGraphicVcode, paramD, {
      successCallback: function (res) {
        if (self.data.isGraphicVcode) {
          self.setData({
            graphicVcodeImg: res.d.Image || '',
            graphicVcodeKeyword: res.d.Keyword,
          })
        }
      },
    })
  },

  // 发送（获取）短信验证码
  getVcode () {
    var self = this
    var int_mobile = common.getInternationalMobile(self.data.selAreaCode, self.data.mobile)
    if (!int_mobile || !common.isMobile(int_mobile)) {
      common.showToast('请输入正确的手机号')
      return false
    }
    self.setData({
      internationalMobile: int_mobile,
    })
    if (self.data.isGraphicVcode && !self.data.graphicVcode) {
      common.showToast('请输入正确的图形验证码')
      return false
    }
    if(!this.checkIsConfirmAgreement()){
      return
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
      successCallback: function (res) {
        self.countdown()
        common.showToast('验证码发送成功')
      },
      errorCallback: function (res) {
        common.showToast(res.e)
      },
    })
  },

  countdown: function () {
    var self = this
    self.setData({
      btnVcodeDisabled: 'disabled',
    })
    var n = 60
    self.data.t_countdown = setInterval(function () {
      if (n == 0) {
        clearInterval(self.data.t_countdown)
        n = 60
        self.setData({
          btnVcodeText: '获取验证码',
          btnVcodeDisabled: false,
        })
        return false
      }
      self.setData({
        btnVcodeText: `${n--}秒后重试`,
      })
    }, 1000)
  },

  checkForm: function () {
    var self = this
    if (self.data.disabledLoginBtn) {
      return false
    }
    self.setData({
      disabledLogin: 'disabled',
    })
    var mobile = common.getInternationalMobile(self.data.selAreaCode, self.data.mobile)
    if (!mobile || !common.isMobile(mobile)) {
      self.setData({
        disabledLogin: false,
      })
      common.showToast('请输入正确的手机号')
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
        common.showToast('请输入正确的图形验证码')
        return false
      }
    }
    var mobileCode = self.data.mobileVcode
    if (!mobileCode) {
      self.setData({
        disabledLogin: false,
      })
      common.showToast('请输入正确的短信验证码')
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
  getMall: function () {
    var that = this
    common.invokeAPI(
      api.LiteAppGetMall,
      {
        ID: getApp().globalData.mallId,
      },
      {
        successCallback: function (res) {
          that.setData({
            mallName: !common.isNullOrEmpty(res.d.Name) ? res.d.Name : that.data.mallName,
            mallLogo: !common.isNullOrEmpty(res.d.Logo) ? common.formatImgUrl(res.d.Logo) : that.data.mallLogo,
          })
        },
        errorCallback: function (err) {
          console.log(err)
        },
      }
    )
  },

  /**
   * 获取商场配置
   */
  getMallCardSetting: function () {
    var self = this
    return new Promise(function (resolve) {
      common.invokeAPI(api.UserGetMallCardSetting, { MallID: getApp().globalData.mallId }, {
        successCallback: function (res) {
          const isRegisterOpenCard = res.d.IsRegisterOpenCard
          const isGraphicVcode = res.d.IsRegVerifiCode
          self.setData({
            isRegisterOpenCard,
            isGraphicVcode,
            'mallCardSetting.HavePassword': res.d.HaveAppPassword,
            'mallCardSetting.IsThirdCRM': res.d.IsThirdCRM,
            'mallCardSetting.IsOpenCard': res.d.IsThirdCRM ? res.d.IsOpenCard : true,
            'mallCardSetting.IsBindCard': res.d.IsBindCard,
            'mallCardSetting.RequiredFieldsList': res.d.RequiredFieldsList,
            'mallCardSetting.BindCardFieldsList': res.d.BindCardFieldsList,
          })
          resolve()
        },
        errorCallback: function () {
          resolve()
        },
      })
    })
  },


  /**
   * 国际手机号区号 触发按钮
   */
  showPicker: function () {
    if (this.data.areaCode.length == 0) return
    this.selectComponent('#areaCodeComponent').showAreaCodePop()
  },

  /**
   * 国际手机号区号 选中
   */
  confirmCodePicker: function (e) {
    this.setData({
      currentID: e.detail.codeData.ID,
      Code: e.detail.codeData.Code,
      selAreaCode: e.detail.codeData.Code,
    })
  },

  /**
   * 国际手机号区号
   */
  getMallConfig: function () {
    var self = this
    common.invokeAPI(
      api.HomeGetMallConfig,
      {
        MallID: getApp().globalData.mallId,
      },
      {
        successCallback: function (res) {
          if (!!res.d.IsInternationalMobileNumber) {
            self.setData({
              areaCode: res.d.InternationalMobileCodeList,
            })
          }
        },
      }
    )
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: async function () {
    this.getPhoneCode()
    // 监听从开卡页过来
    if (this.data.wxCard.isWxCardOpen) {
      this.setData({ viewHidden: false })
      wx.showLoading({
        title: '正在处理中...',
        mask: true,
      })
      let time = 3
      const T = setInterval(() => {
        if (time < 1) {
          return clearInterval(T)
        }
        this.setData({ 'wxCard.waitTimeLoading': --time })
      }, 1000)
      await wxcard.login(this)
    }
  },

  /**
   * 根据UID获取会员信息
   * 如果是注册即开卡，且没有开卡字段的时候，无需跳转至开卡页面，直接调开卡接口
   * 如果是注册即开卡，但是有开卡字段，跳开卡页面
   * @param {long} uid 
   * @returns 
   */
  getMallCardForMember: function (uid, redirectUrl) {
    var self = this
    if (!common.getCookie(siteCommon.Cookie_TokenName)) {
      return false
    }
    common.invokeAPI(api.UserGetMallCardForMember, {
      MallID: getApp().globalData.mallId,
      UserID: uid,
    },
    {
      successCallback: async function (res) {
        if (self.data.isRegisterOpenCard && (res.d.SyncState == 0 || res.d.SyncState == 3)) {
          const setting = self.data.mallCardSetting
          // 开卡流程，开卡字段为空，走下一步
          if (!setting.IsThirdCRM) {
            fn()
          } else {
            // 未开启绑卡按钮
            if (!setting.IsBindCard) {
              return fn()
            }
            common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?appName=${this.options.appName || ''}&${self._formatParams()}`, 'redirectTo')
          }

          function fn () {
            if (!setting.IsOpenCard) {
              common.showToast('开卡按钮未开启')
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
              common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?${self._formatParams()}`, 'redirectTo')
            }
          }
        } else {
          common.goRoutePage(redirectUrl, 'reLaunch')
        }
      },
    }
    )
  },
  // 开卡 绑卡
  openOrBindCard: function () {
    var self = this
    var url = api.UserOpenOrBindCard
    var postData = {
      MallID: getApp().globalData.mallId,
      Mobile: common.getCookie(siteCommon.Cookie_Mobile),
      mcSetting: '{}',
      SNSType: 3,
      DataSource: 11,
      InvitedUID: common.getCookie(siteCommon.Cookie_InviterID),
      UnionID: common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName),
      BusinessSourceID: self.data.params.businessSourceID,
      BusinessSourceData: self.data.params.businessSourceData,
      OauthID: common.getWxOpenId(),
      MiniOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
    }

    const serviceCode = wx.getStorageSync('serviceCode')
    if (serviceCode) {
      postData.DataSource = 6
      wx.removeStorageSync('serviceCode')
    }

    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        common.setCookie(siteCommon.Cookie_TokenName, `${res.d.Token},${res.d.ProjectType}`)
        common.setCookie(siteCommon.Cookie_UidName, res.d.UID)
        self.setData({
          disabled: false,
        })
        // 跳过成功页，直接返回
        if (self.data.params.isGoSuccessPage == 0) {
          common.goRoutePage(self.data.redirectUrl, 'reLaunch')
          return
        }
        let gotoUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/success`
        common.goRoutePage(gotoUrl, 'reLaunch')
      },
      errorCallback: function (res) {
        self.setData({
          disabled: false,
        })
        if (res.m == 307) {
          common.showToast('已是本商场会员')
          common.goRoutePage(self.data.redirectUrl, 'reLaunch')
        } else {
          common.showToast(res.e)
        }
      },
    })
  },

  _formatParams () {
    const { businessSourceID, businessSourceData, isGoSuccessPage } = this.data.params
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

  getPhoneCode: function () {
    var self = this
    common.getcode(function (code) {
      self.setData({
        code: code,
      })
    })
  },
  // 获取用户注册协议
  getAgreement () {
    common.invokeAPI(
      `${api.ApiRootUrl_User}Agreement/GetUserAgreementConfig`,
      {
        MallID: getApp().globalData.mallId,
      },
      {
        successCallback: (res) => {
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
              if (AgreementShowType === 0 || AgreementShowType === 1) {
                const { ID, AgreementName, AgreementDiyContent, PrivacyAgreementName, IsForcedConfirmation, IsDefultChecked } = res.d.UserAgreement
                agreement = {
                  ID,
                  IsEnable: true,
                  TipsCopywritingPrefix: AgreementShowType === 0 ? '我已阅读并同意' : '',
                  IsOpenUserAgreement: true,
                  IsAgreementContent: true,
                  AgreementShowType,
                  AgreementDiyContent,
                  AgreementName,
                  PrivacyAgreementName,
                  IsForcedConfirmation,
                  IsDefultChecked,
                }
              } else if (AgreementShowType === 2) {
                if (res.d.CustomUserAgreementList?.length) {
                  if (res.d.CustomUserAgreementList.length === 1) {
                    const { ID, TipsCopywritingPrefix, IsAgreementContent, AgreementName, IsForcedConfirmation, IsDefultChecked } = res.d.CustomUserAgreementList[0]
                    agreement = {
                      ID,
                      IsEnable: true,
                      TipsCopywritingPrefix: TipsCopywritingPrefix || '我已阅读并同意',
                      IsOpenUserAgreement: true,
                      IsAgreementContent,
                      AgreementShowType,
                      AgreementDiyContent: '',
                      AgreementName,
                      PrivacyAgreementName: '',
                      IsForcedConfirmation,
                      IsDefultChecked,
                    }
                  } else {
                    res.d.CustomUserAgreementList.forEach(function (item) {
                      item.AgreementShowType = AgreementShowType
                    })
                    this.setData({
                      'agreementData.userAgreementList': res.d.CustomUserAgreementList,
                      openType: '',
                    })
                  }
                }
              }
              if (Object.keys(agreement).length) {
                this.setData({
                  agreement,
                  openType: agreement.IsOpenUserAgreement && !agreement.IsDefultChecked ? '' : this.getBtnType(),
                }, () => {
                  this.setSingleAgreementData()
                })
                return
              }
            }
          }
        },
      }
    )
  },
  // 检测协议是否勾选
  checkIsConfirmAgreement () {
    if (!this.data.agreement.IsDefultChecked) {
      common.showToast('请勾选按钮下方协议')
      return false
    }
    if (this.data.agreementData.userAgreementList.length && !this.data.isConfirmAgreement) {
      this.setData({
        'agreementData.isShow': true,
      })
      return false
    }
    return true
  },
  // 跳转至协议页
  showAgreement (e) {
    const { type, id } = e.currentTarget.dataset
    wx.navigateTo({
      url: `/views/identity/agreement/agreement?type=${type}&id=${id}`,
    })
  },
  // 接收协议
  acceptLoginCallBack (e) {
    this.data.acceptAgreementData = e.detail
    this.setData({
      isConfirmAgreement: true,
      'agreementData.isShow': false,
    })
    // open-type=getPhoneNumber 直接拉起授权，无需定义事件
    if (!this.data.useUserAuthorize) {
      // 微信会员卡模式
      if (this.data.hidden !== false) {
        this.wxLoginTap()
      } else {
        this.login()
      }
    }
  },
  // 拒绝协议
  notAcceptLoginCallBack () {
    this.setData({
      'agreementData.isShow': false,
      isConfirmAgreement: false,
    })
  },
  // 获取用户手机号
  getAcceptPhoneNumber (e) {
    this.getPhoneNumber(e.detail)
  },
  // 手动调用一次确认协议接口
  acceptCurrentAgreement (e) {
    const { agreementShowType, agreementIDList } = e.detail
    if (agreementShowType === 0 || agreementShowType === 1) return // 标准和自定义不需要手动确认
    const obj = agreementShowType === 2 ? {
      IsConfirmationCustomAgreement: true,
      CustomAgreementIDList: agreementIDList,
    } : {}
    const postData = {
      MallID: getApp().globalData.mallId,
      UserID: common.getUid(),
      ...obj,
    }
    common.invokeAPI(`${api.ApiRootUrl_User}Agreement/UserAgreementConfirm`, postData, {
      successCallback: function (res) { },
      errorCallback: function (res) { },
    })
  },
  // 自定义2.0单选赋值
  setSingleAgreementData () {
    if (this.data.agreement.AgreementShowType === 2) {
      if (this.data.agreement.IsDefultChecked) {
        this.data.acceptAgreementData = {
          agreementShowType: this.data.agreement.AgreementShowType,
          agreementIDList: [this.data.agreement.ID],
        }
      } else {
        this.data.acceptAgreementData = {}
      }
    } else {
      this.data.acceptAgreementData = {}
    }
  },
  // 勾选协议
  agreementClick () {
    this.setData({
      'agreement.IsDefultChecked': !this.data.agreement.IsDefultChecked,
    }, () => {
      // this.setSingleAgreementData()
    })
    // this.setData({
    //   openType: this.data.agreement.IsDefultChecked ? this.getBtnType() : '',
    // })
  },
  wxCardTipClick (){
    this.setData({
      wxcardTip: true,
    })
  },
  wxCardTipCancel (){
    this.setData({
      wxcardTip: false,
    })
  },
  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {
    clearInterval(this.data.t_countdown)
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    clearInterval(this.data.t_countdown)
  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () { },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () { },
}))
