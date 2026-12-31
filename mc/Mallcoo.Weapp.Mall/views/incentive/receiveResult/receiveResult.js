const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    // 订单ID
    id: '',
    // 是否成功
    isSuccess: '',
    // 订单状态 0 处理中 1 成功 2 失败
    orderStatus: null,

    domain: getApp().globalData.domain,
    mid: getApp().globalData.mallId,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad(options) {
    const id = options.id
    const isSuccess = options.isSuccess
    this.setData({
      id,
      isSuccess
    })
    // 订单已完全下单成功
    if (isSuccess == 1) {
      this.setData({
        orderStatus: 1
      })
    } else {
      // 获取订单状态（为了支持用户在“提交订单中”手动刷新页面时，状态会变）
      this.getOrderState()
    }
  },

  // 获取当前订单状态
  getOrderState() {
    const that = this
    const para = {
      MallID: getApp().globalData.mallId,
      OrderID: this.data.id,
    }
    common.invokeAPI(`${getApp().globalData.domain}a/incentive/API/order/GetOrderStateByID?_type=3`, para, {
      successCallback: function (res) {
        if (res.d) {
          if (res.d.OrderState == 1) {
            that.setData({
              orderStatus: 1
            })
          } else if (res.d.OrderState == 2 || res.d.OrderState == 3) {
            that.setData({
              orderStatus: 0
            })
          } else if (res.d.OrderState == 4) {
            that.setData({
              orderStatus: 2
            })
          }
        }
      }
    })
  },
}))