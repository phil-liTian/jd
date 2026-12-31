import master from '../../../../utils/app/master'
import common from '../../../../utils/common'
import { getNJGHOrderDetail, cancelNJGHMainOrderPayment } from '../../../../extra/apis/customv3'

Page(master.build({
  data: {
    isWechatSelected: true,
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    orderNo: '',
    orderDetail: null,
    isShowPay: false,
    purchaseNotice: '',
    showNoticeModal: false,
    paySuccess: false,
    isPaying: false,
  },

  onLoad (options) {
    if (options && options.orderNo) {
      this.setData({ orderNo: options.orderNo })
      this.fetchOrderDetail(options.orderNo)
    }
  },

  /** 查询订单详情 */
  fetchOrderDetail (orderNo) {
    wx.showLoading({ title: '加载中...', mask: true })
    getNJGHOrderDetail({ OrderNo: orderNo })
      .then(res => {
        wx.hideLoading()
        // 业务数据在 res.d.data
        // 接口返回: { id, orderNo, outTradeNo, columnName, ticketName, timeSlotText, reserveDate, quantity, amount, orderStatus, orderStatusText, ... }
        const data = (res && res.d && res.d.data) || null
        if (data) {
          // 字段大小写兼容：单价优先取 unitPrice，兜底 UnitPrice
          if (data.unitPrice == null && data.UnitPrice != null) {
            data.unitPrice = data.UnitPrice
          }
          this.setData({
            orderDetail: data,
            purchaseNotice: data.purchaseNotice || data.PurchaseNotice || '',
          })
        } else {
          wx.showToast({ title: '订单信息为空', icon: 'none' })
        }
      })
      .catch(err => {
        wx.hideLoading()
        console.error('[payment] getOrderDetail error', err)
        wx.showToast({ title: '订单信息加载失败', icon: 'none' })
      })
  },

  /** 切换微信支付选中状态 */
  onTogglePayment () {
    this.setData({
      isWechatSelected: !this.data.isWechatSelected,
    })
  },

  /** 点击立即支付 */
  onPay () {
    if (!this.data.isWechatSelected) {
      common.showToast('请选择支付方式')
      return
    }
    const { orderDetail } = this.data
    if (!orderDetail || !orderDetail.outTradeNo) {
      common.showToast('订单信息缺失')
      return
    }
    this.popPay.accquireOrderInfo(orderDetail.outTradeNo)
    this.setData({ isShowPay: true, isPaying: true })
  },

  /** 支付组件关闭回调 */
  onPayClose () {
    this.setData({ isShowPay: false, isPaying: false })
  },

  /** 支付成功回调 */
  onPaySuccess () {
    console.log('[payment] 支付成功')
    this.setData({ isShowPay: false, isPaying: false, paySuccess: true })
    wx.showToast({ title: '支付成功', icon: 'none' })
  },

  /** 支付失败回调 */
  onPayFail (e) {
    console.error('[payment] 支付失败', e && e.detail)
    this.setData({ isShowPay: false, isPaying: false })
    wx.showToast({ title: '支付未完成', icon: 'none' })
  },

  /** 点击《购票须知》，弹起须知弹窗 */
  onNoticeTap () {
    this.setData({ showNoticeModal: true })
  },

  /** 关闭购票须知弹窗 */
  onNoticeClose () {
    this.setData({ showNoticeModal: false })
  },

  /** 阻止弹窗下页面滚动穿透 */
  noop () {
    return false
  },

  /** 页面初次渲染完成 */
  onReady () {
    this.popPay = this.selectComponent('#popPay')
  },

  /** 页面隐藏时取消待支付订单 */
  onHide () {
    console.log('[payment] onHide triggered, orderNo:', this.data.orderNo)
    const { orderDetail, orderNo, isPaying, paySuccess } = this.data
    // 正在支付中或支付已成功，跳过取消
    if (isPaying || paySuccess) {
      console.log('[payment] onHide: 支付中或已成功, 跳过取消, isPaying:', isPaying, 'paySuccess:', paySuccess)
      return
    }
    // 仅待支付状态（orderStatus===1）且有订单号时取消
    if (orderDetail && orderDetail.orderStatus === 1 && orderNo) {
      console.log('[payment] onHide: 取消待支付订单, OrderNo:', orderNo)
      cancelNJGHMainOrderPayment({ OrderNo: orderNo })
        .then(() => {
          console.log('[payment] onHide: 订单已自动取消', orderNo)
        })
        .catch(err => {
          console.error('[payment] onHide: 自动取消订单失败', err)
        })
    } else {
      console.log('[payment] onHide: 跳过取消, orderStatus:', orderDetail && orderDetail.orderStatus, 'orderNo:', orderNo)
    }
  },

  /** 页面重新显示时，检查订单是否已被取消，若已取消则返回上一页 */
  onShow () {
    console.log('[payment] onShow triggered, orderNo:', this.data.orderNo, 'isPaying:', this.data.isPaying, 'paySuccess:', this.data.paySuccess)
    const { orderDetail, orderNo } = this.data
    // 如果订单已被取消（onHide 中取消了），返回上一页
    if (orderDetail && orderNo && orderDetail.orderStatus !== 1) {
      console.log('[payment] onShow: 订单已非待支付状态, orderStatus:', orderDetail.orderStatus)
      wx.navigateBack({ delta: 1 })
      return
    }
    // 如果订单仍待支付，重新查询订单状态确认
    if (orderNo) {
      getNJGHOrderDetail({ OrderNo: orderNo })
        .then(res => {
          // 业务数据在 res.d.data
          const data = (res && res.d && res.d.data) || null
          if (data && data.orderStatus !== 1) {
            console.log('[payment] onShow: 接口确认订单已非待支付, orderStatus:', data.orderStatus)
            this.setData({ orderDetail: data })
            wx.navigateBack({ delta: 1 })
          } else if (data) {
            // 订单仍待支付，更新详情（如从设置授权后回来继续支付）
            console.log('[payment] onShow: 订单仍待支付, 继续支付流程')
            this.setData({ orderDetail: data })
          }
        })
        .catch(err => {
          console.error('[payment] onShow: 查询订单状态失败', err)
        })
    }
  },

  /** 页面卸载时取消待支付订单 */
  onUnload () {
    console.log('[payment] onUnload triggered, orderNo:', this.data.orderNo)
    const { orderDetail, orderNo, isPaying, paySuccess } = this.data
    // 正在支付中或支付已成功，跳过取消
    if (isPaying || paySuccess) {
      console.log('[payment] onUnload: 支付中或已成功, 跳过取消, isPaying:', isPaying, 'paySuccess:', paySuccess)
      return
    }
    // 仅待支付状态（orderStatus===1）且有订单号时取消
    if (orderDetail && orderDetail.orderStatus === 1 && orderNo) {
      console.log('[payment] onUnload: 取消待支付订单, OrderNo:', orderNo)
      cancelNJGHMainOrderPayment({ OrderNo: orderNo })
        .then(() => {
          console.log('[payment] onUnload: 订单已自动取消', orderNo)
        })
        .catch(err => {
          console.error('[payment] onUnload: 自动取消订单失败', err)
        })
    } else {
      console.log('[payment] onUnload: 跳过取消, orderStatus:', orderDetail && orderDetail.orderStatus, 'orderNo:', orderNo)
    }
  },
}))