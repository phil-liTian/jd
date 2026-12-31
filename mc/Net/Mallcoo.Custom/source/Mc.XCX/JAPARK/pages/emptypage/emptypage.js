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
})