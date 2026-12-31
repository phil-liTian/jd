// pages/gms/campaign/view.js
import gmstools from '../gmstools.js';
var app = getApp(); //取得全局App实例

Page({
  tag: 'c-yvdgqu7831pahsifej',
  data: {
    window_w: 360,
  },
  onLoad: function (options) {
    var that = this;
    this.sysinfo = wx.getSystemInfoSync();
    this.setData({
      window_w: this.sysinfo.windowWidth
    });
    
    gmstools.init(app, {
      success(res) {
          console.log('GMS inited.');
          that.onStart();
      },
      fail(res) {
          console.log(res);
          wx.hideLoading();
      }
    });
  },
  onStart() {
    gmstools.getCampaign(this.tag, {
      success(res) {
        wx.redirectTo({
          url: res.url,
        });
      },
      fail(res) {
        wx.showModal({
          title: '提示',
          content: res.msg,
          showCancel: false,
          success (res) {
            if (res.confirm) {
              wx.navigateBack();
            }
          }
        });
      }
    });
  }
})