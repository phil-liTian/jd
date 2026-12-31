Component({
  properties: {
    isShow: {
      type: Boolean,
      value: false,
      observer (value) {
        this.setData({
          showCamera: value,
          showComp: value,
        })
      },
    },
    historyUrl: {
      type: String,
      value: '',
    },
  },
  data: {
    flashMode: 'auto',
    showCamera: false,
    showComp: false,
    guideImage: 'https://i1.mallcoo.cn/sp_mall/8ce9x317-a2ce-4c3b-b015-9fd0b0fcf22f.png',
    cameraAiIcon: 'https://i1.mallcoo.cn/sp_mall/81e6c98f-e2c4-44ec-84f5-369e77d9eb40.png',
    flashIcon: 'https://i1.mallcoo.cn/sp_mall/89e3ca39-772d-4c3f-85e1-9c8e4579eb11.png',
    backIcon: 'https://i1.mallcoo.cn/sp_mall/80edcf78-307a-47d1-b08b-7777902dc63a.png',
    albumIcon: 'https://i1.mallcoo.cn/sp_mall/88e5c3d4-c1ec-43eb-afed-0667ac1a6e71.png',
  },
  methods: {
    onClose () {
      this.setData({ showComp: false })
      this.triggerEvent('close')
    },

    onTakePhoto () {
      const ctx = wx.createCameraContext()
      ctx.takePhoto({
        quality: 'high',
        success: (res) => {
          this.triggerEvent('photo', { tempImagePath: res.tempImagePath })
          this.onClose()
        },
        fail: () => {
          wx.showToast({ title: '拍照失败，请重试', icon: 'none' })
        },
      })
    },

    onChooseAlbum () {
      wx.chooseMedia({
        count: 1,
        mediaType: ['image'],
        sourceType: ['album'],
        success: (res) => {
          const tempImagePath = res.tempFiles[0].tempFilePath
          this.triggerEvent('photo', { tempImagePath })
          this.onClose()
        },
      })
    },

    onToggleFlash () {
      const { flashMode } = this.data
      const modeMap = { off: 'on', on: 'off', auto: 'torch', torch: 'auto' }
      this.setData({ flashMode: modeMap[flashMode] || 'off' })
    },

    onCameraError () {
      wx.showToast({ title: '相机启动失败', icon: 'none' })
    },

    onHistory () {
      const { historyUrl } = this.data
      this.triggerEvent('history', { url: historyUrl })
    },
  },
})
