Page({
  model_url1: "https://cdn.iffline.com/upload/arphoto/20210225/model-11225912-1614220718.glb",
  model_url2: "https://cdn.iffline.com/upload/arphoto/20191219/model-11225912-1576762239.glb",
  viewer: null,
  data: {
    view_w: 0,
    view_h: 0,
  },

  onLoad: function (options) {
    var sysinfo = wx.getSystemInfoSync();
    this.setData({
      view_w: sysinfo.windowWidth,
      view_h: sysinfo.windowWidth
    });
    this.viewer = this.selectComponent('#viewer');
    this.viewer.initView(this, sysinfo.windowWidth, sysinfo.windowWidth, sysinfo.pixelRatio);
  },   

  onUnload: function () {
    this.viewer.clearView();
  },

  onInitedListener() {
    console.log("onInitedListener");

  },

  onLoadedListener() {
    console.log("onLoadedListener");
    wx.hideLoading();
  },

  loadModel1(){
    wx.showLoading({
      title: '加载中',
    });
    //this.viewer.setBackgroundColor(0xFF0000);
    this.viewer.setRotation(true, -1.0);
    this.viewer.setCameraDistance(10, 30);
    this.viewer.loadModel(this.model_url1, 1);
  },

  loadModel2(){
    wx.showLoading({
      title: '加载中',
    });
    this.viewer.setCameraDistance(1, 100);
    this.viewer.setRotation(false, 2.0);
    this.viewer.loadModel(this.model_url2, 1);
  }
})