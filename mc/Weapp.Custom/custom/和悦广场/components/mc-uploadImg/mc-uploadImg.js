// components/mc-uploadimg/mc-uploadimg.js
const common = require('../../utils/common.js')

Component({
  /**
   * 组件的属性列表
   */
  externalClasses: ['photo-item-class'],
  properties: {
    isCropper: {
      type: Boolean,
      value: false,
    },
    // 单次可选择图片数量
    imgCount: {
      type: [Number, String],
      value: 5,
    },
    /**
     * 选择图片之后是否立即上传
     * true，则每次上传完可通过uploadevent回调函数直接获取上传结果，无须最后一次调用getImgUrl
     * false, 则最后一次需要调用getImgUrl获取图片结果
     * */
    autoUpload: {
      type: Boolean,
      value: true,
    },
    // 是否需要校验图片
    needCheck: {
      type: Boolean,
      value: true,
    },
    // 短路劲前缀目录
    folder: {
      type: String,
      value: common.img_folder,
    },
    /**
     * 设置图片初始数据
     * [{
     *    path: '',         // 图片全地址
     *    filePath: '',     // 图片短地址
     * }]
     */
    initImgs: {
      type: Array,
      value: [],
      observer: function (val) {
        const { isCropper } = this.properties
        if (!isCropper) {
          if (val && val.length && !this.data.pics.length) {
            this.setData({
              pics: val,
            })
          }
          return
        }
        this.setData({
          pics: val,
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    pics: [],
    regeneratorRuntime: require('../../lib/runtime'),
  },

  /**
   * 组件的方法列表
   */
  methods: {
    /**
     * 通过方法设置图片初始数据
     * @params pics
     * [{
     *    path: '',         // 图片全地址
     *    filePath: '',     // 图片短地址
     * }]
     */
    initImg (option) {
      const { pics } = option
      this.setImgData(pics, true)
    },
    handleChange (pics) {
      let { baseFilePaths, folderFilePaths } = this.formatUploadResult(pics)
      this.triggerEvent('uploadevent', { pics, baseFilePaths, folderFilePaths })
    },
    deleteImg (e) {
      const { index } = e.target.dataset
      let { pics } = this.data
      pics.splice(index, 1)
      this.setData({ pics })
      this.handleChange(pics)
    },
    selectImg () {
      let { imgCount, pics } = this.data
      let count = imgCount - pics.length
      if (count == 0) return
      wx.chooseImage({
        count,
        sizeType: ['compressed'],
        sourceType: ['album', 'camera'],
        success: res => {
          if (this.properties.isCropper) {
            const { tempFilePaths } = res
            this.triggerEvent('uploadevent', { pics: tempFilePaths, baseFilePaths: tempFilePaths, folderFilePaths: tempFilePaths })
            return
          }
          wx.showLoading({
            title: '上传图片中',
            mask: true,
          })
          this.compressImage(res)
        },
      })
    },
    async autoUploadImg (path) {
      if (this.data.autoUpload) {
        try {
          let res = await common.getUploadImageData(path)
          if (this.data.needCheck) {
            try {
              await common.checkImageFit(res.fullPath)
            } catch (e) {
              wx.hideLoading()
              return
            }
          }
          this.setImgData([
            {
              path,
              filePath: res.filePath,
            },
          ])
        } catch (e) {
          wx.hideLoading()
          console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', e)
          return
        }
      } else {
        this.setImgData([
          {
            path,
            filePath: '',
          },
        ])
      }
    },
    async compressImage (res) {
      for (let i = 0, len = res.tempFiles.length; i < len; i++) {
        try {
          let wxFilePath = await common.getCompressWxImage(res.tempFiles[i])
          this.autoUploadImg(wxFilePath)
        } catch (e) {
          return
        }
      }
    },
    setImgData (currentPics, first = false) {
      let { pics } = this.data
      let newPics = first ? currentPics : pics.concat(currentPics)
      this.setData({
        pics: newPics,
      })
      this.handleChange(newPics)
    },
    imgPreview (e) {
      common.imgPreview(e)
    },
    formatUploadResult (pics) {
      let baseFilePaths = pics.map(item => item.filePath)
      let folderFilePaths = pics.map(item => `${this.data.folder}/${item.filePath}`)
      return { baseFilePaths, folderFilePaths }
    },
    getImgUrl () {
      return new Promise(async (resolve, reject) => {
        let { pics, needCheck } = this.data
        let isUploaded = pics.every(item => item.filePath !== '')
        if (!isUploaded) {
          for (let i = 0, len = pics.length; i < len; i++) {
            let item = pics[i]
            if (item.filePath === '') {
              try {
                let res = await common.getUploadImageData(item.path)
                if (needCheck) {
                  try {
                    await common.checkImageFit(res.fullPath)
                  } catch (e) {
                    reject()
                    return
                  }
                }
                item.filePath = res.filePath
              } catch (e) {
                reject()
                return
              }
            }
          }
        }

        this.setData({
          pics,
        })

        let { baseFilePaths, folderFilePaths } = this.formatUploadResult(pics)

        resolve({
          baseFilePaths,
          folderFilePaths,
        })
      })
    },
  },
})
