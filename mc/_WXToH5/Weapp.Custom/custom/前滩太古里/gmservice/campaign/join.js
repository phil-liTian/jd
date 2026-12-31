// pages/gms/campaign/join.js
import gmstools from '../gmstools.js';
var app = getApp(); //取得全局App实例

Page({
  tag: '',
  data: {
    window_w: 360,
  },
  onLoad: function (options) {
    var that = this;
    this.sysinfo = wx.getSystemInfoSync();
    this.setData({
      window_w: this.sysinfo.windowWidth
    });
    
    if (options.hasOwnProperty('tag'))
      this.tag = options.tag;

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
    gmstools.joinCampaign(this.tag, {
      success(res) {
        wx.showModal({
          title: '报名成功',
          content: res.msg,
          showCancel: false,
          success (res2) {
            if (res2.confirm) {
              wx.redirectTo({
                url: res.url,
              });
            }
          }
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