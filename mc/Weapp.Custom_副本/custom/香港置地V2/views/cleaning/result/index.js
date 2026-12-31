import { getCleaningOrder } from '../../../extra/apis/cleaning'
import { decorateOrder } from '../cleaning.utils'

const master = require('../../../utils/app/master.js')

Page(master.build({
  data: {
    order: null,
  },

  async onLoad (options) {
    const order = await getCleaningOrder(options.id)
    if (!order) {
      wx.showToast({ title: '未找到预约信息', icon: 'none' })
      return
    }
    this.setData({ order: decorateOrder(order) })
  },

  copyOrderNo () {
    const { order } = this.data
    if (!order) return
    wx.setClipboardData({
      data: order.orderNo,
      success () {
        wx.showToast({ title: '复制成功', icon: 'none' })
      },
    })
  },

  viewDetail () {
    wx.redirectTo({ url: `/views/cleaning/detail/index?id=${this.data.order.id}` })
  },

  goOrders () {
    wx.redirectTo({ url: '/views/cleaning/orders/index' })
  },

  goHome () {
    wx.reLaunch({ url: '/newPackage/service/index/index' })
  },
}))
