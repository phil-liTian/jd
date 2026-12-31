Page({
  uid: '',
  version: '',
  data: {
    window_w: 360,
  },
  onLoad: function (options) {
    var that = this;
    this.sysinfo = wx.getSystemInfoSync();
    this.version = parseInt(new Date().getTime() / 200000);
	  this.url = 'https://www-iffline-com.mallcoo.co/clients/taiguli/?v=' + this.version;
    this.setData({
      window_w: this.sysinfo.windowWidth,
	    url: this.url
    });
  },
  onShow: function() {
    console.log("url:" + this.url);
  },
  onShareAppMessage() {
    return {
        title: '用心好生活节',
        imageUrl: '../assets/share.png',
        path: 'pages/index/index?url=https%3A%2F%2Fm.mallcoo.cn%2Fa%2Fcustom%2F11453%2Fgmservice%2Findex',
    } 
  },
})