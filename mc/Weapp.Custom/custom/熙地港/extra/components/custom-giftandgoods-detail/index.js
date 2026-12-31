const common = require('../../../utils/common.js')
const QRcode = require('./util/weapp-qrcode-img.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    orderNo: {
      type: String,
      value: '',
    },
  },
  /**
   * 无意义数据
   */
  //  None(0,"无意义数据"),

  //  /**
  //   * 支付成功,发券成功
  //   */
  //  Success(1,"已完成"),
  //  /**
  //   * 待支付
  //   */
  //  PAY_WAIT(2,"待支付"),
  //  /**
  //   * 支付成功
  //   */
  //  PAY_SUCCESS(3,"支付成功"),
  //  /**
  //   * 支付失败
  //   */
  //  PAY_FAIL(4,"支付失败"),
  //  /**
  //   * 支付取消
  //   */
  //  PAY_CANCEL(5,"订单关闭")

  //退款状态
  /**
   * 无意义数据
   */
  // None(0,"无意义数据"),
  // /**
  //  * 退款成功
  //  */
  // REFUNDED(1,"退款成功"),
  // /**
  //  * 退款中
  //  */
  // REFUNDING(2,"退款中"),
  // /**
  //  * 退款失败
  //  */
  // REFUND_FAIL(3,"退款失败");

  /**
   * 组件的初始数据
   */
  data: {
    orderDetail: {},
    counponList: [],
    currentIdx: 0,
    currentItemIdx: 0,
    showCodePopup: false,
    canUseCounpon: {},
    isShowPay: false,
    btnStatus: true,
    quitRecord: [],
    orderRefundTxt: '',
  },

  attached() {
    this.popPay = this.selectComponent('#popPay')
    this._getOrderDetail(this.data.orderNo)
    this._getQuitOrderinfo(this.data.orderNo)
  },

  /**
   * 组件的方法列表
   */
  methods: {
    _pay() {
      const {
        orderDetail: { payOrderID },
      } = this.data
      const payOrderInfo = {
        payOrderID,
      }
      wx.setStorageSync('payOrderInfo', payOrderInfo)
      this.popPay.accquireOrderInfo(payOrderID)
      this.setData({
        isShowPay: true,
      })
    },
    showCode() {
      this.setData({
        showCodePopup: true,
      })
    },
    closePop() {
      this.setData({
        showCodePopup: false,
      })
    },
    swiperChange(e) {
      this.setData({
        currentItemIdx: e.detail.current,
      })
    },
    applyQuit() {
      const btnStatus = this.data.btnStatus
      if (!btnStatus) {
        common.showToast('券已全部作废，不可退款')
        return
      }
      const orderId = this.data.orderDetail.id
      const orderNo = this.data.orderNo
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/couponList?orderId=${orderId}&orderNo=${orderNo}`
      common.goRoutePage(url)
    },
    cancelOrder() {
      wx.showModal({
        title: '温馨提示',
        content: '确认取消订单?',
        success: res => {
          if (res.confirm) this._delOrder()
        },
      })
    },
    _delOrder() {
      const params = {
        MallID: getApp().globalData.mallId,
        id: this.data.orderDetail.id,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HJ/cancleServiceOrder`, params, {
        successCallback: () => {
          this._getOrderDetail(this.data.orderNo)
        },
      })
    },
    _getQuitOrderinfo(orderNO) {
      const params = {
        MallID: getApp().globalData.mallId,
        orderNO,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HJ/getRetList`, params, {
        successCallback: res => {
          console.log('退款记录', res)
          this.setData({
            quitRecord: res.d.data,
          })
        },
      })
    },
    _getRefundStatus(status) {
      let refundStatus = ''
      switch (status) {
        case 1:
          refundStatus = '全部退款'
          break
        case 2:
          refundStatus = '退款中'
          break
        case 3:
          refundStatus = '退款失败'
          break
        case 4:
          refundStatus = '部分退款中'
          break
        case 5:
          refundStatus = '部分退款失败'
          break
        case 6:
          refundStatus = '部分退款成功'
          break
      }
      return refundStatus
    },
    _getOrderDetail(orderNO) {
      const params = {
        MallID: getApp().globalData.mallId,
        orderNO,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HJ/orderDetail`, params, {
        successCallback: res => {
          console.log('订单详情', res)
          const orderDetail = res.d.data

          //查询券
          const id = res.d.data.id
          const orderStatus = res.d.data.orderStatus
          const orderRefundStatus = orderDetail.orderRefundStatus
          const orderRefundTxt = this._getRefundStatus(orderRefundStatus)
          this.setData({
            orderRefundTxt,
          })

          if (orderStatus == 1) {
            this._queryCoupons(id)
          } else {
            const infocouponInfoList = res.d.data.infocouponInfoList
            console.log('infocouponInfoList',infocouponInfoList)
            if (infocouponInfoList) {
              this.setData({
                counponList: infocouponInfoList,
                canUseCounpon: infocouponInfoList[0],
              })
            }
          }
          this.setData({
            orderDetail,
          })
        },
      })
    },
    goDetail(e) {
      const { item } = e.currentTarget.dataset
      console.log(item)
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/quitOrderDetail?detail=${JSON.stringify(item)}`
      common.goRoutePage(url)
    },
    _queryCoupons(id) {
      const params = {
        MallID: getApp().globalData.mallId,
        id,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HJ/orderCoupons`, params, {
        successCallback: res => {
          if (res.d.data) {
            const counponList = res.d.data
            console.log('counponList', counponList)
            const canUseCounpon = counponList[0]
            canUseCounpon.couponYXQ = `${common.dateFormat(canUseCounpon.enableTime, 'yyyy.MM.dd HH:mm')}~${common.dateFormat(
              canUseCounpon.overdueTime,
              'yyyy.MM.dd HH:mm',
            )}`
            const notUse = counponList.filter(ele => ele.couponStatus === 5)
            if (notUse.length === counponList.length) {
              //全部作废
              canUseCounpon.couponYXQ = '---'
              this.setData({
                btnStatus: false,
              })
            }
            for (const item of counponList) {
              item.qrCode = QRcode.drawImg(item.vCode, {
                typeNumber: 4,
                errorCorrectLevel: 'M',
                size: 102,
              })
            }
            this.setData({
              canUseCounpon,
              counponList,
            })
          }
        },
      })
    },
  },
})
