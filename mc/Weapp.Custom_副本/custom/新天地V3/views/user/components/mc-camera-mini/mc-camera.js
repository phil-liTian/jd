
var common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

Component({
  properties: {
    // 是否显示相机
    isShow: {
      type: Boolean,
      value: false,
      observer: function (value) {
        this.setData({
          showCamera: value,
          showComp: value
        })
      }
    },
  },
  data: {
    // 闪光灯模式：off | on | auto | torch
    flashMode: 'auto',
    showCamera: false,
    showComp: false,
  },
  methods: {
    // 关闭相机，通知父组件
    onClose() {
      this.setData({showComp: false})
      this.triggerEvent('close')
    },

    // 拍照
    onTakePhoto() {
      const ctx = wx.createCameraContext()
      ctx.takePhoto({
        quality: 'high',
        success: (res) => {
          this.triggerEvent('photo', { tempImagePath: res.tempImagePath })
          this.onClose()
        },
        fail: (err) => {
          console.error('拍照失败', err)
          wx.showToast({ title: '拍照失败，请重试', icon: 'none' })
        },
      })
    },

    // 相册选取
    onChooseAlbum() {
      wx.chooseMedia({
        count: 1,
        mediaType: ['image'],
        sourceType: ['album'],
        success: (res) => {
          const tempImagePath = res.tempFiles[0].tempFilePath
          this.triggerEvent('photo', { tempImagePath })
          this.onClose()
        },
        fail: (err) => {
          console.error('选取相册失败', err)
        },
      })
    },

    // 切换闪光灯
    onToggleFlash() {
      const modeMap = { off: 'on', on: 'off', auto: 'torch', torch: 'auto' }
      const next = modeMap[this.data.flashMode] || 'off'
      this.setData({ flashMode: next })
    },

    // camera 错误处理
    onCameraError(e) {
      console.error('camera error', e.detail)
      wx.showToast({ title: '相机启动失败', icon: 'none' })
    },
  },
  ready() {},
})