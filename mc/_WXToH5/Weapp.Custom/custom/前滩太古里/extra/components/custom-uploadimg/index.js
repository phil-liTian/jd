import common from '../../../utils/common.js'
Component({
  options: {
    addGlobalClass: true,
  },
  properties: {
    imgCount: {
      type: Number,
      value: 5,
    },
    initImgs: {
      type: Array,
      value: [],
      observer: function(val) {
        if (val && val.length && !this.data.pics.length) {
          this.setData({
            pics: val,
          })
        }
      },
    },
  },
  data: {
    pics: [],
  },
  ready() {},

  methods: {
    imgPreview(e) {
      common.imgPreview(e)
    },
    deleteImg(e) {
      const { index } = e.currentTarget.dataset
      let { pics } = this.data
      pics.splice(index, 1)
      this.setData({ pics: this.data.pics })
      this.triggerEvent('uploadImg', this.data.pics)
    },
    selectImg() {
      let { imgCount, pics } = this.data
      let count = imgCount - pics.length
      if (count === 0) return
      wx.chooseImage({
        count,
        sizeType: ['compressed'],
        sourceType: ['album', 'camera'],
        success: res => {
          console.log('微信地址', res)
          this.compressImage(res)
        },
      })
    },
    async compressImage(res) {
      for (let i = 0, len = res.tempFiles.length; i < len; i++) {
        try {
          let wxFilePath = await common.getCompressWxImage(res.tempFiles[i])
          this.autoUploadImg(wxFilePath)
        } catch (e) {
          return
        }
      }
    },
    setWxImageToBase64Url(tempFilePath) {
      if (wx.getFileSystemManager) {
        let fileType = this.getImageFileType(tempFilePath)
        return [`data:image/${fileType};base64,${wx.getFileSystemManager().readFileSync(tempFilePath, 'base64')}`]
      } else {
        return ''
      }
    },
    getImageFileType(filepath) {
      let lastIndex = filepath.lastIndexOf('.')
      if (lastIndex != -1) {
        let fileType = filepath
          .substring(lastIndex)
          .toLowerCase()
          .replace('.', '')
        if (fileType == 'jpg') fileType = 'jpeg'
        return fileType
      } else {
        return 'png'
      }
    },

    async autoUploadImg(path) {
      let base64 = this.setWxImageToBase64Url(path)
      console.log('base64', base64)
      if (!base64) return
      const params = {
        MallID: getApp().globalData.mallId,
        File: base64[0],
      }
      common.invokeAPI(`${getApp().globalData.domain}api/taikooli/channelcode/UploadFile`, params, {
        successCallback: res => {
          console.log('url', res)
          const url = res.d
          const pics = this.data.pics
          pics.push({
            path: url,
          })
          this.setData({
            pics,
          })
          this.triggerEvent('uploadImg', this.data.pics)
        },
        errorCallback: error => {
          common.showToast(error.e)
        },
      })
    },
  },
})
