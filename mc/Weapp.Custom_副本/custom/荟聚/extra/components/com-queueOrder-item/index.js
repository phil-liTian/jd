import common from '../../../utils/common.js'
import { getQueueInfo, cancelQueueInfo } from '../../apis/queue'
import { canCancelQueueOrder } from '../../extraUtils/queueReservation'

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    item:{
      type:Object,
    },
    orderList: {
      type: Array,
      value: [],
    },
  },

  /**
   * 组件的初始数据
   */
  data: {},

  lifetimes: {
    attached () { this._reservationAttached = true; this.startReservationStatusRefresh() },
    detached () { this._reservationAttached = false; clearInterval(this._queueStatusRefresh) },
  },
  observers: {
    item () { this.startReservationStatusRefresh() },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    startReservationStatusRefresh () {
      if (!this._reservationAttached) return
      const { item } = this.data
      const active = item && item.activityDate && [1, 2, 7].includes(item.queueStatus)
      if (!active) { clearInterval(this._queueStatusRefresh); this._queueStatusRefresh = null; return }
      if (!this._queueStatusRefresh) this._queueStatusRefresh = setInterval(() => this.refreshReservationStatus(), 15000)
    },
    refreshReservationStatus () {
      const { item } = this.data
      const id = item.ID || item.id
      getQueueInfo({ id }).then(res => {
        const current = this.data.item
        if (!this._reservationAttached || res.bizCode !== 1 || (current.ID || current.id) !== id) return
        this.setData({ 'item.queueStatus': res.data.status, 'item.canCancel': canCancelQueueOrder(res.data) })
        this.startReservationStatusRefresh()
      }).catch(() => undefined)
    },
    cancelOrder () {
      const { item } = this.data
      if (!canCancelQueueOrder(item) || this._cancelling || this._cancelModalOpen) return
      this._cancelModalOpen = true
      wx.showModal({
        title: item.queueType === 2 ? '确认取消预约？' : '确认取消排队？',
        content: '取消后名额将释放，重新报名将分配新的排队号。',
        complete: () => { this._cancelModalOpen = false },
        success: async result => {
          if (!result.confirm || this._cancelling) return
          this._cancelling = true
          try {
            const response = await cancelQueueInfo({ id: item.ID || item.id })
            if (response.bizCode !== 1) { common.showToast(response.msg); return }
            common.showToast('订单已取消')
            this.triggerEvent('cancelled', { id: item.ID || item.id })
          } catch (error) {
            common.showToast(error.msg || '取消失败，请稍后重试')
          } finally { this._cancelling = false }
        },
      })
    },
    goDetail (e) {
      const { id } = e.currentTarget.dataset
      const {domain, mallId} = getApp().globalData
      const url = `${domain}a/custom/${mallId}/queueResult?id=${id}`
      console.log(url)
      common.goRoutePage(url)
    },
  },
})
