const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      list: [],
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      let list = [
        {
          icon: 'https://i1.mallcoo.cn/sp_mall/78bei0cd-aa1d-4815-8b8a-63660dbf33df.png',
          name: '团购订单',
          url: `${this.domain}a/tuan/${getApp().globalData.mallId}/order/index`,
          style: 'width: 40rpx;margin-right: 28rpx',
        },
        {
          icon: 'https://i1.mallcoo.cn/sp_mall/72b6i0f3-92e3-49ca-8564-8a4495f4b59c.png',
          name: '停车缴费订单',
          url: `${this.domain}a/parking/${getApp().globalData.mallId}/Order/List`,
          style: 'width: 39rpx;margin-right: 29rpx',
        },
        {
          icon: 'https://i1.mallcoo.cn/sp_mall/7cb3i62d-abb1-449e-ad10-570fe8375dba.png',
          name: '积分换礼订单',
          url: `${this.domain}a/gift/${getApp().globalData.mallId}/record`,
          style: 'width: 40rpx;margin-right: 28rpx',
        },
        {
          icon: 'https://i1.mallcoo.cn/sp_mall/70b3ia47-fff3-49a9-9d86-4f847c083437.png',
          name: '买单订单',
          url: `${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/orderList`,
          style: 'width: 32rpx;margin-right: 36rpx',
        },
        {
          icon: 'https://i1.mallcoo.cn/sp_mall/7dr528ca-3577-4d2f-aa20-0b9f0b189b5c.png',
          name: '电商订单',
          url: `${this.domain}a/shopping/${getApp().globalData.mallId}/order/list`,
          style: 'width: 44rpx;margin-right: 24rpx',
        },
        {
          icon: 'https://i1.mallcoo.cn/sp_mall/7br224dd-a9f3-4b25-b923-09fe69da5cd1.png',
          name: '活动报名订单',
          url: `${this.domain}a/hui/${getApp().globalData.mallId}/activity/myactivity`,
          style: 'width: 38rpx;margin-right: 30rpx',
        },
      ]
      this.setData({
        list,
      })
    },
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
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
  })
)
