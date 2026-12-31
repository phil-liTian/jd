Page({
  uid: '',
  data: {
    window_w: 360,
  },
  onLoad: function (options) {
    var that = this;
    this.sysinfo = wx.getSystemInfoSync();
    this.setData({
      window_w: this.sysinfo.windowWidth
    });
  },
  onMission1() {
    wx.navigateTo({
      url: '../mission/detail?tag=v2c97d1xfpihrtmg3saj'
    })
  },
  onMission2() {
    wx.navigateTo({
      url: '../mission/detail?tag=mgahxf2j7eyz6vt1p45s'
    })
  },
  onBack() {
    wx.navigateBack();
  },
  onHelp() {
    wx.navigateTo({
      url: 'help',
    }); 
  },
  onShareAppMessage() {
    return {
        title: '用心好生活节',
        imageUrl: '../assets/share.png',
        path: 'pages/index/index?url=https%3A%2F%2Fm.mallcoo.cn%2Fa%2Fcustom%2F11453%2Fgmservice%2Findex',
    } 
  },
})