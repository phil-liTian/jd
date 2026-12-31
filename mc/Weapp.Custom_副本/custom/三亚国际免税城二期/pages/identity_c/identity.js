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
    navigationBarHeight: (app.globalData.statusBarHeight + 44),
    mallName: '商场名称',
    mallLogo: 'https://i1.mallcoo.cn/sp_mall/61g8y53f-5c8e-4eba-9c17-697111d25514.png',
    mallUserAgreementDiyDesc: '我已阅读并同意<a class=\"fc_default\">《用户注册协议》</a>',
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
    businessSourceID: 0,// 业务来源ID
    businessSourceData: null,// 业务来源自定义数据
    showadvice: true, // 显示广告位
    imgheight: 0,
    isDefaultUserAgreementContent: false, // 是否有用户协议内容
    isAgreementChecked: true, // 是否默认勾选
    agreementDesc: '《用户注册协议》',
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    var self = this
    var redirectUrl = options.redirectUrl || app.globalData.homePageUrl
    redirectUrl = decodeURIComponent(redirectUrl)
    var opsdata = common.addParametsForLoginAndOpencard(getCurrentPages(), redirectUrl,options)
    self.setData({
      redirectUrl: redirectUrl,
      wxToken: options._wxToken || '',
      businessSourceID: opsdata.ops_id || 0,
      businessSourceData: opsdata.ops_data || '',
    })
    self.getMall()
    self.getAgreement()
    self.getMallCardSetting()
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
      } else if (!!wxOpenID) {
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
    if (!!wxMNPOpenID) {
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
  // 获取对外接口数据
  getPageSource: function () {
    var domain = getApp().globalData.domain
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
      successCallback: function () {

      },
    })
    LiteAppCheckTokenAndLogin: `${ApiRootUrl_LiteApp}identitys/CheckTokenAndLogin`
  },

  AcceptMNPAndWXToken: function (wx_openid, wx_mnp_openid, wx_mnp_unionid) {
    var self = this
    var api = require('../../utils/config/api.js')
    var util = require('../../utils/util/util.js')
    common.invokeAPI(`${getApp().globalData.domain}/a/liteapp/api/identitys/LoginV3`, {
      MallID: getApp().globalData.mallId,
      WeChatOpenID: wx_openid,
      WeChatMiniProgramOpenID: wx_mnp_openid,
      BusinessSourceID: self.data.businessSourceID,
      BusinessSourceData: self.data.businessSourceData,
    }, {
        successCallback: function (res) {
          var uid = res.d.UID
          common.setCookie(siteCommon.Cookie_TokenName, `${res.d.Token},${res.d.ProjectType}`)
          common.setCookie(siteCommon.Cookie_UidName, uid)
          common.setCookie(siteCommon.Cookie_Mobile, res.d.Mobile || '')
          var redirectUrl = self.data.redirectUrl
          self.getMallCardForMember(uid)
          common.goRoutePage(redirectUrl, 'reLaunch')
        },
        errorCallback: function (res) {
          self.setData({
            viewHidden: true,
          })
        },
      })
  },

  getPhoneNumber: function (e) {
    
    var that = this
    that.setData({
      disabled: 'disabled',
    })
    var pnEvent = e.detail
    if (pnEvent.errMsg.indexOf('ok') > 0) {
      if(this.data.isDefaultUserAgreementContent && !this.data.isAgreementChecked){
        common.showToast('请勾选用户协议')
        that.setData({
          disabled: false,
        })
        return
      }
      var paramD = {
        Code: that.data.code,
        AppID: app.globalData.appId,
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

        common.goRoutePage(redirectUrl, 'reLaunch')
      },
      errorCallback: function (res) {
        if (res.m == 330) {
          common.showToast(res.e)
          setTimeout(function () {
            common.goHomePage('reLaunch')
          }, 2000)
        }
        else if(res.m==334){
          self.setData({
            viewHidden:true,
          })
        } else {
          common.setCookie(siteCommon.Cookie_MiniProgramOpenIDName, res.d.WeChatMiniProgramOpenID)
          common.setCookie(siteCommon.Cookie_MiniProgramUnionIDName, res.d.WeChatMiniProgramUnionID)
          if (!!self.data.wxOpenID && res.m == 328 && !!common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)) {
            common.getLigthUID(() => {
              self.AcceptMNPAndWXToken(self.data.wxOpenID, common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName))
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
      SMSType: 1,// 短信验证码类型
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
        var redirectUrl = self.data.redirectUrl
        self.getMallCardForMember(uid)
        common.goRoutePage(redirectUrl, 'reLaunch')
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
    common.invokeAPI(`${getApp().globalData.domain}/a/liteapp/api/identitys/LoginForThirdV2`, {
      MallID: app.globalData.mallId,
      Code: code,
      AppID: app.globalData.appId,
      NotVCodeAndGraphicVCode: true,
      SNSType: 8,
    }, {
        successCallback: function (res) {
          var uid = res.d.UID
          common.setCookie(siteCommon.Cookie_TokenName, `${res.d.Token},${res.d.ProjectType}`)
          common.setCookie(siteCommon.Cookie_UidName, uid)
          common.setCookie(siteCommon.Cookie_MiniProgramOpenIDName, res.d.WeChatMiniProgramOpenID)
          common.setCookie(siteCommon.Cookie_MiniProgramUnionIDName, res.d.WeChatMiniProgramUnionID)
          common.setCookie(siteCommon.Cookie_Mobile, res.d.Mobile || '')
          self.getMallCardForMember(uid)
          common.goRoutePage(self.data.redirectUrl, 'reLaunch')
        },
        errorCallback: function (res) {
          if (res.m == 330) {
            wx.showLoading({
              title: res.e,
            })
          }else if(res.m==334){
            self.setData({
              viewHidden:true,
            })
          } else {
            var urlnew = `/pages/identity_c/identity?redirectUrl=${encodeURIComponent(self.data.redirectUrl)}`
            // if(self.data.redirectUrl){

            // }
            if(self.data.businessSourceID !=0){
              urlnew += `&_ops_id=${self.data.businessSourceID}`
            }
            if(!common.isNullOrEmpty(self.data.businessSourceData)){
              urlnew += `&_ops_data=${self.data.businessSourceData}`
            }
            var getOpenIDUrl = `${app.globalData.domain}a/user/${app.globalData.mallId}/MP/AcceptWeiXinOpenID?`
            getOpenIDUrl += `callbackUrl=${encodeURIComponent(urlnew)}`
            getOpenIDUrl += `&mng_homeUrl=${encodeURIComponent(app.globalData.goRoutePage)}` // "/views/home/index/index"
            common.goRoutePage(getOpenIDUrl, 'redirectTo', true)
          }
        },
      })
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
    if(this.data.isDefaultUserAgreementContent && !this.data.isAgreementChecked){
      common.showToast('请勾选用户协议')
      self.setData({
        disabledLogin: false,
      })
      return
    }
    common.getLigthUID(() => {
      self.login()
    })
  },

  agreementClick:function (){
    this.setData({
      isAgreementChecked: !this.data.isAgreementChecked,
    })
  },

  /**
   * 获取商场信息（商场名称、Logo等）
   */
  getMall: function () {
    var that = this
    common.invokeAPI(api.LiteAppGetMall, {
      ID: app.globalData.mallId,
    }, {
        successCallback: function (res) {
          that.setData({
            mallName: !common.isNullOrEmpty(res.d.Name) ? res.d.Name : that.data.mallName,
            mallLogo: !common.isNullOrEmpty(res.d.Logo) ? common.formatImgUrl(res.d.Logo) : that.data.mallLogo,
          })
        },
        errorCallback: function (err) {
          console.log(err)
        },
      })
  },

  /**
   * 用户注册协议
   */
  getAgreement: function () {
    var that = this
    common.invokeAPI(api.UserGetMallCardSetting, {
      MallID: app.globalData.mallId,
    }, {
        successCallback: function (res) {
          let desc = that.data.mallUserAgreementDiyDesc
          let agreementDesc = that.data.agreementDesc     
          let userAgreementVer = res.d.UserAgreementVer
          if(res.d.IsDefaultUserAgreementContent){
            if(userAgreementVer == 1){
              if (!common.isNullOrEmpty(res.d.UserAgreementName)){
                agreementDesc = `《${res.d.UserAgreementName}》`
              }
            }else if(userAgreementVer == 2){
              desc = !common.isNullOrEmpty(res.d.UserAgreementDiyDesc) ? res.d.UserAgreementDiyDesc : desc
            }
          }
          that.setData({
            isDefaultUserAgreementContent: res.d.IsDefaultUserAgreementContent,
            isGraphicVcode: res.d.IsRegVerifiCode,
            mallUserAgreementDiyDesc: desc,
            agreementDesc: agreementDesc,
            mallUserAgreementVer: res.d.UserAgreementVer,         
            isAgreementChecked: res.d.IsDefultCheckedUserAgreement,
          })
        },
      })
  },
  /**
   * 跳转至用户注册协议页
   */
  showAgreement: function () {
    var userAgreementVer = this.data.mallUserAgreementVer
    if (userAgreementVer == 1) {
      wx.navigateTo({
        url: '/views/identity/agreement/agreement',
      })
    }
  },
  /**
   * 获取商场配置
   */
  getMallCardSetting: function () {
    var self = this
    common.invokeAPI(api.UserGetMallCardSetting, { // MallCardSetting/GetForOpenCard
      MallID: app.globalData.mallId,
    }, {
        successCallback: function (res) {
          self.setData({
            isRegisterOpenCard: res.d.IsRegisterOpenCard,
          })

          self.getMallCardForMember(common.getCookie(siteCommon.Cookie_UidName))
        },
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
    common.invokeAPI(api.HomeGetMallConfig, {
      MallID: app.globalData.mallId,
    }, {
        successCallback: function (res) {
          if (!!res.d.IsInternationalMobileNumber) {
            self.setData({
              areaCode: res.d.InternationalMobileCodeList,
            })
          }
          console.log(self.data.areaCode)
        },
      })
  },


  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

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
    common.invokeAPI(api.UserGetMallCardForMember, {
      MallID: app.globalData.mallId,
      UserID: uid,
    }, {
        successCallback: function (res) {
          var redirectUrl = self.data.redirectUrl
          if (self.data.isRegisterOpenCard && (res.d.SyncState == 0 || res.d.SyncState == 3)) {
            var urlnew = `${app.globalData.domain}a/user/${app.globalData.mallId}/obc?redirectUrl=${encodeURIComponent(redirectUrl)}`
            if(self.data.businessSourceID !=0){
              urlnew += `&_ops_id=${self.data.businessSourceID}`
            }
            if(!common.isNullOrEmpty(self.data.businessSourceData)){
              urlnew += `&_ops_data=${self.data.businessSourceData}`
            }
            common.goRoutePage(urlnew, 'reLaunch')
            // wx.redirectTo({
            //   url: '/views/user/obc/index/index?redirectUrl=' + encodeURIComponent(redirectUrl),
            // })
            return false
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
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },
})