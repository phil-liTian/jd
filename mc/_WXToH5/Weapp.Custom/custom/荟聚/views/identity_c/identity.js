// views/identity/index/index.js
const master = require('../../utils/app/master.js')
const api = require('../../utils/config/api.js')
const common = require('../../utils/common.js')
const siteCommon = require('../../utils/config/site.js')
const user_global = require('../../utils/userInfo/global.js')
const {isDoubleMember} = require('../../extra/apis/user/index')
// const getInstance = require('../../extra/index.js').default
let getInstance
const mallId = getApp().globalData.mallId
if (mallId == 10553) {
  console.log('武汉荟聚')
  getInstance = require('../../extra/extraUtils/index.js').default
} else if (mallId == 10435) {
  console.log('北京荟聚')
  getInstance = require('../../extra/bjPortal/index.js').default
}
Page({
  /**
   * 页面的初始数据
   */
  data: {
    isShowPWD: false,
    viewHidden: false,
    hidden: true,
    animatezoom: true,
    animateslide: true,
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    mallName: '商场名称',
    mallLogo: 'https://i1.mallcoo.cn/sp_mall/61g8y53f-5c8e-4eba-9c17-697111d25514.png',
    logodata: {},
    logodata_old: {},
    logodata_new: {},
    mallUserAgreementDiyDesc: '我已阅读并同意<a class="fc_default">《用户注册协议》</a>',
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
    showadvice: true, // 显示广告位
    imgheight: 0,
    isDefaultUserAgreementContent: false, // 是否有用户协议内容
    isAgreementChecked: true, // 是否默认勾选
    agreementDesc: '《用户注册协议》',
    privateDesc: '',
    openType: 'getPhoneNumber',
    settings: '',
    params: {
      isGoSuccessPage: 1,
      businessSourceID: 0, // 业务来源ID
      businessSourceData: null, // 业务来源自定义数据
    },
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: async function (options) {
    console.log('标准注册页options', this.options)

    let self = this

    var redirectUrl = options.redirectUrl || getApp().globalData.homePageUrl
    redirectUrl = decodeURIComponent(redirectUrl)

    var opsdata = common.addParametsForLoginAndOpencard(getCurrentPages(), redirectUrl, options)
    console.log('redirectUrl', redirectUrl)
    let isROP = await self.getMallCardSetting()
    self.setData({
      redirectUrl: redirectUrl,
      wxToken: options._wxToken || '',
      params: {
        businessSourceID: opsdata.ops_id || 0,
        businessSourceData: opsdata.ops_data || '',
        isGoSuccessPage: options.isGoSuccessPage == 0 ? 0 : 1,
      },
      isRegisterOpenCard: isROP,
    })
    common.setCookie(siteCommon.Cookie_User_Login_BackUrl, encodeURIComponent(redirectUrl))
    self.getMall()
    self.getAgreement()
    self.getMallConfig()
    self.getPageSource()
    var token = common.getCookie(siteCommon.Cookie_TokenName)
    var wxOpenID = common.getWxOpenId()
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
        common.getcode(function (code) {
          self.getUserInfo(code)
        })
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
      common.getLigthUID(() => {
        self.loginForThird(param)
      })
    } else {
      common.getcode(function (code) {
        var param = {
          code: code,
          wxOpenID: setOpenID,
          mobile: cookieMobile,
        }
        common.getLigthUID(() => {
          self.loginForThird(param)
        })
      })
    }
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

  AcceptMNPAndWXToken: function (wx_openid, wx_mnp_openid) {
    var self = this
    var api = require('../../utils/config/api.js')
    var util = require('../../utils/util/util.js')
    common.invokeAPI(
      `${getApp().globalData.domain}/a/liteapp/api/identitys/LoginV3`,
      {
        MallID: getApp().globalData.mallId,
        WeChatOpenID: wx_openid,
        WeChatMiniProgramOpenID: wx_mnp_openid,
        BusinessSourceID: self.data.params.businessSourceID,
        BusinessSourceData: self.data.params.businessSourceData,
      },
      {
        successCallback: function (res) {
          var uid = res.d.UID
          common.setCookie(siteCommon.Cookie_TokenName, `${res.d.Token},${res.d.ProjectType}`)
          common.setCookie(siteCommon.Cookie_UidName, uid)
          common.setCookie(siteCommon.Cookie_Mobile, res.d.Mobile || '')
          self.getMallCardForMember(uid, self.data.redirectUrl)
        },
        errorCallback: function (res) {
          self.setData({
            viewHidden: true,
          })
        },
      }
    )
  },

  wxLoginTap: function () {
    if (this.data.isDefaultUserAgreementContent && !this.data.isAgreementChecked) {
      common.showToast('请勾选按钮下方协议')
      this.setData({
        disabled: false,
      })
      return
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
      // const params = {
      //   MallID: getApp().globalData.mallId,
      //   Code: that.data.code,
      //   AppID: getApp().globalData.appId,
      //   EncryptedData: pnEvent.encryptedData,
      //   Iv: pnEvent.iv,
      // }
      common.getLigthUID(() => {
        // that._getPhone(params)
        that.login(paramD)
      })
    } else {
      that.setData({
        disabled: false,
      })
    }
  },
  _authPortal (PhoneNumber, wxMNPOpenID, serviceCode) {
    console.log('注册页面认证参数', `${PhoneNumber},${serviceCode}`)
    getInstance({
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
              // wx.removeStorageSync('serviceCode')
              wx.setStorageSync('authPortal', true)
            } else {
              common.showToast(`认证失败${ret.status}`)
            }
          })
          .catch(e => {
            if (e.code === 50013) {
              common.showToast('请在设置中允许微信访问-本地网络', 'none', 4000)
            } else {
              // common.showToast(`${e.message}`, 'none', 3000)
              this.toast.showToast(`${e.message}`)
            }
          })
      })
      .catch(err => {
        // wx.removeStorageSync('serviceCode')
        // common.showToast(`${err.message}`, 'none', 3000)
        this.toast.showToast(`${err.message}`)
        console.log('注册页--认证失败', err)
      })
  },
  _getPhone (params) {
    common.invokeAPI(`${getApp().globalData.domain}api/user/Wechat/DecryptedMobile`, params, {
      successCallback: () => {},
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
        console.log('%c ===>isDoubleMember', 'font-size:20px;color:#5c5c;', res.d)
        if (!ismember) {
          const postData = {
            Mallid: getApp().globalData.mallId,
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
  loginForThird: function (param = {}) {
    var self = this
    var paramD = {
      MallID: getApp().globalData.mallId,
      Code: param.code || '',
      AppID: getApp().globalData.appId,
      OpenID: param.openID || '',
      MnpUnionID: param.mnpUnionID || '',
      WxOpenID: param.wxOpenID || '',
      NotVCodeAndGraphicVCode: true,
      SNSType: 8, // 对于service，这个参数无用
      Mobile: param.mobile || '',
    }
    common.invokeAPI(`${getApp().globalData.domain}/a/liteapp/api/identitys/LoginForThirdV2`, paramD, {
      successCallback: async function (res) {
        var uid = res.d.UID
        var redirectUrl = self.data.redirectUrl
        common.setCookie(siteCommon.Cookie_TokenName, `${res.d.Token},${res.d.ProjectType}`)
        common.setCookie(siteCommon.Cookie_UidName, uid)
        common.setCookie(siteCommon.Cookie_MiniProgramOpenIDName, res.d.WeChatMiniProgramOpenID)
        common.setCookie(siteCommon.Cookie_MiniProgramUnionIDName, res.d.WeChatMiniProgramUnionID)
        try {
          await self.openMember()
        }catch (e) {
          console.log('%c ===>openMember', 'font-size:20px;color:#5c5c;', e)
        }

        common.setCookie(siteCommon.Cookie_Mobile, res.d.Mobile || '')
        self.getMallCardForMember(uid, redirectUrl)
        // common.goRoutePage(redirectUrl, 'reLaunch')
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
          common.setCookie(siteCommon.Cookie_MiniProgramOpenIDName, res.d.WeChatMiniProgramOpenID)
          common.setCookie(siteCommon.Cookie_MiniProgramUnionIDName, res.d.WeChatMiniProgramUnionID)
          if (!!self.data.wxOpenID && res.m == 328 && !!common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)) {
            common.getLigthUID(() => {
              self.AcceptMNPAndWXToken(
                self.data.wxOpenID,
                common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
                common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName)
              )
            })
            return false
          }
        }
      },
    })
  },

  login: function (param = {}) {
    var self = this
    var wx_openid = common.getWxOpenId()
    var wx_mnp_openid = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
    let wx_mnp_unionid = common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName)
    let urlnew = `${getApp().globalData.authPageRoute}?${self._formatParams()}`
    var getOpenIDUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/MP/AcceptWeiXinOpenID?`
    getOpenIDUrl += `callbackUrl=${encodeURIComponent(urlnew)}`
    getOpenIDUrl += `&mng_homeUrl=${encodeURIComponent(getApp().globalData.goRoutePage)}` // "/views/home/index/index"
    if (!(wx_openid && wx_openid != 'null')) {
      common.goRoutePage(getOpenIDUrl, 'redirectTo', true)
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
        try {
          await self.openMember()
        }catch (e) {
          console.log('%c ===>openMember', 'font-size:20px;color:#5c5c;', e)
        }
        self.setData({
          disabled: false,
          disabledLogin: false,
        })
        const userMobile = common.getCookie(siteCommon.Cookie_Mobile)
        const serviceCode = wx.getStorageSync('serviceCode')
        if (serviceCode) {
          const wxMNPOpenID = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
          self._authPortal(userMobile, wxMNPOpenID, serviceCode)
        }
        self.getMallCardForMember(uid, self.data.redirectUrl)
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

  /**
   * 根据code获取用户的登录信息（token、uid等）
   */
  getUserInfo: function (code) {
    var self = this
    common.invokeAPI(
      `${getApp().globalData.domain}/a/liteapp/api/identitys/LoginForThirdV2`,
      {
        MallID: getApp().globalData.mallId,
        Code: code,
        AppID: getApp().globalData.appId,
        NotVCodeAndGraphicVCode: true,
        SNSType: 8, // 对于service，这个参数无用
      },
      {
        successCallback: function (res) {
          var uid = res.d.UID
          common.setCookie(siteCommon.Cookie_TokenName, `${res.d.Token},${res.d.ProjectType}`)
          common.setCookie(siteCommon.Cookie_UidName, uid)
          common.setCookie(siteCommon.Cookie_MiniProgramOpenIDName, res.d.WeChatMiniProgramOpenID)
          common.setCookie(siteCommon.Cookie_MiniProgramUnionIDName, res.d.WeChatMiniProgramUnionID)
          common.setCookie(siteCommon.Cookie_Mobile, res.d.Mobile || '')
          self.getMallCardForMember(uid, self.data.redirectUrl)
          // common.goRoutePage(self.data.redirectUrl, 'reLaunch')
        },
        errorCallback: function (res) {
          if (res.m == 330) {
            wx.showLoading({
              title: res.e,
            })
          } else if (res.m == 334) {
            self.setData({
              viewHidden: true,
            })
          } else {
            common.setCookie(siteCommon.Cookie_MiniProgramOpenIDName, res.d.WeChatMiniProgramOpenID)
            common.setCookie(siteCommon.Cookie_MiniProgramUnionIDName, res.d.WeChatMiniProgramUnionID)
            let urlnew = `${getApp().globalData.authPageRoute}?${self._formatParams()}`
            var getOpenIDUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/MP/AcceptWeiXinOpenID?`
            getOpenIDUrl += `callbackUrl=${encodeURIComponent(urlnew)}`
            getOpenIDUrl += `&mng_homeUrl=${encodeURIComponent(getApp().globalData.goRoutePage)}` // "/views/home/index/index"
            common.goRoutePage(getOpenIDUrl, 'redirectTo', true)
          }
        },
      }
    )
  },
  back: function () {
    let logodata_old = this.data.logodata_old
    this.setData({
      hidden: true,
      animatezoom: true,
      animateslide: true,
      graphicVcodeKeyword: '',
      graphicVcode: '',
      mobileVcode: '',
    })
    this.setData({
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

    if (this.data.isGraphicVcode) {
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
  getVcode: function () {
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
    if (this.data.isDefaultUserAgreementContent && !this.data.isAgreementChecked) {
      common.showToast('请勾选按钮下方协议')
      self.setData({
        disabledLogin: false,
      })
      return
    }
    common.getLigthUID(() => {
      self.login()
    })
  },

  agreementClick: function () {
    this.setData({
      isAgreementChecked: !this.data.isAgreementChecked,
    })
    this.setData({
      openType: this.data.isAgreementChecked ? 'getPhoneNumber' : '',
    })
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
   * 用户注册协议
   */
  getAgreement: function () {
    var that = this
    common.invokeAPI(
      api.UserGetMallCardSetting,
      {
        MallID: getApp().globalData.mallId,
      },
      {
        successCallback: function (res) {
          let desc = that.data.mallUserAgreementDiyDesc
          let agreementDesc = that.data.agreementDesc
          let privateDesc = ''
          let userAgreementVer = res.d.UserAgreementVer
          if (res.d.IsDefaultUserAgreementContent) {
            if (userAgreementVer == 1) {
              if (!common.isNullOrEmpty(res.d.UserAgreementName)) {
                agreementDesc = `《${res.d.UserAgreementName}》`
              }
              if (!common.isNullOrEmpty(res.d.PrivacyAgreementName)) {
                privateDesc = `《${res.d.PrivacyAgreementName}》`
              }
            } else if (userAgreementVer == 2) {
              desc = !common.isNullOrEmpty(res.d.UserAgreementDiyDesc) ? res.d.UserAgreementDiyDesc : desc
            }
          }
          that.setData({
            isDefaultUserAgreementContent: res.d.IsDefaultUserAgreementContent,
            isGraphicVcode: res.d.IsRegVerifiCode,
            mallUserAgreementDiyDesc: desc,
            agreementDesc: agreementDesc,
            privateDesc: privateDesc,
            mallUserAgreementVer: res.d.UserAgreementVer,
            isAgreementChecked: res.d.IsDefultCheckedUserAgreement,
          })
          that.setData({
            openType: that.data.isDefaultUserAgreementContent ? (that.data.isAgreementChecked ? 'getPhoneNumber' : '') : 'getPhoneNumber',
          })
        },
      }
    )
  },
  /**
   * 跳转至用户注册协议页
   */
  showAgreement: function (e) {
    var userAgreementVer = this.data.mallUserAgreementVer
    var type = e.currentTarget.dataset.type
    if (userAgreementVer == 1) {
      wx.navigateTo({
        url: `/views/identity/agreement/agreement?type=${type}`,
      })
    }
  },
  /**
   * 获取商场配置
   */
  getMallCardSetting: async function () {
    var self = this
    new Promise(function (resolve) {
      common.invokeAPI(
        api.UserGetMallCardSetting, // MallCardSetting/GetForOpenCard
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function (res) {
            self.setData({
              isRegisterOpenCard: res.d.IsRegisterOpenCard,
            })
            resolve(res.d.IsRegisterOpenCard)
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
        MallID: getApp().globalData.mallId,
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
  onReady: function () {
    this.toast = this.selectComponent('#toast')
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function (options) {
    console.log('show page')
    if (options && options._wxOpenID) {
      // 如有openid，则调用login，生成用户
      // wx.getStorageSync('_wx_openid', options._wxOpenID);
    }
    this.getPhoneCode()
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
        successCallback: function (res) {
          if (self.data.isRegisterOpenCard && (res.d.SyncState == 0 || res.d.SyncState == 3)) {
            // let urlnew = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?${self._formatParams()}`
            // common.goRoutePage(urlnew, 'reLaunch')
            self.bindCardFieldsList()
            return false
          } else {
            common.goRoutePage(redirectUrl, 'reLaunch')
          }
        },
      }
    )
  },

  /**
   * 判断是否有开卡字段，如果有跳开卡页面、如果没有直接调开卡接口。
   */
  bindCardFieldsList: function () {
    let self = this
    let redUrl = self.data.redirectUrl
    common.invokeAPI(
      api.UserGetMallCardSetting,
      { MallID: getApp().globalData.mallId },
      {
        successCallback: function (res) {
          if (res.d.IsBindCard) {
            wx.redirectTo({
              url: `/views/user/obc/index/index?_type=bindCard&${self._formatParams()}`,
            })
            return false
          }
          let openCardList = res.d.RequiredFieldsList
          // 如果开卡字段为空，则直接走下一步流程
          if (openCardList) {
            let hasPwd = res.d.HaveAppPassword
            self.setData({
              isShowPWD: hasPwd,
            })
            if (openCardList.length == 0) {
              self.checkMallCard()
            } else if (openCardList.length > 0) {
              let obcUrl =
                `${getApp().globalData.domain 
                }a/user/${ 
                getApp().globalData.mallId 
                }/obc?redirectUrl=${ 
                encodeURIComponent(redUrl) 
                }&${self._formatParams()}`
              common.goRoutePage(obcUrl, 'reLaunch')
            }
          } else {
            common.goRoutePage(redUrl, 'reLaunch')
          }
        },
      }
    )
  },

  // 注册即开卡，验证卡信息
  checkMallCard: function () {
    var self = this
    // 判断是否是绑卡字段
    if (self.data.haveBindCardFieldsList) {
      let paramD = {
        MallID: getApp().globalData.mallId,
        Mobile: self.data.mobile,
        BindSearchType: 1,
      }
      common.invokeAPI(api.UserGetThirdCardList, paramD, {
        successCallback: function (res) {
          var cardList = res.d.ThirdCardList
          self.setData({
            disabled: false,
          })
          if (res.d.OVList && cardList) {
            wx.navigateTo({
              url: `/views/user/obc/index/index?${self._formatParams()}`,
            })
            return false
          } else {
            self.setData({
              haveBindCardFieldsList: false,
            })
            self.bindCardFieldsList()
            self.setData({
              disabled: false,
            })
            return false
          }
        },
      })
    } else {
      var settings = self.data.settings
      if (!common.isNullOrEmpty(settings) && !settings) {
        return false
      }

      var url = api.UserCheckMallCard

      var postData = {
        MallID: getApp().globalData.mallId,
        Mobile: self.data.mobile,
        mcSetting: settings,
      }
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          // 如果需要设置密码
          console.log(`isShowPWD = ${self.data.isShowPWD}`)
          console.log(`!!isShowPWD = ${!!self.data.isShowPWD}`)
          if (self.data.isShowPWD) {
            self.setData({
              disabled: false,
            })
            common.setCookie(siteCommon.Cookie_User_OBC_Settings, settings)
            wx.redirectTo({
              url: `/views/user/obc/password/password?${self._formatParams()}`,
            })
            return false
          } else {
            console.log('self.openOrBindCard(settings) ')
            self.openOrBindCard(settings)
          }
        },
        errorCallback: function (res) {
          self.setData({
            disabled: false,
          })
          common.showToast(res.e)
        },
      })
    }
  },

  // 开卡 绑卡
  openOrBindCard: function (settings) {
    var self = this
    var url = api.UserOpenOrBindCard
    var postData = {
      MallID: getApp().globalData.mallId,
      Mobile: common.getCookie(siteCommon.Cookie_Mobile),
      mcSetting: settings,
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

    console.log('postData', postData)
    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        common.setCookie(siteCommon.Cookie_TokenName, `${res.d.Token},${res.d.ProjectType}`)
        common.setCookie(siteCommon.Cookie_UidName, res.d.UID)
        user_global.setStepList(siteCommon.Cookie_User_OBC_Steps, 'openorbindcard')
        self.setData({
          disabled: false,
        })
        // 跳过成功页，直接返回
        if (self.data.params.isGoSuccessPage == 0) {
          common.goRoutePage(self.data.redirectUrl, 'reLaunch')
          return
        }
        let gotoUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/success`
        common.goRoutePage(gotoUrl)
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
