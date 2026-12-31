const util=require('../../utils/util.js')
const app=getApp();
Page({

  /**
   * 页面的初始数据
   */
  data: {
    minePath:""
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      minePath: decodeURIComponent(options.openUrl)
    })
    // 是否登录计入缓存
    var isLogin = util.getQueryString(this.data.minePath, "islogin");
    if (isLogin != null) {
      wx.setStorage({
        key: app.globalData.cache_isLogin,
        data: isLogin
      })
    }
  },
  onShareAppMessage:function(e){
    return {
      title: '朝悦会员+',
      path: 'pages/emptypage/emptypage?openUrl=' + encodeURIComponent(this.data.minePath),
      imageUrl:"https://i1.mallcoo.cn/sp_mall/652fy335-d1c5-4914-a410-7332e10aa5eb_1678x1078_4_0_80.jpg"
    }
  }
})