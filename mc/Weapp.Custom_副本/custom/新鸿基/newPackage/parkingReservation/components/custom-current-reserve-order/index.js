import behavior from '../../behavior'
import { getCurrentReserveOrder  } from '../../../../extra/apis/park/index'
Component({
  behaviors: [behavior],
  properties: {
    
  },
  data: {
    showConfirmModal: false,
    showUnLockFail: false,
    unlockFailMsg: '',
    CancelReason: '',
    showPopupSelect: false,
    CancelReasonList: [],
    currentReserveOrder: null,
    showReserveTimeType: true,
  },
  methods: {
    cancelOrder () {
      this.triggerEvent('cancelOrder')
    },
    getCurrentReserveOrder () {
      getCurrentReserveOrder()
        .then((res) => {
          if(!res.d) {
            return
          }
          const {reserveInTime: rT,expiredTime:eT} = res.d
          if (rT && eT) {
            res.d.reserveInTime = this.getReserveInTime(rT,eT)
          }
          const detail = res.d
          this.setData({
            currentReserveOrder: {
              ...detail,
              ...this.dealWidthPlateNo(detail.plateNo),
            },
            canCancel: new Date(detail.canCancelTime?.replace(/-/g, '/')).getTime() > Date.now(),
          })
          console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', new Date(detail.canCancelTime?.replace('-', '/')).getTime(), Date.now())
          this.triggerEvent('setCurrentOrder', res?.d)
        })
        .catch(() => {
          this.setData({
            currentReserveOrder: null,
          })
          this.triggerEvent('setCurrentOrder', false)
        })
    },
    init () {
      this.getCurrentReserveOrder()
    },
  },

})
