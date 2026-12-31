// pages/mine/mine.js
//获取应用实例
const app = getApp()
Page({

  /**
   * 页面的初始数据
   */
  data: {
    minePath: ""
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      minePath: decodeURIComponent(options.openUrl)
    })
  },
  onShareAppMessage: function (e) {
    return {
      title: '听说懂浪漫的人都来了？上海静安大悦城吃喝玩乐+恋爱约会姿势，戳！',
      path: 'pages/index/index',
      imageUrl: "https://i1.mallcoo.cn/sp_mall/6e36od04-f069-45dd-9510-6129acbe2fed_1678x1078_4_0_80.jpg"
    }
  }
})