// index.js
Component({
  properties: {
    pageStatus: {
      type: Number,
      value: 0,
      observer(newVal, oldVal) {
        this.setData({
          pagestatus: newVal,
        })
        if (newVal > 2 || newVal == 1.1) {
          this.setData({
            previewImage: '',
          })
        }
      }
    },
  },
  data: {
    src: '',
    showCamera: false,
    showErrorDialog: false,
    barStyle: 'width: 50%;',
    size: 'large',
    navigationBarHeight: (0 + 44),
    statusBarHeight: 0,
    previewImage: '',
    pagestatus: 0,
    bottomSet: 124,
    photoGuideStyle: true,
    photoGuideStyleTimeout: false,
    isCameraInit: false,
  },
  ready() {
    let { statusBarHeight, windowWidth, windowHeight, safeArea } = wx.getWindowInfo()
    statusBarHeight = statusBarHeight || 44
    this.setData({
      statusBarHeight,
      navigationBarHeight: statusBarHeight + 44
    })
    const picTrueHeight = Math.floor(1320/(670/windowWidth))
    const setheight = Math.floor(160/(670/windowWidth))
    if(picTrueHeight + statusBarHeight + 44 > safeArea.bottom) {
      this.setData({
        bottomSet: picTrueHeight + statusBarHeight + 44 - safeArea.bottom + setheight
      })
    }else {
      this.setData({
        bottomSet: setheight
      })
    }
    // setTimeout(() => {
    //   this.setData({photoGuideStyle: false, photoGuideStyleTimeout: true})
    // }, 3000)
  },
  methods: {
    photoGuide() {
      this.setData({
        photoGuideStyle: !this.data.photoGuideStyle
      })
    },
    backHome() {
      common.goHomePage()
    },
    back() {
      this.triggerEvent('closecamera')
      this.setData({
        showCamera: false,
        previewImage: '',
        isCameraInit: false
      })
    },
    stopPageScroll() {
      return;
    },
    initdone() {
      this.setData({isCameraInit: true})
    },
    handleConfirm() {
      wx.authorize({
        scope: 'scope.camera',
        success: () => {
          this.triggerEvent('successcamera')
          this.setData({
            showCamera: true,
          })
        },
        fail: () => {
          this.triggerEvent('closecamera')
          this.triggerEvent('erroracmera')
        },
      })
    },
    reShowCamera() {
      this.setData({
        showCamera: true,
      })
    },
    checkCameraPermission() {
      wx.getSetting({
        success: (res) => {
          if (res.authSetting['scope.camera']) {
            this.setData({
              showCamera: true,
            })
          } else {
            this.handleConfirm()
          }
        },
        fail: () => {
          console.log('获取权限失败！')
        },
      })
    },
    takePhoto() {
      if(this.data.pagestatus === 2) return
      const ctx = wx.createCameraContext()
      ctx.takePhoto({
        quality: 'high',
        success: (res) => {
          this.setData({
            previewImage: res.tempImagePath,
            isCameraInit: false
          })
          this.triggerEvent('endcamera', res)
        },
        fail: (error) => {
          this.triggerEvent('closecamera')
          wx.showToast({
            title: error || '拍照失败',
            icon: 'none',
          })
        },
      })
    },
    error(e) {
      console.log(e)
    }
  },
})