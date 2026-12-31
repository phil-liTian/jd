const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common')
import commonBehavior from '../../../extra/components/commonBehavior'
import { setUrl } from '../components/config'
Page(
  master.build({
    behaviors: [commonBehavior],
    data: {
      url: {
        ...setUrl(),
      },
    },
    onLoad() {
      this.setData({
        type: this.options.type,
      })
    },
    backHandler() {
      const { type, id } = this.options
      if (type === 'success') {
        common.goRoutePage(`${this.data.url.publishArticle}&circleId=${id}`, 'redirectTo')
        return
      }
      wx.navigateBack({
        delta: 2,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},
  }),
)
