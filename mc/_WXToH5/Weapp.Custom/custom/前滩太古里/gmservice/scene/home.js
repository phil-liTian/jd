import gmstools from '../gmstools.js';
var app = getApp(); //取得全局App实例

Page({
  uid: '',
  data: {
    window_w: 360,
  },
  onLoad: function (options) {
    var that = this;
    this.sysinfo = wx.getSystemInfoSync();
    var ratio = this.sysinfo.windowHeight / this.sysinfo.windowWidth;
    var _diff = 0;
    if (ratio < 1.9)
      _diff = 10;

    this.setData({
      window_w: this.sysinfo.windowWidth,
      diff: _diff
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
  checkUserinfo() {
    var that = this;
    gmstools.getUserinfo({
      success(res) {
        console.log(res);
        that.setData({
          oid: res.user.oid
        })
      },
      fail(res) {
        gmstools.showMessage(res.msg, '');
      }
    });
  },
  onOverallMap() {
    wx.navigateTo({
      url: 'overallmap',
    });
  },
  onMe() {
    wx.navigateTo({
      url: 'me',
    });
  },
  onWalkThrough() {
    wx.navigateTo({
      url: 'walkthrough',
    });
  },
  onHelp() {
    wx.navigateTo({
      url: 'help',
    });
  },
  onBack() {
    var pages = getCurrentPages();
    if (pages.length > 1) {
      wx.navigateBack();
    } else {
      //todo: 返回首页
      wx.redirectTo({
        url: '/pages/index/index?q=https%3A%2F%2Fm.mallcoo.cn%2Fa%2Fhome%2F11453',
      });
    }
  },
  onShareAppMessage() {
    return {
      title: '用心好生活节',
      imageUrl: '../assets/share.png',
      path: 'pages/index/index?q=https%3A%2F%2Fm.mallcoo.cn%2Fa%2Fcustom%2F11453%2Fgmservice%2Findex',
    }
  },
})