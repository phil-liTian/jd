// views/identity/index/index.js
const master = require('../../utils/app/master.js')
const api = require('../../utils/config/api.js')
const common = require('../../utils/common.js')
const siteCommon = require('../../utils/config/site.js')
const app = getApp()

Page({
  /**
   * 页面的初始数据
   */
  data: {
    viewHidden: false,
    hidden: true,
    animatezoom: true,
    animateslide: true,
    navigationBarHeight: app.globalData.statusBarHeight + 44,
    mallName: '商场名称',
    mallLogo: 'https://i1.mallcoo.cn/sp_mall/61g8y53f-5c8e-4eba-9c17-697111d25514.png',
    mallUserAgreementDiyDesc: '登录即代表您已阅读并同意<a class="fc_default">《用户注册协议》</a>',
    mallUserAgreementVer: 1,
    isGraphicVcode: false,
    graphicVcodeImg: null,
    graphicVcodeKeyword: null,
    mobile: null,
    graphicVcode: null,
    mobileVcode: null,
    disabledLoginBtn: 'disabled',
    wxMNPOpenID: null,
    wxOpenID: null,
    wxToken: null,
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
    businessSourceID: 0, // 业务来源ID
    businessSourceData: null, // 业务来源自定义数据
    showadvice: true, // 显示广告位
    imgheight: 0,
    customOpenCardType: '', // 定制拉新 类型
    openType: 'getPhoneNumber',
    // 用户协议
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
      Config: {},
      Config1: {},
    },
    isConfirmAgreement: false,
    agreementData: {
      userAgreementList: [],
      isShow: false,
    },
    acceptAgreementData: {},
  },
  // 获取用户注册协议
  getAgreement () {
    common.invokeAPI(
      `${api.ApiRootUrl_User}Agreement/GetNewUserAgreementConfig`,
      {
        MallID: getApp().globalData.mallId,
      },
      {
        successCallback: res => {
          if (res.m === 1 && !common.isNullOrEmpty(res.d)) {
            if (!res.d.IsOpenUserAgreement) return
            let agreement = {}
            if (res.d.UserAgreement) {
              const { AgreementShowType } = res.d.UserAgreement
              const Type = res.d.Type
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
                      TipsCopywritingPrefix: TipsCopywritingPrefix || '我已阅读并同意',
                      IsOpenUserAgreement: true,
                      IsAgreementContent,
                      AgreementShowType,
                      AgreementDiyContent: '',
                      AgreementName,
                      PrivacyAgreementName: '',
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
                    res.d.CustomUserAgreementList.forEach(function (item) {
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
                      'agreementData.userAgreementList': res.d.CustomUserAgreementList,
                      openType: '',
                    })
                  }
                }
              }
              if (Object.keys(agreement).length) {
                this.setData(
                  {
                    agreement,
                    openType: agreement.IsOpenUserAgreement && !agreement.IsDefultChecked ? '' : 'getPhoneNumber',
                  },
                  () => {
                    this.setSingleAgreementData()
                  }
                )
              }
            }
          }
        },
      }
    )
  },
  // 检测协议是否勾选
  checkIsConfirmAgreement () {
    if (this.data.agreement.IsOpenUserAgreement && !this.data.agreement.IsDefultChecked) {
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
    const { type, config } = e.currentTarget.dataset
    wx.navigateTo({
      url: `/views/identity/agreement/agreement?type=${type}&config=${encodeURIComponent(JSON.stringify(config))}`,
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
      if (!this.data.hidden) {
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
    if (getCurrentPages().length === 1) {
      // 说明当前是第一页
      common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
    } else {
      wx.navigateBack({
        delta: 1,
      })
    }
  },

  // 手动调用一次确认协议接口
  acceptCurrentAgreement (e) {
    const { type, userAgreementID, agreementShowType, agreementIDList } = e.detail
    // 自定2.0需要手动确认
    if (agreementShowType === 2)  {
      const postData = {
        MallID: getApp().globalData.mallId,
        UserID: common.getUid(),
        Type: type,
        UserAgreementID: userAgreementID,
        CustomAgreementIDList: agreementIDList,
        IsConfirmationCustomAgreement: true,
      }
      common.invokeAPI(`${api.ApiRootUrl_User}Agreement/NewUserAgreementConfirm`, postData, {
        successCallback: function (res) { },
        errorCallback: function (res) { },
      })
    }
  },
  // 自定义2.0单选赋值
  setSingleAgreementData () {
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
  agreementClick () {
    this.setData(
      {
        'agreement.IsDefultChecked': !this.data.agreement.IsDefultChecked,
      },
      () => {
        this.setSingleAgreementData()
      }
    )
    this.setData({
      openType: this.data.agreement.IsDefultChecked ? 'getPhoneNumber' : '',
    })
  },
  // 获取用户手机号
  getAcceptPhoneNumber (e) {
    this.getPhoneNumber(e.detail)
  },
  wxLoginTap () {
    if (!this.checkIsConfirmAgreement()) {
      this.setData({
        disabled: false,
      })
    }
  },
  cancelLogion: function () {
    console.log('cancelLogin')
    common.goHomePage('reLaunch')
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    var self = this
    var redirectUrl = options.redirectUrl || app.globalData.homePageUrl
    redirectUrl = decodeURIComponent(redirectUrl)
    var opsdata = common.addParametsForLoginAndOpencard(getCurrentPages(), redirectUrl, options)
    self.setData({
      redirectUrl: redirectUrl,
      wxToken: options._wxToken || '',
      businessSourceID: opsdata.ops_id || 0,
      businessSourceData: opsdata.ops_data || '',
    })

    // 武汉恒隆 拉新参数验证
    if (options && !common.isNullOrEmpty(options.hltype) && options.hltype == 'cobc') {
      self.setData({
        customOpenCardType: options.hltype,
      })
    }

    self.getMall()
    self.getAgreement()
    self.getMallCardSetting()
    self.getMallConfig()
    self.getPageSource()
    var token = common.getCookie(siteCommon.Cookie_TokenName)
    var wxOpenID = common.getWxOpenId() || ''
    var wxMNPOpenID = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
    var wxMNPUnionID = common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName)

    // 如果cookie中不存在token
    // 1、获取小程序openid自动登录
    // 2、如果小程序中不存在用户则获取微信openid
    // 3、根据code获取用户的登录信息(token、uid等)
    if ((options && options._wxOpenID) || !!wxOpenID) {
      var setOpenID = ''
      if (options && options._wxOpenID) {
        setOpenID = options._wxOpenID
      } else if (wxOpenID) {
        setOpenID = wxOpenID
      }
      common.setWxOpenId(setOpenID)
      self.setData({
        wxOpenID: setOpenID,
      })
    } else {
      if (!wxOpenID) {
        // common.getcode(function (code) {
        //   self.getUserInfo(code);
        // });
      } else {
        self.setData({
          viewHidden: true,
        })
      }
    }

    var cookieMobile = common.getCookie(siteCommon.Cookie_Mobile)
    if (wxMNPOpenID) {
      var param = {
        openID: wxMNPOpenID,
        mnpUnionID: wxMNPUnionID,
        wxOpenID: setOpenID,
        mobile: cookieMobile,
      }
      self.loginForThird(param)
    } else {
      common.getcode(function (code) {
        var param = {
          code: code,
          wxOpenID: setOpenID,
          mobile: cookieMobile,
        }
        self.loginForThird(param)
      })
    }
  },
  // 获取对外接口数据
  getPageSource: function () {
    var domain = getApp().globalData.domain
    var data = {
      MallID: getApp().globalData.mallId,
      Platform: 11,
      pageType: 3,
    }
    var self = this
    common.invokeAPI(`${domain}a/liteapp/api/lapp/gethomepage`, data, {
      successCallback: function (res) {
        let page = JSON.parse(res.d)
        let blocks = page.ExItemList[0].Blocks[0]
        var imgurl = blocks.Contents[0].photoSrc

        self.setData({
          imgUrl: imgurl,
        })
      },
      errorCallback: function () {},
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
  /**
   * 判断微信token是否正确，如果正确自动
   */
  checkWXTokenAndLogin: function (token) {
    if (!token) {
      return false
    }
    var paramD = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(api.LiteAppCheckTokenAndLogin, param, {
      successCallback: function () {},
    })
    `${ApiRootUrl_LiteApp}identitys/CheckTokenAndLogin`
  },

  AcceptMNPAndWXToken: function (wx_openid, wx_mnp_openid, wx_mnp_unionid) {
    var self = this
    var api = require('../../utils/config/api.js')
    var util = require('../../utils/util/util.js')
    common.invokeAPI(
      `${getApp().globalData.domain}/a/liteapp/api/identitys/LoginV3`,
      {
        MallID: getApp().globalData.mallId,
        WeChatOpenID: wx_openid,
        WeChatMiniProgramOpenID: wx_mnp_openid,
        BusinessSourceID: self.data.businessSourceID,
        BusinessSourceData: self.data.businessSourceData,
      },
      {
        successCallback: function (res) {
          var uid = res.d.UID
          common.setCookie(siteCommon.Cookie_TokenName, `${res.d.Token},${res.d.ProjectType}`)
          common.setCookie(siteCommon.Cookie_UidName, uid)
          common.setCookie(siteCommon.Cookie_Mobile, res.d.Mobile || '')
          self.getMallCardForMember(uid)
          // common.goRoutePage(redirectUrl, 'reLaunch')
        },
        errorCallback: function (res) {
          self.setData({
            viewHidden: true,
          })
        },
      }
    )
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
      common.getLigthUID(() => {
        that.login(paramD)
      })
    } else {
      that.setData({
        disabled: false,
      })
    }
  },

  loginForThird: function (param = {}) {
    var self = this
    var paramD = {
      MallID: app.globalData.mallId,
      Code: param.code || '',
      AppID: app.globalData.appId,
      OpenID: param.openID || '',
      MnpUnionID: param.mnpUnionID || '',
      WxOpenID: param.wxOpenID || '',
      NotVCodeAndGraphicVCode: true,
      SNSType: 8,
      Mobile: param.mobile || '',
    }
    common.invokeAPI(`${getApp().globalData.domain}/a/liteapp/api/identitys/LoginForThirdV2`, paramD, {
      successCallback: function (res) {
        var uid = res.d.UID
        var redirectUrl = self.data.redirectUrl
        common.setCookie(siteCommon.Cookie_TokenName, `${res.d.Token},${res.d.ProjectType}`)
        common.setCookie(siteCommon.Cookie_UidName, uid)
        common.setCookie(siteCommon.Cookie_MiniProgramOpenIDName, res.d.WeChatMiniProgramOpenID)
        common.setCookie(siteCommon.Cookie_MiniProgramUnionIDName, res.d.WeChatMiniProgramUnionID)
        common.setCookie(siteCommon.Cookie_Mobile, res.d.Mobile || '')
        self.getMallCardForMember(uid)

        // common.goRoutePage(redirectUrl, 'reLaunch')
      },
      errorCallback: function (res) {
        if (res.m == 330) {
          common.showToast(res.e)
          setTimeout(function () {
            common.goHomePage('reLaunch')
          }, 2000)
        } else {
          common.setCookie(siteCommon.Cookie_MiniProgramOpenIDName, res.d.WeChatMiniProgramOpenID)
          common.setCookie(siteCommon.Cookie_MiniProgramUnionIDName, res.d.WeChatMiniProgramUnionID)

          var urlnew = `/custom/identity/identity?redirectUrl=${encodeURIComponent(self.data.redirectUrl)}`
          if (self.data.businessSourceID != 0) {
            urlnew += `&_ops_id=${self.data.businessSourceID}`
          }
          if (!common.isNullOrEmpty(self.data.businessSourceData)) {
            urlnew += `&_ops_data=${self.data.businessSourceData}`
          }
          if (!common.isNullOrEmpty(self.data.customOpenCardType)) {
            urlnew += `&hltype=${self.data.customOpenCardType}`
          }
          var getOpenIDUrl = `${app.globalData.domain}a/user/${app.globalData.mallId}/MP/AcceptWeiXinOpenID?`
          getOpenIDUrl += `callbackUrl=${encodeURIComponent(urlnew)}`
          getOpenIDUrl += `&mng_homeUrl=${encodeURIComponent(app.globalData.goRoutePage)}` // "/views/home/index/index"
          // common.goRoutePage(getOpenIDUrl, 'redirectTo', true)
          // common.goRoutePage(getOpenIDUrl, 'reLaunch')

          if (!!self.data.wxOpenID && res.m == 328 && !!common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)) {
            self.AcceptMNPAndWXToken(self.data.wxOpenID, common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName))
            return false
          } else {
            common.goRoutePage(getOpenIDUrl, 'reLaunch')
          }
        }
      },
    })
  },

  login: function (param = {}) {
    var self = this
    var wx_openid = common.getWxOpenId()
    var wx_mnp_openid = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
    var _option = {
      MallID: app.globalData.mallId,
      InternationalMobileCode: self.data.selAreaCode,
      Mobile: self.data.internationalMobile,
      WeChatOpenID: wx_openid,
      WeChatMiniProgramOpenID: wx_mnp_openid,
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
      BusinessSourceID: self.data.businessSourceID,
      BusinessSourceData: self.data.businessSourceData,
    }
    common.invokeAPI(`${getApp().globalData.domain}/a/liteapp/api/identitys/LoginV3`, _option, {
      successCallback: function (res) {
        if (res.m == 311) {
          common.showToast(res.e)
          return false
        }
        var uid = res.d.UID
        common.setCookie(siteCommon.Cookie_TokenName, `${res.d.Token},${res.d.ProjectType}`)
        common.setCookie(siteCommon.Cookie_UidName, uid)
        common.setCookie(siteCommon.Cookie_Mobile, res.d.Mobile || '')
        self.setData({
          disabled: false,
          disabledLogin: false,
        })
        self.acceptCurrentAgreement({ detail: self.data.acceptAgreementData })
        self.getMallCardForMember(uid)
        // common.goRoutePage(redirectUrl, 'reLaunch')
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
        common.showToast(res.e)
      },
    })
  },

  /**
   * 根据code获取用户的登录信息（token、uid等）
   */
  getUserInfo: function (code) {
    var self = this
    common.invokeAPI(
      `${getApp().globalData.domain}/a/liteapp/api/identitys/LoginForThirdV2`,
      {
        MallID: app.globalData.mallId,
        Code: code,
        AppID: app.globalData.appId,
        NotVCodeAndGraphicVCode: true,
        SNSType: 8,
      },
      {
        successCallback: function (res) {
          var uid = res.d.UID
          common.setCookie(siteCommon.Cookie_TokenName, `${res.d.Token},${res.d.ProjectType}`)
          common.setCookie(siteCommon.Cookie_UidName, uid)
          common.setCookie(siteCommon.Cookie_MiniProgramOpenIDName, res.d.WeChatMiniProgramOpenID)
          common.setCookie(siteCommon.Cookie_MiniProgramUnionIDName, res.d.WeChatMiniProgramUnionID)
          common.setCookie(siteCommon.Cookie_Mobile, res.d.Mobile || '')
          self.getMallCardForMember(uid)
          // common.goRoutePage(self.data.redirectUrl, 'reLaunch')
        },
        errorCallback: function (res) {
          if (res.m == 330) {
            wx.showLoading({
              title: res.e,
            })
          } else {
            debugger

            var urlnew = `/custom/identity/identity?redirectUrl=${encodeURIComponent(self.data.redirectUrl)}`
            if (self.data.businessSourceID != 0) {
              urlnew += `&_ops_id=${self.data.businessSourceID}`
            }
            if (!common.isNullOrEmpty(self.data.businessSourceData)) {
              urlnew += `&_ops_data=${self.data.businessSourceData}`
            }
            if (!common.isNullOrEmpty(self.data.customOpenCardType)) {
              urlnew += `&hltype=${self.data.customOpenCardType}`
            }
            var getOpenIDUrl = `${app.globalData.domain}a/user/${app.globalData.mallId}/MP/AcceptWeiXinOpenID?`
            getOpenIDUrl += `callbackUrl=${encodeURIComponent(urlnew)}`
            getOpenIDUrl += `&mng_homeUrl=${encodeURIComponent(app.globalData.goRoutePage)}` // "/views/home/index/index"
            // common.goRoutePage(getOpenIDUrl, 'redirectTo', true)
            common.goRoutePage(getOpenIDUrl, 'reLaunch')
          }
        },
      }
    )
  },

  back: function () {
    this.setData({
      hidden: true,
      animatezoom: true,
      animateslide: true,
      graphicVcodeKeyword: '',
      graphicVcode: '',
      mobileVcode: '',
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
    if (this.data.isGraphicVcode) {
      this.getGraphicVcode()
    }
    if (!this.checkIsConfirmAgreement()) {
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
      MallID: app.globalData.mallId,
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
  getVcode: function () {
    var self = this
    var mobile = self.data.mobile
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
    var paramD = {
      MallID: app.globalData.mallId,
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
        ID: app.globalData.mallId,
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
      common.invokeAPI(
        api.UserGetMallCardSetting,
        { MallID: getApp().globalData.mallId },
        {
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
        }
      )
    })
  },

  /**
   * 国际手机号区号 触发按钮
   */
  showPicker: function () {
    console.log(this.data.areaCode)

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
        MallID: app.globalData.mallId,
      },
      {
        successCallback: function (res) {
          if (res.d.IsInternationalMobileNumber) {
            self.setData({
              areaCode: res.d.InternationalMobileCodeList,
            })
          }
          console.log(self.data.areaCode)
        },
      }
    )
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {},

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function (options) {
    if (options && options._wxOpenID) {
      // 如有openid，则调用login，生成用户
      // wx.getStorageSync('_wx_openid', options._wxOpenID);
    }
    this.getPhoneCode()
  },

  // 根据UID获取会员信息
  getMallCardForMember: function (uid) {
    var self = this
    if (!common.getCookie(siteCommon.Cookie_TokenName)) {
      return false
    }
    common.invokeAPI(
      api.UserGetMallCardForMember,
      {
        MallID: app.globalData.mallId,
        UserID: uid,
      },
      {
        successCallback: function (res) {
          let gotoObc = function () {
            var redirectUrl = self.data.redirectUrl
            if (self.data.isRegisterOpenCard && (res.d.SyncState == 0 || res.d.SyncState == 3)) {
              if (!common.isNullOrEmpty(self.data.customOpenCardType)) {
                // let customObcUrl = getApp().globalData.domain + "a/custom/" + getApp().globalData.mallId + "/HL/opencard?_ops_id=20001&_ops_data=" + self.data.businessSourceData;
                let customObcUrl =
                  `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?_ops_id=20001&_ops_data=${self.data.businessSourceData}`
                common.goRoutePage(customObcUrl, 'reLaunch')
                return
              }
              common.goRoutePage(
                `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(redirectUrl)}`,
                'reLaunch'
              )
            } else {
              common.goRoutePage(redirectUrl, 'reLaunch')
            }
          }
          self.GetMemberProfile(gotoObc)
        },
      }
    )
  },

  GetMemberProfile: function (gotoOBC) {
    var self = this
    let mobile = common.getCookie('_mobile')
    // 登录页面-当前用户，没有手机号
    if (common.isNullOrEmpty(mobile)) {
      gotoOBC()
      return false
    }

    let data = {
      MallId: getApp().globalData.mallId,
      CheckMemberKey: mobile,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/HL/GetMemberProfile`, data, {
      successCallback (res) {
        if (res.m == 1) {
          if (res.d.MemberProfile && res.d.MemberProfile.TierCode == '000000000') {
            if (!common.isNullOrEmpty(self.data.customOpenCardType)) {
              // let customObcUrl = getApp().globalData.domain + "a/custom/" + getApp().globalData.mallId + "/HL/opencard?_ops_id=20001&_ops_data=" + self.data.businessSourceData;
              let customObcUrl =
                `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?_ops_id=20001&_ops_data=${self.data.businessSourceData}`
              common.goRoutePage(customObcUrl, 'reLaunch')
              return
            }
            common.goRoutePage(
              `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(self.data.redirectUrl)}`,
              'reLaunch'
            )
            return
          }
          if (res.d && res.d.MemberProfile && (!res.d.mallcard || res.d.mallcard.ID == 0)) {
            common.goRoutePage(
              `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/changecard?redirectUrl=${encodeURIComponent(self.data.redirectUrl)}`,
              'reLaunch'
            )
            return
          } else {
            gotoOBC()
          }
        }
      },
      errorCallback: function (err) {
        if (err.m == 10050001) {
          gotoOBC()
        }
      },
    })
  },

  getPhoneCode: function () {
    var self = this
    common.getcode(function (code) {
      self.setData({
        code: code,
      })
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
  onPullDownRefresh: function () {},

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {},
})
