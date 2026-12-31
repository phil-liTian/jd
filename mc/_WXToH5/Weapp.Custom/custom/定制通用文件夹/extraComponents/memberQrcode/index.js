import baseBehavior from '../../utils/behavior/baseBehavior'
import {mallCardGet} from '../../extra/apis/userApi'

Component({
  behaviors: [baseBehavior],
  data: {
    codeJson: {
      codeHide: true,
      cardTitle: '',
      codeDisable: false,
      qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
    },
  },
  pageLifetimes: {
    // 页面隐藏时清除定时器
    hide () {
      if (this.data.setListInterval) {
        clearInterval(this.data.setListInterval)
        this.data.setListInterval = null
      }
    },
    
  },
  methods: {
    codeClose () {
      clearInterval(this.data.setListInterval)
      this.setData({
        'codeJson.qrCodeShowLoading': false,
        'codeJson.codeHide': true,
      })
    },
    getMallCardNew () {
      this.getMallCard()
    },
    openQrcode () {
      this.setData({  
        'codeJson.codeHide': false,
      })
      this.getMallCard()
    },
    getMallCard: function (e) {
      this.setData({
        'codeJson.qrCodeShowLoading': true,
      })
      mallCardGet({
        IsDynamicCode: true,
      }).then((res) => {
        if (res.m !== 1) {
          this.setData({
            'codeJson.qrCodeShowLoading': false,
          })
          return
        }
        const data = res.d
        let barCode = encodeURIComponent(data.BarCode)
        let qrCode = encodeURIComponent(data.QrCode)
        let barCodeUrl = data.BarCode
        let qrCodeUrl = data.QrCode
        const {domain, mallId} = getApp().globalData
        this.setData({
          codeJson: {
            ...data,
            cardNo: data.CardNo,
            cardTitle: data.CardTitle,
            RefreshTime: data.RefreshTime,
            VerificationCode: data.VerificationCode,
            barCodeUrl: barCodeUrl ? `${domain}a/home/${mallId}/service/CreateBarCode?code=${barCode}&w=710&h=140` : '',
            qrCodeUrl: qrCodeUrl ? `${domain}a/home/${mallId}/service/CreateQrCode?code=${qrCode}&w=440&h=440`: '',
            codeHide: false,
            qrCodeShowLoading: false,
          },
        })
        if (data.RefreshTime > 0) {
          clearInterval(this.data.setListInterval)
          this.data.setListInterval = setInterval(() => {
            this.getMallCard(e)
          }, data.RefreshTime * 1000)
        }
      }).catch(() => {
        this.setData({
          'codeJson.qrCodeShowLoading': false,
        })
      })

    },

  },

})
