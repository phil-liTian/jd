import baseBehavior from '../../../../utils/behavior/baseBehavior'
import {getMemberCode} from '../../../../extra/apis/vicReservation'
Component({
  behaviors: [baseBehavior],
  properties: {
    orderNo: {
      type: String,
    },
  },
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
      getMemberCode({
        IsDynamicCode: true,
      }).then((res) => {
        if (res.m !== 1) {
          this.setData({
            'codeJson.qrCodeShowLoading': false,
          })
          return
        }
        const data = res.d.data
        let qrCode = encodeURIComponent(data.qrCode)
      
        const {domain, mallId} = getApp().globalData
        this.setData({
          codeJson: {
            ...data,
            cardNo: data.CardNo,
            cardTitle: data.CardTitle,
            RefreshTime: data.validSecs,
            qrCodeUrl: `${domain}a/home/${mallId}/service/CreateQrCode?code=${qrCode}&w=440&h=440`,
            codeHide: false,
            qrCodeShowLoading: false,
          },
        })
        if (data.validSecs > 0) {
          clearInterval(this.data.setListInterval)
          this.data.setListInterval = setInterval(() => {
            this.getMallCard(e)
          }, data.validSecs * 1000)
        }
      }).catch(() => {
        this.setData({
          'codeJson.qrCodeShowLoading': false,
        })
      })

    },

  },

})
