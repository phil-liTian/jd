import { getCleaningOrders } from '../../../extra/apis/cleaning'
import { decorateOrder } from '../cleaning.utils'

const master = require('../../../utils/app/master.js')

Page(master.build({
  data: {
    list: [],
    loaded: false,
  },

  onShow () {
    this.loadOrders()
  },

  async loadOrders () {
    try {
      const list = await getCleaningOrders()
      this.setData({ list: list.map(decorateOrder), loaded: true })
    } catch {
      this.setData({ list: [], loaded: true })
    }
  },

  openDetail (e) {
    const { id } = e.currentTarget.dataset
    wx.navigateTo({ url: `/views/cleaning/detail/index?id=${id}` })
  },
}))
