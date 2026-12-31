
const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()
const siteCommon = require('../../utils/config/site.js')
Page(master.build({
  data: {
    navigationBarHeight: app.globalData.statusBarHeight + 44,
    joinUrl: '',
    state: 0,// 1:未授权，2：已授权，3：已取消授权
    wxMchId: '',
    mobile: '',
  },
  // 获取开通状态
  getPayAuth () {
    const _this = this
    const postData = {
      MallID: getApp().globalData.mallId,
      OffLinePayChannel: 2,
      ChannelUserId: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
      AppId: getApp().globalData.appId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/pay/OfflineAccount/QueryUserAuthStatus`, postData, {
      successCallback: function (res) {
        console.log(res)
        if(res.m === 1 && res.d) {
          const { AuthorizeState } = res.d
          _this.setData({
            state: AuthorizeState === 2 ? 2 : 1,
            mobile: common.getCookie(siteCommon.Cookie_Mobile),
          })
        }else {
          common.showToast(res.e)
        }
      },
      errorCallback: function (res) {
        common.showToast(res.e)
      },
    })
  },
  // 获取微信商圈商户号
  getWxMchInfo: function (_successCallback, _errorCallback) {
    var self = this
    var url = `${getApp().globalData.domain}api/pay/mppay/GetWxMchInfo`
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

  // 同意微信商圈插件能力
  applyWxBusinessCircle: function () {
    var self = this
    // 判断用户是否登录，如果非登录就跳转登录
    const PluginName = 'businessCirclePlugin'
    let wxminiOpenid = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
    if (!common.isLogin() || !wxminiOpenid) {
      // 跳转登录页面
      common.goAuthPage(this.pageUrl)
      return
    }

    // 判断用户是否会员，如果非会员就跳转开卡流程
    this.checkUserMallCard(function (res) {
      // 已经开卡
      self.signOfflineUserAuth(async function (res) {
        try {
          var myPluginInterface = await requirePlugin.async(PluginName)
          await myPluginInterface.getLocation(wxminiOpenid)
          let openUrl = `plugin://${PluginName}/index?openid=${wxminiOpenid}&mch_id=${self.data.wxMchId}`
          wx.navigateTo({
            url: openUrl,
          })
        } catch (e) {
          console.error('微信商圈授权初始化失败', e)
        }
      }, function (res) {
        common.showToast(common.errMsg(res.e))
      })
    }, function (res) {
      // 如果没有会员卡的话，就跳转到开卡页面
      if (res.m == 403) {
        self.gotoOBC(self.pageUrl)
      } else {
        common.showToast(common.errMsg(res.e))
      }
    })
  },
  gotoOBC: function (message) {
    let self = this
    let pageUrl = self.pageUrl
    var url = `${self.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(pageUrl)}`
    common.goRoutePage(url, 'reLaunch')
  },

  checkUserMallCard: function (_successCallback, _errorCallback) {
    let getMallCardInfoUrl = `${getApp().globalData.domain}api/user/user/GetMallCardInfo`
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
    let apiUrl = `${getApp().globalData.domain}api/pay/OfflineAccount/SignOfflineUserAuth`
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
  // 检查版本号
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
  initHanlde () {
    const pluginVersion = '1.9.6'
    const version = wx.getSystemInfoSync().SDKVersion
    if (this.compareVersion(version, pluginVersion) >= 0) {
      // 获取商圈商户号
      this.getWxMchInfo(function () {
        // 执行内部代码
        this.applyWxBusinessCircle()
      }, function () {
        wx.showModal({
          title: '提示',
          content: '未配置商圈商户号',
          confirmText: '确认',
          complete: function (res) {
            //
          },
        })
      })
    } else {
      // 如果希望用户在最新版本的客户端上体验您的小程序，可以这样子提示
      wx.showModal({
        title: '提示',
        content: '当前微信版本过低，无法使用该功能，请升级到最新微信版本后重试。',
        complete: function () {
          common.goHomePage() // 跳转首页
        },
      })
    }
  },

  onLoad: function (options) {
    this.setData({
      joinUrl: `${app.globalData.domain}a/home/${app.globalData.mallId}/general/wxBusinessCircle`,
    })
    this.getPayAuth()
  },
  onShow: function (options) {
    this.setData({
      joinUrl: `${app.globalData.domain}a/home/${app.globalData.mallId}/general/wxBusinessCircle`,
    })
    this.getPayAuth()
  },
}))
