/*
 * @Author: Do not edit
 * @Date: 2022-02-22 15:06:30
 * @LastEditors: lqiao
 * @LastEditTime: 2022-02-25 10:42:04
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\newPackage\payment-result\index.js
 * @Description: 支付结果
 */
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
import { payOrderDetail } from '../../extra/apis/pay/index'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      orderId: '', //订单id
      applyId: '', //申请单id
      payOrderInfo: null, //支付结果数据
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        orderId: options?.orderId,
        applyId: options?.applyId,
      })
      this.payOrderDetail()
    },
    async payOrderDetail() {
      const res = await payOrderDetail({ id: this.data.orderId })
      this.setData({
        payOrderInfo: res,
      })
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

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
    goToPay() {
      var url =
        getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + `/wyyzc/orderDetail?applyId=${this.data.applyId}&orderId=${this.data.orderId}`
      common.goRoutePage(url, 'redirectTo')
    },
    backHome() {
      var url = getApp().globalData.homePageUrl
      common.goRoutePage(url, 'reLaunch')
    },
  }),
)
