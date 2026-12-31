Page({
  data: {
    TARGET_URL: "",
  },
  onLoad: function(option) {
    this.openURLFromPath();
  },

  //方式一：Web-view打开方式
  openURLFromWebview: function() {
    //在这里添加更多兑换链接
    var urls = [
      'https://m.mallcoo.cn/a/gift/11481/detail?gid=103314',
      'https://m.mallcoo.cn/a/gift/11481/detail?gid=92252',
      'https://m.mallcoo.cn/a/gift/11481/detail?gid=103313',
    ];
    var length = urls.length;
    var index = Math.floor(length * Math.random());
    this.setData({
      TARGET_URL: url = urls[index]
    });
  },

  //方式二：小程序页面方式打开
  openURLFromPath: function() {
    //在这里添加更多兑换链接
    var urls = [
      '/pages/index/index?q=https%3a%2f%2fm.mallcoo.cn%2fa%2fcustom%2f11481%2fSMGC%2fimctmopenbox',
    ];
    var length = urls.length;
    var index = Math.floor(length * Math.random());
    wx.redirectTo({
      url: urls[index]
    });
  },
})