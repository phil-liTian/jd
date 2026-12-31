const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const siteCommon = require('../../../utils/config/site.js')
const basicData = require('../../../utils/app/basicData.js')
Page(master.build({
  data: {
    wxMchId: 0,
    backPage: false,
    authScene: '',
    transactionId: '',
  },
  onLoad: function (options) {
    this.setData({ jifen: getApp().globalData.jifen })
    if (options['auth_scene']) {
      this.data.authScene = options['auth_scene']
    }
    if (options['transaction_id']) {
      this.data.transactionId = options['transaction_id']
    }
    if (options.mchid) {
      this.data.wxMchId = options.mchid
    }
    const pluginVersion = '1.9.6'
    const version = wx.getSystemInfoSync().SDKVersion
    if (this.compareVersion(version, pluginVersion) >= 0) {
      //获取商圈商户号
      this.getWxMchInfo(function () {
        //执行内部代码
        this.applyWxBusinessCircle()
      }, function () {
        wx.showModal({
          title: '提示',
          content: '未配置商圈商户号',
          confirmText: '确认',
          complete: function (res) {
            if (getCurrentPages().length > 1) {
              wx.navigateBack()
              return false
            } else {
              common.goHomePage()
            }
          },
        })
      })
    } else {
      // 如果希望用户在最新版本的客户端上体验您的小程序，可以这样子提示
      wx.showModal({
        title: '提示',
        content: '当前微信版本过低，无法使用该功能，请升级到最新微信版本后重试。',
        complete: function () {
          common.goHomePage() //跳转首页
        },
      })
    }
  },

  //获取微信商圈商户号
  getWxMchInfo: function (_successCallback, _errorCallback) {
    var self = this
    if (self.data.wxMchId) {
      _successCallback.call(self)
      return
    }
    var url = `${getApp().globalData.domain}api/businesscircle/mppay/GetWxMchInfo`
    var data = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(url, data, {
      successCallback: function (res) {
        self.data.wxMchId = res.d.MchId
        _successCallback.call(self)
        return false
      },
      errorCallback: function () {
        _errorCallback.call(self)
      },
    })
  },

  //同意微信商圈插件能力
  applyWxBusinessCircle: async function () {
    var self = this
    //判断用户是否登录，如果非登录就跳转登录
    const PluginName = 'businessCirclePlugin'
    //已登录直接读 openid，未登录由登录流程补齐
    let wxminiOpenid = await basicData.getMiniOpenIdSync()
    if (!common.isLogin() || !wxminiOpenid) {
      //跳转登录页面
      common.goAuthPage(this?.pageUrl)
      return
    }

    //判断用户是否会员，如果非会员就跳转开卡流程
    this.checkUserMallCard(function (res) {
      //已经开卡，先查授权状态：已授权直接拉插件(插件内部按授权态展示补录视图)，未授权才走签到授权
      self.queryUserAuthStatus(function (isAuthorized) {
        if (isAuthorized) {
          self.openBusinessCirclePlugin(wxminiOpenid, 1)
          return
        }
        self.signOfflineUserAuth(function () {
          //查询微信会员卡开通状态
          self.getOpenCardStatus(function (cardRes) {
            const memberStatus = cardRes.d.IsISVMemberNormal ? 1 : 0
            self.openBusinessCirclePlugin(wxminiOpenid, memberStatus)
          }, function (res) {
            common.showToast(common.errMsg(res.e))
          })
        }, function (res) {
          common.showToast(common.errMsg(res.e))
        })
      })
    }, function (res) {
      //如果没有会员卡的话，就跳转到开卡页面
      if (res.m == 403) {
        self.gotoOBC(self?.pageUrl)
      } else {
        common.showToast(common.errMsg(res.e))
      }
    })
  },
  // 拉起商圈插件页面(插件按 openid 识别授权态，已授权展示补录视图)
  openBusinessCirclePlugin: async function (wxminiOpenid, memberStatus) {
    var self = this
    let myPluginInterface
    //插件声明在 views/general 分包，需用 requirePlugin.async 等待注册完成，否则会报 has not registered
    try {
      myPluginInterface = await requirePlugin.async('businessCirclePlugin')
    } catch (e) {
      common.showToast('插件加载失败，请重试')
      return
    }
    try {
      await myPluginInterface.getLocation(wxminiOpenid)
      let openUrl = `plugin://businessCirclePlugin/index?openid=${wxminiOpenid}&mch_id=${self.data.wxMchId}&member_status=${memberStatus}`
      if (self.data.authScene) {
        openUrl += `&auth_scene=${self.data.authScene}`
      }
      if (self.data.transactionId) {
        openUrl += `&transaction_id=${self.data.transactionId}`
      }
      wx.navigateTo({
        url: openUrl,
        success: function () {
          self.setData({backPage: true})
        },
      })
    } catch (e) {
      console.error('微信商圈定位失败', e)
    }
  },
  // 查询是否已开通支付即积分
  queryUserAuthStatus: function (_successCallback) {
    var self = this
    common.invokeAPI(`${getApp().globalData.domain}api/businesscircle/OfflineAccount/QueryUserAuthStatus`, {
      MallId: getApp().globalData.mallId,
      AppID: getApp().globalData.appId,
      ChannelUserId: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
      OffLinePayChannel: 2,
    }, {
      successCallback: function (res) {
        _successCallback.call(self, !!(res && res.m === 1 && res.d && res.d.AuthorizeState === 2))
      },
      errorCallback: function () {
        //查询失败按未授权处理，走原开通流程
        _successCallback.call(self, false)
      },
    })
  },
  gotoOBC: function (message) {
    let self = this
    let pageUrl = self?.pageUrl
    var url = `${self?.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(pageUrl)}`
    common.goRoutePage(url, 'reLaunch')
  },

  checkUserMallCard: function (_successCallback, _errorCallback) {
    let getMallCardInfoUrl = `${api.ApiRootUrl_User}user/GetMallCardInfo`
    let getMallCardInfoData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(getMallCardInfoUrl, getMallCardInfoData, {
      successCallback: function (res) {
        _successCallback(res)
      },
      errorCallback: function (res) {
        _errorCallback(res)
      },
    })
  },

  signOfflineUserAuth: function (_successCallback, _errorCallback) {
    let apiUrl = `${api.ApiRootUrl_Businesscircle}OfflineAccount/SignOfflineUserAuth`
    let postData = {
      MallID: getApp().globalData.mallId,
      OffLinePayChannel: 2,
      OpenId: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
      AppId: getApp().globalData.appId,
    }
    common.invokeAPI(apiUrl, postData, {
      successCallback: function (res) {
        _successCallback(res)
      },
      errorCallback: function (res) {
        _errorCallback(res)
      },
    })
  },
  getOpenCardStatus: function (_successCallback, _errorCallback) {
    let apiUrl = `${getApp().globalData.domain}api/user/WeixinMember/GetOpenCardStatus`
    let postData = {
      MallId: getApp().globalData.mallId,
      OpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
      UID: common.getUid(),
      Mobile: common.getCookie(siteCommon.Cookie_Mobile),
    }
    common.invokeAPI(apiUrl, postData, {
      successCallback: function (res) {
        if(res.m == 1 && res.d) {
          _successCallback(res)
        }else {
          _errorCallback(res)
        }
      },
      errorCallback: function (res) {
        _errorCallback(res)
      },
    })
  },
  //检查版本号
  compareVersion: function (v1, v2) {
    v1 = v1.split('.')
    v2 = v2.split('.')
    const len = Math.max(v1.length, v2.length)

    while (v1.length < len) {
      v1.push('0')
    }
    while (v2.length < len) {
      v2.push('0')
    }
    for (let i = 0; i < len; i++) {
      const num1 = parseInt(v1[i])
      const num2 = parseInt(v2[i])

      if (num1 > num2) {
        return 1
      } else if (num1 < num2) {
        return -1
      }
    }
    return 0
  },

  onShow: function () {
    var self = this
    if(this.data.backPage) {
      wx.navigateBack({
        success: function () {
          self.setData({backPage: false})
        },
        fail: function () {
          self.setData({backPage: true})
          common.goHomePage()
        },
      })
    }
  },
}))
