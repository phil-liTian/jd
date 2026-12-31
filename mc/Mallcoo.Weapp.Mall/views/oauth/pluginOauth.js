// pages/oauth/oauth.js
const api = require('../../utils/config/api.js')
const common = require('../../utils/common.js')
const siteCommon = require('../../utils/config/site.js')

let po_ticket

Page({
  /**
   * 页面的初始数据
   */
  data: {
    title: '',
    hidden: true,
    oauthAppID: null,
    oauthPublicKey: null,
    oauthTicket: null,
    isMember: 0, //0:用户；1：会员
    btnConfirmText: '同意授权并继续',
    btnCancelText: '我不同意授权',
    step: 1, //1：同意授权并继续；2：继续
    mallName: '商场名称',
    mallLogo: 'https://i1.mallcoo.cn/sp_mall/71wc12a7-85ff-438d-b5ff-4d9fc6b813d5.png',
    devName: '开发者名称',
    devLogo: 'https://i1.mallcoo.cn/sp_mall/66n4656d-54a9-49d7-bd9a-77f10ff1a243.png',
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {
    var po_url = decodeURIComponent(options.path)
    let po_appid = requirePlugin(options.appId).OAppID
    let po_publicKey = requirePlugin(options.appId).OPublicKey
    let po_isMember = requirePlugin(options.appId).OIsMember
    if (!!po_appid || !!po_publicKey || !!po_isMember) {
      common.setCookie('pluginOauth_appid', po_appid)
      common.setCookie('pluginOauth_publicKey', po_publicKey)
      common.setCookie('pluginOauth_isMember', po_isMember)
    }
    var self = this
    self.setData({
      oauthAppID: po_appid,
      oauthPublicKey: po_publicKey,
      isMember: po_isMember || common.getCookie('pluginOauth_isMember'),
      poUrl: po_url,
    })

    if (!common.getAuthToken()) {
      self.gotoLogin()
      return
    } else {
      self.GetMallCardForMember()
      self.getMall()
      self.isAuthorize()
    }
  },

  /**
   * 判断是否需要会员，根据uid获取会员卡，如果没有卡，则去开卡
   *
   */
  GetMallCardForMember: function() {
    var app = getApp()
    var self = this
    let uid = common.getCookie(siteCommon.Cookie_UidName)
    if (self.data.isMember == 1 && uid > 0) {
      common.invokeAPI(
        api.UserGetMallCardForMember,
        {
          MallID: getApp().globalData.mallId,
          UserID: uid,
        },
        {
          successCallback: function(res) {
            if (res.d.SyncState == 0 || res.d.SyncState == 3) {
              //!!res.d.IsRegisterOpenCard
              let urlCur = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/pluginOauth'
              var urlnew = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(urlCur)
              console.log('urlnew:' + urlnew)
              common.goRoutePage(urlnew, 'reLaunch')
              return false
            }
          },
          errorCallback: function(err) {
            console.log(err)
            common.showToast(err.e)
          },
        }
      )
    }
  },

  /**
   * 该用户是否已授权，已授权返回ticket
   */
  isAuthorize: function() {
    var app = getApp()
    console.log('=========isAuthorize========')
    let self = this
    let cookiePOTicket = common.getCookie('pluginOauth_Ticket')
    common.invokeAPI(
      api.LiteAppCheckIsUserAuthored,
      {
        //Oauth/CheckIsUserAuthored
        MallID: app.globalData.mallId,
        AppID: common.getCookie('pluginOauth_appid'),
        PublicKey: common.getCookie('pluginOauth_publicKey'),
      },
      {
        successCallback: function(res) {
          let oauth_Ticket = res.d.Ticket
          po_ticket = oauth_Ticket
          self.setData({
            oauthTicket: oauth_Ticket,
            devName: !!res.d.DevName ? res.d.DevName : self.data.mallName,
            devLogo: !!res.d.DevLogo ? common.formatImgUrl(res.d.DevLogo) : self.data.mallLogo,
          })
          if (!oauth_Ticket) {
            self.setData({
              title: '信息授权',
              hidden: false,
            })
          }
          if (!!oauth_Ticket) {
            self.backThirdMiniProgram()
          }
        },
        errorCallback: function(res) {
          self.setData({
            title: '信息授权',
          })
        },
      }
    )
  },

  /**
   * 同意授权
   */
  oauthConfirm: function() {
    var self = this
    if (!!self.data.oauthTicket) {
      self.backThirdMiniProgram()
    } else {
      common.invokeAPI(
        api.LiteAppOAuthGetTicket,
        {
          //OAuth/GetTicket
          MallID: getApp().globalData.mallId,
          AppID: common.getCookie('pluginOauth_appid'),
          PublicKey: common.getCookie('pluginOauth_publicKey'),
        },
        {
          successCallback: function(res) {
            let oauth_Ticket = res.d.Ticket
            po_ticket = oauth_Ticket
            common.setCookie('pluginOauth_Ticket', oauth_Ticket)
            self.setData({
              oauthTicket: oauth_Ticket,
              btnConfirmText: '继续',
              btnCancelText: '',
              step: 2,
            })
            // setTimeout(function(){
            //   console.log('setTimeout')
            //   self.backThirdMiniProgram();
            // },1500);
            common.showToast('您已授权完成')
          },
          errorCallback: function(err) {
            common.showToast(err.e)
          },
        }
      )
    }
  },

  /**
   * 返回上一个小程序
   */
  backThirdMiniProgram: function() {
    let self = this
    wx.redirectTo({
      url: self.data.poUrl + '?po_ticket=' + po_ticket,
    })
  },

  /**
   * 不同意授权
   */
  oauthCancel: function() {
    if (getCurrentPages().length <= 1) {
      wx.navigateTo({
        url: getApp().globalData.goRoutePage,
      })
      return
    }
    wx.navigateBack({ delta: 1 })
  },

  gotoLogin: function() {
    let url = decodeURIComponent(this.options.pageUrl)
    console.log(url)
    common.goAuthPage(url)
  },

  /**
   * 获取商场信息
   */
  getMall: function() {
    var self = this
    common.invokeAPI(
      api.LiteAppGetMall,
      {
        ID: getApp().globalData.mallId,
      },
      {
        successCallback: function(res) {
          self.setData({
            mallName: !!res.d.Name ? res.d.Name : self.data.mallName,
            mallLogo: !!res.d.Logo ? common.formatImgUrl(res.d.Logo) : self.data.mallLogo,
          })
        },
        errorCallback: function(err) {
          console.log(err)
          wx.showLoading({
            title: err.e,
          })
        },
      }
    )
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {},

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function() {},

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function() {},

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function() {},

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function() {},

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function() {},

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function() {},
})

module.exports = {
  userinfo() {
    return {
      po_ticket: po_ticket,
    }
  },
}
