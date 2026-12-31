import { getMallCard } from '../../../../extra/apis/user/index'
const common = require('../../../../utils/common.js')

Component({
  properties: {
    isShow: {
      type: Boolean,
      value: false,
      observer(val) {
        if (val) {
          this.fetchQrCode()
        } else {
          this.clearTimer()
        }
      }
    },
    cardNo: {
      type: String,
      value: ''
    },
    cardTitle: {
      type: String,
      value: ''
    }
  },

  data: {
    qrCodeUrl: '',
    verificationCode: '',
    refreshTime: 0,
    loading: true
  },

  lifetimes: {
    detached() {
      this.clearTimer()
    }
  },

  methods: {
    fetchQrCode() {
      const { domain, mallId } = getApp().globalData
      this.setData({ loading: true })

      getMallCard()
        .then((res) => {
          const data = (res && res.d) || {}
          const { QrCode, VerificationCode, RefreshTime } = data

          // 生成二维码图片 URL
          let qrCodeUrl = QrCode || ''
          if (QrCode) {
            const encoded = encodeURIComponent(QrCode)
            qrCodeUrl = `${domain}a/home/${mallId}/service/CreateQrCode?code=${encoded}&w=440&h=440`
          }

          this.setData({
            qrCodeUrl,
            verificationCode: VerificationCode || '',
            refreshTime: common.isNullOrEmpty(RefreshTime) ? 0 : RefreshTime,
            loading: !qrCodeUrl
          })

          // 自动刷新
          if (RefreshTime > 0) {
            this.startTimer()
          }
        })
        .catch(() => {
          this.setData({ loading: false })
        })
    },

    onQrLoad() {
      this.setData({ loading: false })
    },

    onCopyCardNo() {
      const raw = (this.data.cardNo || '').replace(/\s/g, '')
      if (!raw) return
      wx.setClipboardData({
        data: raw,
        success() {
          wx.showToast({ title: '已复制卡号', icon: 'success' })
        }
      })
    },

    startTimer() {
      this.clearTimer()
      this._timer = setInterval(() => {
        this.fetchQrCode()
      }, this.data.refreshTime * 1000)
    },

    clearTimer() {
      if (this._timer) {
        clearInterval(this._timer)
        this._timer = null
      }
    },

    onClose() {
      this.clearTimer()
      this.triggerEvent('close')
    }
  }
})
