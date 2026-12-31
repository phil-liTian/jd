// components/mc-camera/mc-camera.js
var common = require('../../../utils/common.js')

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,
      observer(newVal, oldVal) {
        if (newVal) {
          this.getMallCard()
        }
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    isShow: false,
    codeJson: {
      barCodeUrl: '', //会员卡条形码
      qrCodeUrl: '', //会员卡二维码
      cardNo: '', //卡号
      qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
    },
  },

  pageLifetimes: {
    show() {},
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //展示二维码、条形码
    getMallCard: function() {
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      let that = this
      common.invokeAPI(getApp().globalData.domain + 'api/user/MallCard/Get', postData, {
        successCallback: function(res) {
          let data = res.d
          if (data != null) {
            let barCode = encodeURIComponent(data.BarCode)
            let qrCode = encodeURIComponent(data.QrCode)
            let barCodeUrl = data.BarCode
            let qrCodeUrl = data.QrCode
            if (!common.isNullOrEmpty(barCode)) {
              barCodeUrl = getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId + '/service/CreateBarCode?code=' + barCode + '&w=710&h=140'
            }
            if (!common.isNullOrEmpty(qrCode)) {
              qrCodeUrl = getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId + '/service/CreateQrCode?code=' + qrCode + '&w=440&h=440'
            }

            let codeJson = that.data.codeJson
            codeJson.barCodeUrl = barCodeUrl
            codeJson.qrCodeUrl = qrCodeUrl
            codeJson.cardNo = data.CardNo
            codeJson.RefreshTime = common.isNullOrEmpty(data.RefreshTime) ? 0 : data.RefreshTime
            codeJson.VerificationCode = data.VerificationCode
            that.setData({
              codeJson: codeJson,
              isShow: true,
            })

            if (data.RefreshTime > 0) {
              clearInterval(that.data.setListInterval)
              var setListInterval = setInterval(function() {
                that.getMallCardNew()
              }, data.RefreshTime * 1000)
              that.setData({
                setListInterval: setListInterval,
              })
            }
          }
        },
        errorCallback: function(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    //关闭二维码，条形码
    codeClose: function() {
      let codeJson = this.data.codeJson
      codeJson.codeHide = true
      this.setData({
        codeJson: codeJson,
        isShow: false,
      })
      clearInterval(this.data.setListInterval)
    },
    getMallCardNew: function() {
      let codeJson = this.data.codeJson
      codeJson.qrCodeShowLoading = true
      this.setData({
        codeJson: codeJson,
      })
      setTimeout(() => {
        let codeJson = this.data.codeJson
        codeJson.qrCodeShowLoading = false
        this.setData({
          codeJson: codeJson,
        })
      }, 500)
      this.getMallCard()
    },
  },
})
