// views/identity/index/index.js
const api = require('../../utils/config/api.js')
const common = require('../../utils/common.js')
const siteCommon = require('../../utils/config/site.js')
const wxcard = require('./wxcard')
const { getMiniOpenIdSync } = require('../../utils/app/basicData.js')
const blacklist = require('./blacklist.js')
const statistics = require('../../utils/statistics/statistics.js')
const tdSdk = require('../../utils/util/tdSdk.js')

Page({
  /**
   * 页面的初始数据
   */
  data: {
    flow: 'classic',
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
    btnName1: '快捷登录',
    btnName2: '手机号登录',
    wxOpenID: '',
    wxOpenCode: '',
    viewHidden: false,
    // 非密码模式
    hidden: true,
    animatezoom: true,
    animateslide: true,
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    mallName: '商场名称',
    mallLogo: '',
    logodata: {},
    logodata_old: {},
    logodata_new: {},
    loadGraphicPlugin: false, // 新版图形验证码插件是否加载
    graphicVCodeType: 1, // 图形验证码类型 1: 自研、 2: 京东
    verifySlideTokenCRequest: {}, // 京东滑块验证码验证所需参数
    isRegVerifiCodePlat: false, // 是否开启 平台授权登陆验证
    isGraphicVcode: false, // 是否开启图形验证码
    graphicVcode: '', // 图形验证码输入值
    graphicVcodeImg: '', // 图形验证码图片
    graphicVcodeKeyword: '', // 图形验证码原始值
    isOpenVerify: false, // 是否打开了图形校验弹框
    mobile: null,
    mobileVcode: null,
    formErrors: {
      mobile: '',
      mobileVcode: '',
    },
    disabledLoginBtn: 'disabled',
    disabled: '',
    redirectUrl: '',
    isRegisterOpenCard: false, //是否是注册即开卡
    currentID: '37',
    areaCode: [],
    selAreaCode: '86',
    internationalMobile: null,
    btnVcodeText: '获取验证码',
    btnVcodeDisabledCss: 'disabled',
    btnVcodeDisabled: false,
    t_countdown: null,
    showadvice: true, //显示广告位
    imgheight: 0,
    openType: '',
    settings: '',
    params: {
      isGoSuccessPage: 1,
      businessSourceID: 0, //业务来源ID
      businessSourceData: null, //业务来源自定义数据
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
    // 黑名单
    blacklist: {
      isShow: false,
      type: 1, // 1 禁用， 2 快捷登录组件
      isShowPhoneModal: false,
      serviceMobile: '',
    },
    wxcardTip: false,
    isAutoChecked: false,
    smsLoading: false,
    frozenModalVisible: false,
    riskVerifyData: {}, // 风控校验参数
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: async function (options) {
    common.logInfo(`identity-options:${JSON.stringify(options)}`, 1)
    let redirectUrl = options.redirectUrl || getApp().globalData.homePageUrl
    redirectUrl = decodeURIComponent(redirectUrl)
    const mchid = common.getQueryString(redirectUrl, 'mchid')
    const opsdata = common.addParametsForLoginAndOpencard(
      getCurrentPages(),
      redirectUrl,
      options
    )
    common.setCookie(
      siteCommon.Cookie_User_Login_BackUrl,
      encodeURIComponent(redirectUrl)
    )
    common.removeCookie(siteCommon.Cookie_User_OBC_Settings) // 进到登陆页先移除之前缓存的用户填写的信息
    this.setData({
      redirectUrl: redirectUrl,
      params: {
        businessSourceID: opsdata.ops_id || 0,
        businessSourceData: opsdata.ops_data || '',
        isGoSuccessPage: options.isGoSuccessPage == 0 ? 0 : 1,
      },
    })
    // 获取微信openid, 1.查用户 2.关联小程序openid
    let wxOpenCode = options.authcode
    if (wxOpenCode) {
      this.setData({
        wxOpenCode,
      })
      if (getApp().globalData.isGroup && common.isLogin()) {
        return this.groupAuth()
      }
      let wxAppid = options.wxAppid
      if (wxAppid) {
        return this.autoAuth({ authCode: wxOpenCode, appId: wxAppid })
      }
      this.setData({
        viewHidden: true,
      })
    } else {
      return this.autoAuth()
    }
    this.getMall()

    // 商场配置，是否注册即开卡
    await this.getMallCardSetting()
    // 从 redirectUrl 解析 mchid，若已有则直接进入微信卡流程
    if (mchid && this.data.isRegisterOpenCard) {
      try {
        await requirePlugin.async('businessCirclePlugin')
        this.setData({
          flow: 'wxcard',
          btnName1: '快捷注册登录并授权自动积分',
          btnName2: '手机号登录',
          useUserAuthorize: false,
          'wxCard.mch_id': mchid,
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
      this.setData({ 'quickLogin.isOpen': false })
    }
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
    let getOpenIDUrl = `${getApp().globalData.domain}v/view/getopenid?mid=${
      getApp().globalData.mallId
    }&`
    getOpenIDUrl += `callbackUrl=${encodeURIComponent(urlnew)}`
    getOpenIDUrl += `&mng_homeUrl=${encodeURIComponent(
      getApp().globalData.goRoutePage
    )}`
    return getOpenIDUrl
  },
  getlogoScale (e) {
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
  getPageSource: function () {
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
        successCallback: function (res) {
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
        errorCallback: function () {
          resolve()
        },
      })
    })
  },

  //获取广告位图片高度
  imageLoad: function (e) {
    var $height = e.detail.height //获取图片真实高度
    this.setData({
      imgheight: $height,
    })
  },

  // 微信手机号快捷登录
  handleWxLogin (pnEvent) {
    common.getcode(code => {
      this.authLogin({
        Code: code,
        AppID: getApp().globalData.appId,
        EncryptedData: pnEvent.encryptedData,
        Iv: pnEvent.iv,
      })
    })
  },

  // 开通微信会员卡登录
  async handleWxOpenCardLogin () {
    try {
      const myPluginInterface = await requirePlugin.async(
        'businessCirclePlugin'
      )
      const wxMNPOpenID = await getMiniOpenIdSync(true)
      myPluginInterface.getLocation(wxMNPOpenID).catch(e => {
      })
      wxcard.open(this, wxMNPOpenID)
      this.setData({ viewHidden: false })
    } catch (e) {}
  },

  async wxLoginTap () {
    // 如果开启了平台授权验证，再每次点击完微信授权码后需要重置下授权状态，方便下次点击
    if (!this.checkIsConfirmAgreement()) {
      this.setData({
        disabled: false,
      })
    } else if (this.data.flow === 'wxcard') {
      if (this.data.isRegVerifiCodePlat) {
        this.triggerVerifyGraphicVcode({
          success: () => {
            this.handleWxOpenCardLogin()
          },
        })
      } else {
        this.handleWxOpenCardLogin()
      }
    }
  },

  getPhoneNumber: function (e) {
    if (this.data.disabled === 'disabled') return
    this.setData({
      disabled: 'disabled',
    })
    var pnEvent = e.detail
    if (pnEvent.errMsg.indexOf('ok') > 0) {
      if (this.data.isRegVerifiCodePlat) {
        this.triggerVerifyGraphicVcode({
          success: () => {
            this.setData({
              disabled: 'disabled',
            })
            this.handleWxLogin(pnEvent)
          },
          fail: () => {
            this.setData({
              disabled: '',
            })
          },
        })
      } else {
        this.handleWxLogin(pnEvent)
      }
    } else {
      this.setData({
        disabled: '',
        isConfirmAgreement: false,
      })
    }
  },
  // 集团版激活
  groupAuth: function () {
    var self = this
    common.getcode(function (code) {
      common.invokeAPI(
        `${getApp().globalData.domain}api/passport/wx/mp/loginAndBind`,
        {
          authCode: self.data.wxOpenCode,
          mallId: getApp().globalData.mallId,
          mpAppId: getApp().globalData.appId,
          mpAuthCode: code,
        },
        {
          successCallback: function (res) {
            common.setUserCookie(res)
            const redirectUrl = self.data.redirectUrl
            if (!res.d.mobile) {
              wx.redirectTo({
                url: `/views/user/user/bindmobile/bindmobile?_type=identity&redirectUrl=${encodeURIComponent(
                  redirectUrl
                )}`,
              })
              return
            }
            self.getMallCardForMember(res.d.userId, redirectUrl)
          },
          errorCallback: function (res) {
            common.setUserCookie(res)
            if (res.m == 330) {
              common.showToast(res.e)
              setTimeout(function () {
                common.goHomePage('reLaunch')
              }, 2000)
            } else if (res.m == 328) {
              common.goRoutePage(self.data.redirectUrl, 'redirectTo')
            } else {
              // 小程序自动登录，失败->去获取公众号openid
              common.goRoutePage(self.getOpenUrl(), 'redirectTo', true)
            }
          },
        }
      )
    })
  },
  // 手机授权登录
  authLogin: function (param = {}) {
    const self = this
    common.getcode(async function (code) {
      const extraParams = self.getVerifyGraphicParams(true)
      const riskVerifyParams = self.getRiskVerifyData()
      const tdVerifyHeaderParams = await self.getTdVerifyData()
      const ip = await common.getIP()
      common.invokeAPI(
        `${getApp().globalData.domain}api/passport/wx/mp/${
          self.data.loadGraphicPlugin
            ? 'loginByEncrypt_Encrypt_Slide_Risk'
            : 'loginByEncrypt_Encrypt_Risk'
        }`,
        {
          authCode: self.data.wxOpenCode,
          businessSourceData: self.data.params.businessSourceData,
          businessSourceId: self.data.params.businessSourceID,
          code: param.Code || '',
          encryptedData: param.EncryptedData || '',
          iv: param.Iv || '',
          mallId: getApp().globalData.mallId,
          mpAppId: getApp().globalData.appId,
          mpAuthCode: code,
          lightUid: common.getCookie('_light_uid'),
          scene: 1,
          ip,
          ...extraParams,
          ...riskVerifyParams,
        },
        {
          ...tdVerifyHeaderParams,
          successCallback: async function (res) {
            common.setUserCookie(res)
            await self.acceptCurrentAgreement({
              detail: self.data.acceptAgreementData,
            })
            self.getMallCardForMember(res.d.userId, self.data.redirectUrl)
            self.resetRiskVerifyData() // 重置风控提交参数
            // 加上500ms延迟，防止接口未请求完成，再次点击触发二次请求
            setTimeout(() => {
              self.setData({
                disabled: '',
              })
            }, 500)
          },
          errorCallback: function (res) {
            self.resetRiskVerifyData() // 重置风控提交参数
            if (res.m === -1) {
              self.setData({
                disabled: '',
              })
              self.fnBlackList(res)
            } else {
              if (res.m === 353 || res.m === 354) {
                // 触发风控验证
                self.triggerRiskVerify({
                  success: () => {
                    self.setData({
                      disabled: 'disabled',
                    })
                    common.getcode(code => {
                      param.Code = code
                      self.authLogin(param)
                    })
                  },
                  fail: () => {
                    self.setData({
                      disabled: '',
                    })
                  },
                })
              } else if (res.m > 40000) {
                common.showToast('登录失败，请稍后重试')
                setTimeout(() => {
                  self.setData({
                    disabled: '',
                  })
                  common.goRoutePage(self.getOpenUrl(), 'redirectTo', true)
                }, 1200)
              } else {
                self.setData({
                  disabled: '',
                })
                common.showToast(res.e)
              }
            }
          },
          completeCallback: function () {
            self.setData({
              isConfirmAgreement: false,
            })
          },
        }
      )
    })
  },
  cancelFrozenModal () {
    if (!this.data.frozenModalVisible) return
    this.setData({ frozenModalVisible: false })
    common.goRoutePage(
      this.data.redirectUrl || getApp().globalData.homePageUrl,
      'reLaunch'
    )
  },
  confirmFrozenModal () {
    if (!this.data.frozenModalVisible) return
    this.setData({ frozenModalVisible: false })
    const { domain, mallId } = getApp().globalData
    common.goRoutePage(
      `${domain}a/user/${mallId}/obc?${this._formatParams()}`,
      'redirectTo'
    )
  },
  stopModalScroll () {
    // catch:touchmove 阻止弹窗遮罩下的页面滚动
  },
  // 短信登录
  smsLogin: async function () {
    const self = this
    if (this.data.smsLoading) return
    this.setData({
      smsLoading: true,
    })
    const riskVerifyParams = self.getRiskVerifyData()
    const tdVerifyHeaderParams = await self.getTdVerifyData()
    const ip = await common.getIP()
    common.getcode(function (code) {
      common.invokeAPI(
        `${
          getApp().globalData.domain
        }api/passport/wx/mp/loginByMobile_Encrypt_Risk`,
        {
          authCode: self.data.wxOpenCode,
          countryCode: self.data.selAreaCode,
          lightUid: common.getCookie('_light_uid'),
          mobile: self.data.internationalMobile,
          smsType: 1, //短信验证码类型
          smsCode: self.data.mobileVcode,
          businessSourceData: self.data.params.businessSourceData,
          businessSourceId: self.data.params.businessSourceID,
          mallId: getApp().globalData.mallId,
          mpAppId: getApp().globalData.appId,
          mpAuthCode: code,
          ip,
          ...riskVerifyParams,
        },
        {
          ...tdVerifyHeaderParams,
          successCallback: async function (res) {
            common.setUserCookie(res)
            await self.acceptCurrentAgreement({
              detail: self.data.acceptAgreementData,
            })
            self.getMallCardForMember(res.d.userId, self.data.redirectUrl)
            self.resetRiskVerifyData() // 重置风控提交参数
            // 加上500ms延迟，防止接口未请求完成，再次点击触发二次请求
            setTimeout(() => {
              self.setData({
                smsLoading: false,
              })
            }, 500)
          },
          errorCallback: function (res) {
            self.resetRiskVerifyData() // 重置风控提交参数
            if (res.m === -1) {
              self.setData({
                smsLoading: false,
              })
              self.fnBlackList(res, false)
            } else {
              if (res.m === 353 || res.m === 354) {
                // 触发风控验证
                self.triggerRiskVerify({
                  success: () => {
                    self.setData(
                      {
                        smsLoading: false,
                      },
                      () => {
                        self.smsLogin()
                      }
                    )
                  },
                  fail: () => {
                    self.setData({
                      smsLoading: false,
                    })
                  },
                })
              } else if (res.m > 40000) {
                common.showToast('登录失败，请稍后重试')
                setTimeout(() => {
                  common.goRoutePage(self.getOpenUrl(), 'redirectTo', true)
                }, 1000)
              } else if (res.m === 6) {
                common.showToast(res.e)
                setTimeout(() => {
                  common.goRoutePage(self.getOpenUrl(), 'redirectTo', true)
                }, 1000)
              } else {
                self.setData({
                  smsLoading: false,
                })
                if (!self.showFormError(res)) common.showToast(res.e)
              }
            }
          },
          completeCallback: function () {
            self.setData({
              disabledLoginBtn: '',
            })
          },
        }
      )
    })
  },
  // 自动登录
  autoAuth: async function ({ authCode = '', appId = '' } = {}) {
    var self = this
    const riskVerifyParams = self.getRiskVerifyData()
    const tdVerifyHeaderParams = await self.getTdVerifyData()
    const ip = await common.getIP()
    common.getcode(function (code) {
      common.invokeAPI(
        `${getApp().globalData.domain}api/passport/wx/mp/login_Risk`,
        {
          mallId: getApp().globalData.mallId,
          mpAppId: getApp().globalData.appId,
          mpAuthCode: code,
          authCode,
          appId,
          ip,
          ...riskVerifyParams,
        },
        {
          ...tdVerifyHeaderParams,
          successCallback: function (res) {
            self.resetRiskVerifyData()
            common.setUserCookie(res)
            const redirectUrl = self.data.redirectUrl
            if (!res.d.mobile) {
              wx.redirectTo({
                url: `/views/user/user/bindmobile/bindmobile?_type=identity&redirectUrl=${encodeURIComponent(
                  redirectUrl
                )}`,
              })
              return
            }
            self.getMallCardForMember(res.d.userId, redirectUrl)
          },
          errorCallback: function (res) {
            self.resetRiskVerifyData()
            if (res.m === 353 || res.m === 354) {
              // 触发风控验证
              self.triggerRiskVerify({
                success: () => {
                  self.autoAuth({ authCode, appId })
                },
                fail: () => {
                  common.goRoutePage(self.getOpenUrl(), 'redirectTo', true)
                },
              })
            } else {
              common.setUserCookie(res)
              if (res.m === 330) {
                common.showToast(res.e)
                setTimeout(function () {
                  common.goHomePage('reLaunch')
                }, 2000)
              } else {
                // 小程序自动登录，失败->去获取公众号openid
                common.goRoutePage(self.getOpenUrl(), 'redirectTo', true)
              }
            }
          },
        }
      )
    })
  },

  resetGraphicData: function () {
    this.setData({
      graphicVCodeType: 1,
      verifySlideTokenCRequest: {},
      graphicVcode: '',
      graphicVcodeImg: '',
      graphicVcodeKeyword: '',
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
      mobileVcode: '',
      formErrors: {
        mobile: '',
        mobileVcode: '',
      },
      useUserAuthorize,
      logodata: logodata_old,
      disabled: '',
      smsLoading: false,
      isOpenVerify: false,
      // 协议确认态随页面返回一并重置：否则返回入口页后 checkIsConfirmAgreement 直接通过，
      // 不再弹协议弹窗，而多协议模式下 openType 为空，快捷登录按钮会点击无反应
      isConfirmAgreement: false,
      isAutoChecked: false,
      'agreementData.isShow': false,
    })

    // 重置图形验证码数据
    this.resetGraphicData()
  },

  showloginpg: function () {
    this.setData({
      viewHidden: true,
      hidden: false,
      animatezoom: false,
      animateslide: false,
      disabledLoginBtn: 'disabled',
      useUserAuthorize: false,
      formErrors: {
        mobile: '',
        mobileVcode: '',
      },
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

    // 重置图形验证码数据
    this.resetGraphicData()
  },

  //获取填写的手机号码
  getMobile: function (e) {
    this.setData({
      mobile: e.detail.value,
      'formErrors.mobile': '',
      'formErrors.mobileVcode': '',
    })
    this.disabledLogin()
  },

  //获取填写的手机短信验证码
  getMobileVCode: function (e) {
    this.setData({
      mobileVcode: e.detail.value,
      'formErrors.mobileVcode': '',
    })
    this.disabledLogin()
  },

  disabledLogin: function () {
    var disabledLoginBtn = 'disabled'
    if (!!this.data.mobile && !!this.data.mobileVcode) {
      if (this.data.isGraphicVcode) {
        if (
          (this.data.graphicVCodeType === 1 && !!this.data.graphicVcode) ||
          (this.data.graphicVCodeType === 2 &&
            this.data.verifySlideTokenCRequest?.VerifyToken)
        ) {
          disabledLoginBtn = ''
        }
      } else {
        disabledLoginBtn = ''
      }
    }
    this.setData({
      disabledLoginBtn,
    })
  },

  // 获取图形验证码提交参数
  getVerifyGraphicParams (isPlat = false) {
    // 如果开启了图形验证码
    let extraParams = {}
    // 如果开启了平台授权登陆验证开关，不需要考虑是否开启了图形验证码校验，此处使用isPlat做区分
    const isOpen = isPlat
      ? this.data.isRegVerifiCodePlat
      : this.data.isGraphicVcode
    if (isOpen) {
      if (this.data.graphicVCodeType === 1) {
        // 自研
        extraParams = {
          GraphicVCodeType: this.data.graphicVCodeType,
          GraphicType: 2,
          Keyword: this.data.graphicVcodeKeyword,
          GraphicVCode: this.data.graphicVcode,
        }
      } else if (this.data.graphicVCodeType === 2) {
        // 京东
        extraParams = {
          GraphicVCodeType: this.data.graphicVCodeType,
          VerifySlideTokenCRequest: this.data.verifySlideTokenCRequest,
        }
      }
    }
    return extraParams
  },

  // 触发验证码插件
  triggerVerifyGraphicVcode (options) {
    if (this.data.isOpenVerify) return
    this.data.isOpenVerify = true
    this.selectComponent('#mcJdCode')?.init({
      mobileScene: 1,
      versionScene: 'register',
      success: e => {
        const { type, data } = e
        if (type === 'success') {
          const { version, detail, loadPlugin } = data
          if (version === 1) {
            this.setData({
              loadGraphicPlugin: loadPlugin,
              graphicVCodeType: version,
              graphicVcode: detail.graphicVcode,
              graphicVcodeKeyword: detail.graphicVcodeKeyword,
              verifySlideTokenCRequest: {},
            })
          } else if (version === 2) {
            this.setData({
              loadGraphicPlugin: loadPlugin,
              graphicVCodeType: version,
              verifySlideTokenCRequest: detail,
            })
          }
          typeof options.success === 'function' && options.success()
        } else if (type === 'fail') {
          typeof options.fail === 'function' && options.fail()
        }
        this.disabledLogin()
        this.data.isOpenVerify = false
      },
    })
  },

  showFormError (res, fallbackField = '') {
    const message = res?.e
    if (!message) return false
    if (/图形验证码|图片验证码|graphic|captcha/i.test(message)) {
      return !!this.selectComponent('#mcJdCode')?.showGraphicError(message)
    }
    let field = fallbackField
    if (/短信|验证码|校验码|sms|verification\s*code/i.test(message)) {
      field = 'mobileVcode'
    } else if (/手机号|手机号码|mobile|phone/i.test(message)) {
      field = 'mobile'
    }
    if (!field) return false
    this.setData({ [`formErrors.${field}`]: message })
    return true
  },

  sendMessage: function () {
    // 如果开启了图形验证码
    const extraParams = this.getVerifyGraphicParams()

    const paramD = {
      MallID: getApp().globalData.mallId,
      Mobile: this.data.internationalMobile,
      SMSType: 1,
      Scene: 1,
      ...extraParams,
    }
    common.invokeAPI(
      common.formatSlideRequestUrl(
        `${api.ApiRootUrl_User}User/GetCode`,
        this.data.loadGraphicPlugin
      ),
      paramD,
      {
        successCallback: res => {
          if (res.m === 1) {
            this.setData({
              'formErrors.mobile': '',
              'formErrors.mobileVcode': '',
            })
            this.countdown()
            common.showToast('验证码发送成功')
          }
        },
        errorCallback: res => {
          this.setData({
            btnVcodeDisabled: false,
          })
          if (!this.showFormError(res, 'mobileVcode')) common.showToast(res.e)
        },
      }
    )
  },

  //发送（获取）短信验证码
  getVcode: function () {
    var int_mobile = common.getInternationalMobile(
      this.data.selAreaCode,
      this.data.mobile
    )
    if (this.data.btnVcodeDisabled === 'disabled') {
      return
    }
    this.setData({
      btnVcodeDisabled: 'disabled',
    })

    if (!int_mobile || !common.isMobile(int_mobile)) {
      this.setData({
        btnVcodeDisabled: false,
        'formErrors.mobile': '请输入正确的手机号',
      })
      return false
    }
    this.setData({
      internationalMobile: int_mobile,
      'formErrors.mobile': '',
      'formErrors.mobileVcode': '',
    })

    // 如果开启了图形验证码校验
    if (this.data.isGraphicVcode) {
      this.triggerVerifyGraphicVcode({
        success: () => {
          this.sendMessage()
        },
      })
      this.setData({
        btnVcodeDisabled: false,
      })
    } else {
      this.sendMessage()
    }
  },

  countdown: function () {
    var self = this

    var n = this.data.countnum
    //开始倒计时时记录当前时间和倒计时结束时间
    const currentTime = Date.now()
    const targetTime = n * 1000 + currentTime
    wx.setStorageSync('currentTime', currentTime)
    wx.setStorageSync('targetTime', targetTime)

    self.data.t_countdown = setInterval(function () {
      if (n == 0) {
        clearInterval(self.data.t_countdown)
        n = self.data.countnum
        self.setData({
          btnVcodeText: '获取验证码',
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

  checkForm: function () {
    var self = this
    if (self.data.smsLoading) {
      return false
    }
    var mobile = common.getInternationalMobile(
      self.data.selAreaCode,
      self.data.mobile
    )
    var mobileCode = self.data.mobileVcode
    var formErrors = {
      mobile: '',
      mobileVcode: '',
    }
    if (!mobile || !common.isMobile(mobile)) {
      formErrors.mobile = '请输入正确的手机号'
    }
    if (!mobileCode) {
      formErrors.mobileVcode = '请输入正确的短信验证码'
    }
    self.setData({
      formErrors,
    })
    if (formErrors.mobile || formErrors.mobileVcode) {
      return false
    }
    self.setData({
      internationalMobile: mobile,
    })
    if (self.data.disabledLoginBtn === 'disabled') {
      return false
    }
    if (!this.checkIsConfirmAgreement()) {
      return false
    }
    self.setData({
      disabledLoginBtn: 'disabled',
    })
    self.smsLogin()
  },

  /**
   * 获取商场信息（商场名称、Logo等）
   */
  getMall: function () {
    var that = this
    const mid = getApp().globalData.mallId
    common.invokeAPI(
      api.LiteAppGetMall,
      {
        ID: mid,
      },
      {
        successCallback: function (res) {
          that.setData({
            mallName: !common.isNullOrEmpty(res.d.Name)
              ? res.d.Name
              : that.data.mallName,
            mallLogo: !common.isNullOrEmpty(res.d.Logo)
              ? common.formatImgUrl(
                res.d.Logo,
                'undefined',
                'undefined',
                1,
                100,
                '_raw'
              )
              : that.data.mallLogo,
          })
        },
        errorCallback: function () {
          const url = `${getApp().globalData.domain}v/view/offline?mid=${mid}`
          wx.reLaunch({
            url: `/pages/index/index?url=${encodeURIComponent(
              url
            )}&__direct=true`,
          })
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
          successCallback: async function (res) {
            const isRegisterOpenCard = res.d.IsRegisterOpenCard
            self.setData({
              isRegisterOpenCard,
              isGraphicVcode: res.d.IsRegVerifiCode,
              isRegVerifiCodePlat: res.d.IsRegVerifiCodePlat,
              'mallCardSetting.HavePassword': res.d.HaveAppPassword,
              'mallCardSetting.IsThirdCRM': res.d.IsThirdCRM,
              'mallCardSetting.IsOpenCard': res.d.IsThirdCRM
                ? res.d.IsOpenCard
                : true,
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
      'formErrors.mobile': '',
      'formErrors.mobileVcode': '',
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
  onReady: function () {},

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: async function () {
    // 监听从开卡页过来
    if (this.data.wxCard.isWxCardOpen) {
      this.setData({ viewHidden: false, ['wxCard.isWxCardOpen']: false })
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
    //处理倒计时进入后台时仍继续倒计时
    this.showCountdown()
  },

  // 显示倒计时
  showCountdown () {
    const storedCurrentTime = wx.getStorageSync('currentTime')
    const storedTargetTime = wx.getStorageSync('targetTime')
    //用倒计时结束时间减去当前时间
    if (storedCurrentTime && storedTargetTime) {
      const remainingTime = storedTargetTime - Date.now()
      if (remainingTime > 0) {
        // 更新倒计时显示
        let countdownNum = Math.floor(remainingTime / 1000)
        this.setData({
          countnum: countdownNum,
          btnVcodeDisabled: 'disabled',
        })
        this.countdown()
      } else {
        // 倒计时结束
        this.setData({
          btnVcodeText: '获取验证码',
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
  getMallCardForMember: function (uid, redirectUrl) {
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
        successCallback: async function (res) {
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
                'redirectTo'
              )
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
                common.goRoutePage(
                  `${getApp().globalData.domain}a/user/${
                    getApp().globalData.mallId
                  }/obc?${self._formatParams()}`,
                  'redirectTo'
                )
              }
            }
          } else {
            common.goRoutePage(redirectUrl, 'reLaunch')
          }
        },
        errorCallback: function (res) {
          if (res.m === 416) {
            common.showToast(res.e)
            setTimeout(() => {
              common.goRoutePage(redirectUrl, 'reLaunch')
            }, 2000)
            // self.setData({ frozenModalVisible: true })
          }
        },
      }
    )
  },
  //开卡 绑卡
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
      OauthID: '',
      MiniOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
    }

    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        common.setCookie(
          siteCommon.Cookie_TokenName,
          `${res.d.Token},${res.d.ProjectType}`
        )
        common.setCookie(siteCommon.Cookie_UidName, res.d.UID)
        // 动作埋点-开卡成功-携带外部渠道
        const ss = wx.getLaunchOptionsSync().query?.ss
        if (ss) {
          statistics.trackOpts.utm.sceneSource = ss
          statistics.trackOpts.user.uid = common.getUid()
          common.saAddEventArg({
            eventarg: '49de4b',
          })
        }
        // 跳过成功页，直接返回
        if (self.data.params.isGoSuccessPage == 0) {
          common.goRoutePage(self.data.redirectUrl, 'reLaunch')
          return
        }
        self.selectComponent('#mcCardResult').show({ wxCard: 0 })
      },
      errorCallback: function (res) {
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

  // 获取用户注册协议
  getAgreement () {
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
                    AgreementShowType === 0 ? '我已阅读并同意' : '',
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
                        TipsCopywritingPrefix || '我已阅读并同意',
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
                      'agreementData.userAgreementList':
                        res.d.CustomUserAgreementList,
                      openType: '',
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
                        ? ''
                        : this.getBtnType(),
                  },
                  () => {
                    this.setSingleAgreementData()
                  }
                )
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
      url: `/views/identity/agreement/agreement?type=${type}&config=${encodeURIComponent(
        JSON.stringify(config)
      )}`,
    })
  },
  // 接收协议
  acceptLoginCallBack (e) {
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
        }
      )
      this.agreementClick()
    } else {
      this.data.acceptAgreementData = e.detail
      this.setData({
        isConfirmAgreement: true,
        'agreementData.isShow': false,
      })
    }
    // open-type=getPhoneNumber 直接拉起授权，无需定义事件
    if (!this.data.useUserAuthorize) {
      // 微信会员卡模式
      if (this.data.hidden !== false) {
        this.wxLoginTap()
      } else {
        this.smsLogin()
      }
    }
  },
  // 拒绝协议
  notAcceptLoginCallBack () {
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
        }
      )
    } else {
      this.setData({
        'agreementData.isShow': false,
        isConfirmAgreement: false,
      })
    }
  },
  // 获取用户手机号
  getAcceptPhoneNumber (e) {
    this.getPhoneNumber(e.detail)
  },
  // 手动调用一次确认协议接口
  acceptCurrentAgreement (e) {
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
          successCallback: function (res) {
            resolve()
          },
          errorCallback: function (res) {
            resolve()
          },
        }
      )
    })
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
      openType: this.data.agreement.IsDefultChecked ? this.getBtnType() : '',
    })
  },
  // 展示自动勾选协议弹框
  showPopprotocol () {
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

  triggerRiskVerify (options) {
    this.selectComponent('#mcRiskPop').init({
      mobileScene: 1,
      versionScene: 'login',
      bizType: 'MEMBER',
      success: e => {
        const { type, data } = e
        if (type === 'success') {
          const { version, detail } = data
          if (version === 1) {
            // 自研-普通验证码
            this.data.riskVerifyData = {
              riskVerifyDto: {
                scene: 1,
                graphicType: 2,
                graphicVcode: detail.graphicVcode,
                keyword: detail.graphicVcodeKeyword,
              },
              ip: detail.ip,
            }
          } else if (version === 2) {
            // 京东-复杂验证码
            this.data.riskVerifyData = {
              riskVerifyDto: {
                verifySlideTokenCRequest: {
                  verifyToken: detail.verifySlideTokenCRequest.VerifyToken,
                  sessionId: detail.verifySlideTokenCRequest.SessionId,
                  appId: detail.verifySlideTokenCRequest.AppId,
                  sceneId: detail.verifySlideTokenCRequest.SceneId,
                  ip: detail.verifySlideTokenCRequest.IP,
                  clientType: detail.verifySlideTokenCRequest.ClientType,
                  userAgent: detail.verifySlideTokenCRequest.UserAgent,
                },
              },
              ip: detail.ip,
            }
          }
          typeof options.success === 'function' && options.success()
        } else {
          typeof options.fail === 'function' && options.fail()
        }
      },
    })
  },
  resetRiskVerifyData () {
    this.data.riskVerifyData = {}
  },
  getRiskVerifyData () {
    return this.data.riskVerifyData
  },
  getTdVerifyData () {
    return new Promise(async resolve => {
      const res = await tdSdk.getTdTerminalInfo(this)
      let data = {}
      if (res && Object.keys(res)?.length) {
        data = {
          header: {
            'TD-Requested-BlackBox': res.black_box,
          },
        }
      }
      resolve(data)
    })
  },

  // 黑名单
  ...blacklist,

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
    wx.removeStorageSync('currentTime')
    wx.removeStorageSync('targetTime')
  },

  // 微信会员卡提示内容
  wxCardTipClick () {
    this.setData({
      wxcardTip: true,
    })
  },
  wxCardTipCancel () {
    this.setData({
      wxcardTip: false,
    })
  },
})
