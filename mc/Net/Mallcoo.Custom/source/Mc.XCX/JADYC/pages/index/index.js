//获取应用实例
const app = getApp();
Page({
  data: {
    // 轮播图
    indexPath: app.globalData.custom_URL + app.globalData.mallID + "/jadyc/main"
    //indexPath: "https://m-t.mallcoo.cn/a/home/10008"
  },
  onLoad: function (options) {
    var openUrl="";
    if (typeof(options.openUrl) == 'undefined') {
      var callback = encodeURIComponent(this.data.indexPath);
      var path = app.globalData.user_URL + app.globalData.mallID + "/identity/VerifyToken?callbackUrl1=" + callback + "&callbackUrl2=" + encodeURIComponent("../oauth/oauth") + "&mng_homeUrl=" + callback;
console.log(path);
      this.setData({
        indexPath: path
      })

      return;
    }
    this.setData({
      indexPath: decodeURIComponent(options.openUrl)
    })
    
    // 是否登录计入缓存
    var isLogin = this.getQueryString(this.data.indexPath, "islogin");
    if (isLogin != null) {
      wx.setStorage({
        key: app.globalData.cache_isLogin,
        data: isLogin,
      })
    }
  },
  getQueryString: function getUrlParam(url, key) {
    // 正则筛选地址栏
    var reg = new RegExp("(^|&?)" + key + "=([^&]*)(&|$)");
    // 匹配目标参数
    var result = url.substr(1).match(reg);
    //返回参数值
    return result ? decodeURIComponent(result[2]) : null;
  },
  onShareAppMessage: function (e) {
    return {
      title: '听说懂浪漫的人都来了？上海静安大悦城吃喝玩乐+恋爱约会姿势，戳！',
      path: 'pages/index/index',
      imageUrl: "https://i1.mallcoo.cn/sp_mall/6e36od04-f069-45dd-9510-6129acbe2fed_1678x1078_4_0_80.jpg"
    }
  }
})
