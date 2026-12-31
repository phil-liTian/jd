import common from '../../../../utils/common'

Component({
  properties: {
    examplePhoto: {
      type: String,
    },
  },
  data: {
    canUserCamera: true,
    isCameraReady: true,
    isShowExplainImage: false,
  },
  ready () {
    
    this.setData({
      mallId: getApp().globalData.mallId,
    })
  },
  observers: {
    isShowSelectedPopup (value) {
      if(value) {
        if (!wx.getStorageSync('onceShowTakePhoto_popup')) {
          this.setData({
            isShowExplainImage: true,
          })
          wx.setStorageSync('onceShowTakePhoto_popup', '1')
        }
      }
    },
  },
  methods: {
    takePhoto ({currentTarget:{dataset: {
      source,
    }}}) {
      if (source === 'takePhoto') {
        common.showToast('请授权摄像头')
        return
      }
      this.triggerEvent('handler', source)
    },
    show () {
      this.setData({
        canUserCamera: true,
        isShowSelectedPopup: true,
      })
    },
    closeExplainImage () {
      this.setData({
        isShowExplainImage: false,
      })
    },
    showExplainImage () {
      this.setData({
        isShowExplainImage: true,
      })
    },
    closeRulePopup () {
      this.setData({
        isShowExplainImage: false,
        isShowSelectedPopup: false,
      })
    },
    close () {
      this.closeRulePopup()
    },
    cameraRefuse (e) {
      this.setData({
        canUserCamera: false,
      })
      console.error(e)
    },
    cameraReady () {
      console.log(1111)
      this.setData({
        isCameraReady: true,
      })
    },
    openSetting () {
      wx.openSetting({
        success: () => {
          wx.authorize({
            scope: 'scope.camera',
            success: () => {
              this.setData({
                canUserCamera: true,
              })
            },
          })
        },
      })
    },
  },
})