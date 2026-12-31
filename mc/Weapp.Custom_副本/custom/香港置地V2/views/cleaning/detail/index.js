import { getCleaningOrder } from '../../../extra/apis/cleaning'
import { decorateOrder } from '../cleaning.utils'

const master = require('../../../utils/app/master.js')

Page(master.build({
  data: {
    order: null,
  },

  onShow () {
    if (this._hasShown && this._orderId) this.loadOrder()
    this._hasShown = true
  },

  onLoad (options) {
    this._orderId = options.id
    this.loadOrder()
  },

  async loadOrder () {
    const order = await getCleaningOrder(this._orderId)
    if (!order) {
      wx.showToast({ title: '未找到预约信息', icon: 'none' })
      return
    }
    this.setData({ order: decorateOrder(order) })
  },

}))
