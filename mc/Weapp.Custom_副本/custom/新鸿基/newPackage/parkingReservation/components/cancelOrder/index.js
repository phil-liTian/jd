import {cancelOrder, getCancelResons} from '../../../../extra/apis/park/index'
import common from '../../../../utils/common'

Component({
  properties: {
    orderId: {
      type: [String, Number],
    },
  },
  ready () {
    this.getCancelResons()
  },
  methods: {
    async cancelOrder () {
      if (!this.data.CancelReason) {
        return
      }
      const data = {
        CancelReason: this.data.CancelReason,
        OrderID: this.data.orderId,
      }
      try{
        const res = await cancelOrder(data)
        if(res.m === 1) {
          this.closePopup()
          common.showToast('取消成功', 'success')
        }
      }catch (e) {
        console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', e)
      }
      this.triggerEvent('cancelSuccess')

    },
    showPopup () {
      this.setData({ confirmCancelModal: true })
    },
    changeSelect (e) {
      this.setData({
        CancelReason: e.detail,
      })
    },
    closePopup () {
      this.setData({
        showPopupSelect: false,
        confirmCancelModal: false,
      })
    },
    confirmCancel () {
      this.setData({
        showPopupSelect: true,
      })
    },
    async getCancelResons () {
      this.setData({
        CancelReasonList: [],
      })
      const res = await getCancelResons()
      if (Array.isArray(res?.d)) {
        this.setData({
          CancelReasonList: res.d.map(item => {
            return {
              label: item.label,
              value: item.key,
            }
          }),
        })
      }
    },
  },
})
