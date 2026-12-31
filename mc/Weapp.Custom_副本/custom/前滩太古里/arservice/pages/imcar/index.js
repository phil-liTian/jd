import artools from 'artools.js';
var app = getApp();
var plugin = requirePlugin("ARPlugin");
const CAN_SCAN = true; //默认关闭
Page({
  openid: '',
  tag: '',
  arpdata: {},
  imageSize: 100,
  bHidden: false,
  is_ready: false,
  ar_path: "",
  camera_inited: false,
  data: {
    SHOW_SCAN: CAN_SCAN 
  },
  onLoad: function (options) {
    var that = this;
    const res = wx.getSystemInfoSync();
    this.system = res.system;
    this.language = res.language;
    this.windowWidth = res.windowWidth;
    this.windowHeight = res.windowHeight;
    this.setData({
      WINDOW_W: res.windowWidth,
      WINDOW_H: res.windowHeight,
      PROGRESS_W: res.windowWidth * 0.8,
      PROGRESS_LEFT: res.windowWidth * 0.1,
      PROGRESS_VALUE: 0,
    });

    //读入标签
    if (options.hasOwnProperty('tag') && options.tag.length > 5) {
      this.tag = options.tag;
    }

    //read openid from app or localStorage
	this.openid = app.globalData.openid;
    if (this.openid == null)
      this.openid = '';

    if (this.openid.length <= 10) {
      this.openid = wx.getStorageSync('openid');
    }
    if (this.openid.length > 10) {
	  app.globalData.openid = this.openid;
      this.initPlugin();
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
  handleOpenID(res) {
    if (res.name == 'ok') {
      this.openid = res.openid;
	  app.globalData.openid = res.openid;
      wx.setStorageSync('openid', this.openid);
      this.initPlugin();
    }else{
      wx.showToast({
        icon: 'none',
        title: '无效参数',
      });
      wx.hideLoading();
    }
  },
  onDownloadListener: function (res) {
    this.setData({
      PROGRESS_VALUE: res.progress,
      SHOW_SCAN: false,
    });
  },
  onShow: function () {
    this.bHidden = false;
    if (this.ar_redirect) {
      wx.showLoading({
        title: '加载中',
      });
      artools.handleAR();
    } else {
      if (this.is_ready) {
        wx.navigateBack();
      }
    }
  },
  onHide: function () {
    this.bHidden = true;
    this.is_ready = true;
    wx.hideLoading();
    this.setData({
      SHOW_SCAN: CAN_SCAN, 
    });
  },
  onUnload: function () {
    artools.clearCaches();
  },
  onScan: function () {
    artools.openARPlugin('detect_image', '');
  },
  initPlugin: function () {
    artools.initAR(
      app.globalData.arpkey,
      app.globalData.arpsecret,
      this.openid,
      this,
      '/arservice/pages/imcar/webview');    
    if(this.tag.length > 5){
      artools.loadTarget(this.tag);
    }
	//如果需要自动打开扫描窗口
	/*
	else 
	{
		artools.openARPlugin('detect_image', '');
	} 
	*/
  }
})