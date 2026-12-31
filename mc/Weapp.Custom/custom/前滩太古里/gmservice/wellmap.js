import gmstools from './gmstools.js';
const common = require('../utils/common.js')
const siteCommon = require('../utils/config/site.js')
var app = getApp(); //取得全局App实例

Page({
  uid: '',
  mobile: '',
  data: {
    window_w: 360,
  },

  onLoad: function (options) {
    var that = this;
    this.sysinfo = wx.getSystemInfoSync();
    this.setData({
      window_w: this.sysinfo.windowWidth,
      window_h: this.sysinfo.windowHeight
    });
    var mobile=common.getCookie(siteCommon.Cookie_Mobile);
    if (options.hasOwnProperty('uid')) {
      this.uid = options.uid;
    }
    this.mobile=mobile;
    // if (options.hasOwnProperty('mobile')) {
    //   this.mobile = options.mobile;
    // }
    if (this.uid.length < 5 && this.mobile.length < 5) {
      wx.showToast({
        title: '参数获取失败，请重新登录',
        icon: 'none'
      });
    }

    wx.setBackgroundColor({
      backgroundColor: '#ffffff', // 窗口的背景色为白色
    });

    gmstools.init(app, {
      success(res) {
        wx.hideLoading();
        console.log('GMS inited.');
        that.checkUserinfo();
      },
      fail(res) {
        gmstools.showMessage(res.msg, '');
      }
    });

  },

  onReady: function () {
    this.videoContext = wx.createVideoContext('myVideo');
    this.videoContext.play();
  },

  onShow: function () {

  },

  checkUserinfo() {
    var that = this;
    gmstools.getUserinfo({
      success(res) {
        //判定是否已经绑定用户手机号码，如果没有则设置。
        //格式: mobile=xxxxxxxx
        if (res.user.mobile.length == 0) {
          gmstools.setUID('mobile=' + that.mobile, {
            success(res) {
              wx.setStorageSync('wellmap_mobile', res.user.mobile);
              that.redirectToHome();
            },
            fail(res) {
              gmstools.showMessage(res.msg, '');
            }
          });
        } else {
          wx.setStorageSync('wellmap_mobile', res.user.mobile);
          that.redirectToHome();
        }
      },
      fail(res) {
        gmstools.showMessage(res.msg, '');
      }
    });
  },

  redirectToHome() {
    setTimeout(function () {
      wx.redirectTo({
        url: app.globalData.gmsroot + "scene/home"
      });
    }, 4000);
  }
})