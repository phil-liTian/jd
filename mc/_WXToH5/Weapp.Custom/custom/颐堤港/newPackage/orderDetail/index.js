// views/activity/record/result.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const api = require('../../utils/config/api.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      orderDetail: {},
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      if (options.id) {
        this.setData({
          orderId: options.id,
        })
      }
      this._queryDetail()
    },
    _queryDetail() {
      const { orderId } = this.data
      const params = {
        id: orderId,
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/customv3/YiDiGang/getOrder`, params, {
        successCallback: res => {
          console.log('订单详情', res)
          if (res.d.data) {
            res.d.data.createTime = common.dateFormat(res.d.data.createTime, 'yyyy.MM.dd HH:mm:ss')
            res.d.data.effectTime = common.dateFormat(res.d.data.effectTime, 'yyyy.MM.dd HH:mm:ss')
            res.d.data.invalidTime = common.dateFormat(res.d.data.invalidTime, 'yyyy.MM.dd HH:mm:ss')
          }
          if (res.d.data.payTime) {
            res.d.data.payTime = common.dateFormat(res.d.data.payTime, 'yyyy.MM.dd HH:mm:ss')
          }
          this.setData({
            orderDetail: res.d.data,
          })
        },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      //clearInterval(this.data.setTimeInterval);
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      //clearInterval(this.data.setTimeInterval);
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
  }),
)
