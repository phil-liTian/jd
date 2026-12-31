// views/activity/record/result.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      title: '',
      result: '',
      successImg: 'https://i1.mallcoo.cn/sp_mall/7550a800-9cf7-41d6-a603-46d491f4aa38.png',
      errorImg: 'https://i1.mallcoo.cn/sp_mall/7453a4fe-b08b-4eac-b693-b17ed7ea0322.png',
      bgSucColor: '#751450',
      bgErrColor: '#FAFAFA',
      isSuccess: true,
      config: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({
        isSuccess: options.type == 1,
        title: options.type == 1 ? '领取成功' : '领取失败',
        result: options.result,
        config: options.config,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      // clearInterval(this.data.setTimeInterval);
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      // clearInterval(this.data.setTimeInterval);
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    checkCoupon: function () {
      let config = this.data.config
      if (config == 2) {
        common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/ThirdCoupon/CouponList`)
      }
      if (config == 1) {
        common.goRoutePage(`${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}`)
      }
      if (config <= 0) {
        wx.showToast({
          title: '读取配置信息出错！',
          icon: 'none',
          duration: 2000, // 持续的时间
        })
        return
      }
    },
    backToDetail: function () {
      wx.navigateBack({
        delta: 1,
      })
    },
  })
)
