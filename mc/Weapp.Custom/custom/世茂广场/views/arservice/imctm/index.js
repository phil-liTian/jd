import tmtools from 'tmtools.js';
const common = require("../../../utils/common.js");
const siteCommon = require('../../../utils/config/site.js')
var app = getApp(); //取得全局App实例
var plugin = requirePlugin("TMPlugin");

Page({
  arpdata: {},
  bInited: false,
  tag: '',
  openid: '',
  data: {},
  onLoad: function (options) {
    getApp().globalData.openid= common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName);
    getApp().globalData.arpkey="af835fe59f2ff6b9a993713bbaddda1b";
    getApp().globalData.arpsecret="arp-1jyt0kvrwsa4oifp";
    app=getApp();
    var that = this;
    wx.showLoading({
      title: '加载中',
    });

    //read tag
    if (!options.hasOwnProperty('tag')) {
      wx.showToast({
        icon: 'none',
        title: '无效参数',
      });
      return;
    }
    this.tag = options.tag;

    //read openid from app or localStorage
    this.openid = app.globalData.openid;
    if (this.openid == null)
      this.openid = '';

    if (this.openid.length <= 10) {
      this.openid = wx.getStorageSync('openid');
    }
    if (this.openid.length > 10) {
      this.loadTarget();
    } else {
      wx.login({
        complete: (res) => {
          if (res.code) {
            that.arpdata.arpkey = app.globalData.arpkey;
            that.arpdata.arpsecret = app.globalData.arpsecret;
            plugin.getOpenID(that.arpdata, res.code, that.handleOpenID);
          } else {
            wx.showToast({
              icon: 'none',
              title: '无效参数',
            });
            wx.hideLoading();
          }
        },
      })

    }
  },
  onShow: function () {
    if (this.ar_redirect) {
      wx.showLoading({
        title: '正在加载中...',
      });
      tmtools.handleAR();
    } else {
      if (this.bInited) {
        wx.navigateBack();
        return;
      }
    }
  },
  onHide: function () {
    wx.hideLoading();
  },
  handleOpenID(res) {
    if (res.name == 'ok') {
      this.openid = res.openid;
      wx.setStorageSync('openid', this.openid);
      this.loadTarget();
    }else{
      wx.showToast({
        icon: 'none',
        title: '无效参数',
      });
      wx.hideLoading();
    }
  },
  loadTarget() {
    var that = this;
    //console.log("openid:" + this.openid);
    tmtools.initAR(
      app.globalData.arpkey,
      app.globalData.arpsecret,
      this.openid,
      this,
      '/arservice/pages/imctm/webview');
    setTimeout(function () {
      tmtools.loadTarget(that.tag);
      that.bInited = true;
    }, 1000);
  },

  //监听识别结果
  onDetectListener(res){
    console.log(res);
  }
});