import common from '../common'
import { getCurrentReserveOrder, cancelOrder, getCancelResons, unLock } from '../../../extra/apis/park/index'
Component({
  behaviors: [],
  properties: {
    
  },
  data: {
    showConfirmModal: false,
    showUnLockFail: false,
    unlockFailMsg: '',
    // 选中的撤销原因
    CancelReason: '',
    showPopupSelect: false,
    CancelReasonList: <any []>[],
    currentReserveOrder: <any>null,
    time: 0,
    showReserveTimeType: true, //true预约时间倒计时，false保留时间倒计时
    showCancelBtn: true, //可取消状态
    timer: <number|null>null,
  },
  lifetimes: {
    created() {

    },
    attached() {

    },
    moved() {

    },
    detached() {
      this.data.timer && clearInterval(this.data.timer)
    },
  },
  methods: {
    // 选中的撤销原因
    changeSelect(e) {
      this.setData({
        CancelReason: e.detail,
      })
    },
    closePopup() {
      this.setData({ 
        showPopupSelect: false,
        showConfirmModal: false,
        showUnLockFail: false,
      })
    },
    getCurrentReserveOrder() {
      getCurrentReserveOrder()
        .then((res:any) => {
          let time = 0
          if (res?.d?.reserveInTime) {
            let reserveInTime = res.d.reserveInTime.replace(/(.*)年(.*)月(.*)日(.*)/g, "$1/$2/$3$4:00")
            time = +new Date(reserveInTime) - +new Date()
          }
          this.setData({
            time,
            currentReserveOrder: res?.d || null
          })
          this.triggerEvent('setCurrentOrder', res?.d ? true : false)
          this.setCanCancelTime()
          if (time <= 0) {
            this.setExpiredTime()
          }
          if (res?.d?.isUnLock) {
            this.startTimer()
          }
        })
        .catch(() => {
          this.data.timer && clearInterval(this.data.timer)
          this.setData({
            currentReserveOrder: null,
          })
          this.triggerEvent('setCurrentOrder', false)
        })
      
    },
    setExpiredTime() {
      if (this.data.currentReserveOrder?.expiredTime) {
        let expiredTime = this.data.currentReserveOrder.expiredTime.replace(/-/g, "/")
        let time = +new Date(expiredTime) - +new Date()
        this.setData({
          time,
          showReserveTimeType: false,
        })
      }

    },
    countDownStart() {
      this.init()
    },
    setCanCancelTime() {
      if (this.data.currentReserveOrder?.canCancelTime) {
        let canCancelTime = this.data.currentReserveOrder.canCancelTime.replace(/-/g, "/")
        this.setData({
          showCancelBtn: +new Date(canCancelTime) - +new Date() > 0,
        })
      }
    },
    async getCancelResons() {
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
          })
        })
      }
    },
    init() {
      this.getCurrentReserveOrder()
    },
    showUnLockConfirm() {
      this.setData({ showConfirmModal: true })
    },
    unLock() {
      const data = {
        ID: this.data.currentReserveOrder?.id
      }
      unLock(data)
      .then(() => {
        common.showToast("已开锁", 'success')
        this.closePopup()
        this.init()
      })
      .catch(err => {
        wx.hideLoading()
        this.setData({
          showUnLockFail: true,
          unlockFailMsg: err?.e || '网络不稳定，请重新点击开锁',
        })
      })
    },
    startTimer() {
      this.data.timer && clearInterval(this.data.timer)
      this.data.timer = setInterval(() => {
        getCurrentReserveOrder(false)
          .catch(() => {
            this.init()
            this.data.timer && clearInterval(this.data.timer)
          })
      }, 2000)
    },
    showPopup() {
      this.setData({ showPopupSelect: true })
    },
    async cancelOrder() {
      if (!this.data.CancelReason) return
      const data = {
        CancelReason: this.data.CancelReason,
        OrderID: this.data.currentReserveOrder?.id
      }
      await cancelOrder(data)
      common.showToast("取消成功", 'success')
      this.closePopup()
      this.init()
    },
    //导航第三方小程序
    gotother:function(e){
      wx.navigateToMiniProgram({
        appId: 'wx8673e520cc395615',
        path: `pages/map/map?placetype=2&shopid=${e.currentTarget.dataset.shopid}`,
        extra: {},
        success() {
          console.log("成功跳转第三方小程序")
        },
        fail: function() {
          common.showToast('跳转小程序失败')
        },
      })
    },
  },
  ready() {
    this.getCancelResons()
  },
});