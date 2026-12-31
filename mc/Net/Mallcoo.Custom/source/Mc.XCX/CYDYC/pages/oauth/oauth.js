var http = require('../../utils/httpUtil.js')
const app = getApp();
Page({

  /**
   * 页面的初始数据
   */
  data: {
    sessionKey: ""
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    var that = this;
    var isLogin = wx.getStorageSync(app.globalData.cache_isLogin);
    if (isLogin == 1) {
      wx.redirectTo({
        url: '../emptypage/emptypage?openUrl=' + app.globalData.custom_URL + app.globalData.mallID + "/cydyc/membercenter",
      });
      return;
    }
    wx.login({
      success: res => {
        if (res.errMsg == "login:ok") {
          that.login(res.code);
        }
        else {
          wx.showToast({
            title: res.errMsg,
            icon: 'none'
          })
        }
      }
    });
  },

  getPhoneNumber: function (e) {
    if (e.detail.errMsg == 'getPhoneNumber:ok') {
      // 获取手机号码
      this.openCard(e.detail.iv, e.detail.encryptedData);
    } else {
      wx.showModal(
        {
          title: '提示',
          showCancel: false,
          content: "拒绝授权!"
        })
    }
  },
  login: function (code) {
    var that = this;

    http.POST(app.globalData.custom_API + "WeiXin/GetMiniProgramSessionKey", {
      // 参数
      params: { MallID: app.globalData.mallID, Code: code },
      // 成功回调
      success: function (res) {
        // 开卡成功或者已开卡
        if (res.m == 1) {
          that.setData({
            sessionKey: res.d
          })
        }
        else {
          wx.showToast({
            title: res.e,
            icon: 'none'
          })
        }
      },
      // 失败回调
      fail: function (res) {
        wx.showToast({
          title: res.e,
          icon: 'none'
        })
      },
    });
  },
  openCard: function (iv, data) {
    var that = this;
    var redirectUrl = app.globalData.custom_URL + app.globalData.mallID + "/cydyc/membercenter?from=open_m";
    http.POST(app.globalData.custom_API + "WeiXin/MiniProgramOpenCard", {
      // 参数
      params: { MallID: app.globalData.mallID, Iv: iv, EencryptedData: data, SessionKey: that.data.sessionKey, RedirectUrl: redirectUrl },
      // 成功回调
      success: function (res) {
        // 开卡成功或者已开卡
        if (res.m == 1) {
          wx.redirectTo({
            url: '../emptypage/emptypage?openUrl=' + encodeURIComponent(res.d),
          })
        }else{
          var tit = res.e;
          if(res.e == null){
            tit = res.d
          }
          wx.showToast({
            title: tit,
            icon: 'none'
          })
        }
      },
      // 失败回调
      fail: function (res) {
        wx.showToast({
          title: res.e,
          icon: 'none'
        })
      }
    });
  }
})