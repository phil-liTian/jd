const common = require('../../../../../../utils/common.js')

// 预约结果弹框。逻辑对齐 views/content/rent/ReserveResult 结果页：
// 成功时按 OrderNo 查 LeaseResult 拿二维码与领取提示，Status 为 6（待领取）时倒计时，
// 非 6 直接进订单列表；失败时展示接口返回的错误文案。
Component({
  properties: {
    // 订单列表默认落在「待提货」标签，与 leaseOrderList 的 tabDatas 配置一致
    orderTabStatus: {
      type: String,
      value: '7',
    },
  },

  data: {
    visible: false,
    isSuccess: true,
    orderInfo: '',
    qrUrl: '',
    errMsg: '',
    h: '0',
    m: '0',
    s: '0',
    hasEnd: false,
  },

  lifetimes: {
    detached () {
      this._clearCountdown()
    },
  },

  pageLifetimes: {
    hide () {
      this._clearCountdown()
    },
  },

  methods: {
    preventTouchMove () {
      // 空函数，阻止弹框下方页面滚动
    },

    // 预约成功：拉取结果详情后展示弹框
    showSuccess (orderNo) {
      if (common.isNullOrEmpty(orderNo)) {
        common.showToast('预约信息有误，请重试')
        return
      }
      const postData = {
        MallID: getApp().globalData.mallId,
        OrderNo: orderNo,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Lease/LeaseResult`, postData, {
        successCallback: res => {
          const orderInfo = res.d
          // Status 6 为待领取，其余状态与结果页一致，直接进订单列表
          if (orderInfo.Status != 6) {
            this.goOrderList()
            return
          }
          this.setData({
            visible: true,
            isSuccess: true,
            orderInfo,
            qrUrl: `${getApp().globalData.domain}a/custom/Common/QrCode?qr=${orderInfo.OrderNo}&w=120&h=120`,
            hasEnd: false,
          })
          this._countdown(orderInfo.TakeTime)
        },
      })
    },

    // 预约失败：复用结果页的错误文案展示
    showFailure (message) {
      this._clearCountdown()
      this.setData({
        visible: true,
        isSuccess: false,
        errMsg: message || '',
      })
    },

    close () {
      this._clearCountdown()
      this.setData({ visible: false })
      this.triggerEvent('close')
    },

    goHome () {
      this._clearCountdown()
      this.setData({ visible: false })
      common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/Index`, 'reLaunch')
    },

    goOrderList () {
      this._clearCountdown()
      this.setData({ visible: false })
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/LeaseOrdersList`
      common.goRoutePage(`${url}?tabStatus=${this.data.orderTabStatus}`, 'redirectTo')
    },

    _clearCountdown () {
      if (this._countdownTimer) {
        clearTimeout(this._countdownTimer)
        this._countdownTimer = null
      }
    },

    // 倒计时算法与 ReserveResult / payresult 结果页保持一致
    _countdown (end) {
      this._clearCountdown()
      if (common.isNullOrEmpty(end)) {
        this.setData({ hasEnd: true })
        return
      }
      const endTime = +new Date(end.replace(/-/g, '/'))
      const leftTime = parseInt((endTime - +new Date()) / 1000)
      const s = leftTime % 60
      const m = parseInt((leftTime / 60) % 60)
      const h = parseInt((leftTime / 3600) % 24)
      if (h <= 0 && m <= 0 && s <= 0) {
        this.setData({ h: 0, m: 0, s: 0 })
        return
      }
      this.setData({ h, m, s })
      this._countdownTimer = setTimeout(() => {
        this._countdown(end)
      }, 1000)
    },
  },
})
