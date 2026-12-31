// pages/auth-guide/index.js
import { addDistinctIdToUrl } from '../../utils/sensors/sensors'
import config from '../../utils/config'

Page({

  /**
   * 页面的初始数据
   */
  data: {
    webSrc: ''
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    if (options.project_id) {
      config.project_id = options.project_id
    }
    const url = decodeURIComponent(options.webUrl);
    const afterHash = url.includes('#')
    this.setData({
      webSrc: addDistinctIdToUrl(url, afterHash)
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  }
})