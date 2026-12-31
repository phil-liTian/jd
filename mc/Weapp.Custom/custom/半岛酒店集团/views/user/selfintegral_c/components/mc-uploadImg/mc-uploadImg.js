// components/mc-uploadimg/mc-uploadimg.js
const common = require('../../../../../utils/common.js')
import { getCompressWxMedia, checkImageFit, getKB } from './utils'
import { uploadFile, uploadTask, uploadImage } from '../../../../../extra/apis/upload'
Component({
  externalClasses: ['photo-item-class'],
  properties: {
    defaultUrl: {
      type: String,
    },
    // 单次可选择图片数量
    imgCount: {
      type: [Number, String],
      value: 9,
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
        if (val && val.length && !this.data.pics.length) {
          this.setData({
            pics: val?.map(n => ({
              path: n.path || n,
              filePath: n.filePath || n,
            })) || [],
          })
        }
      },
    },
  },
  /**
   * 组件的初始数据
   */
  data: {
    showTypePanel: false,
    pics: [],
    regeneratorRuntime: require('../../../../../lib/runtime'),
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
      const { index, type } = e.currentTarget.dataset
      let { pics } = this.data
      pics.splice(index, 1)
      this.setData({ pics })
      if (type !== 'image') {
        this.setData({
          hasVideo: false,
        })
      }
      this.handleChange(pics)
    },
    selectHandler (e) {
      const { type } = e.currentTarget.dataset
      let { imgCount, pics, uploadVideoSwitch, hasVideo} = this.data
      let count = imgCount - pics.length
      if (count === 0) {
        return
      }
      wx.showLoading({
        title: '上传中',
        mask: true,
      })
      wx.chooseMedia({
        count: hasVideo || type === 'video' ? 1 : count,
        sizeType: ['compressed'],
        sourceType: [type === 'image' && 'album', type === 'video' && 'album', type === 'camera' && 'camera'].filter(Boolean),
        mediaType: type ? (type === 'camera' ? [(uploadVideoSwitch && pics.length === 0 && 'mix') || 'image'] : [type]) : ['image', 'video'],
        success: res => {
          const {tempFiles} = res
          const videoItem = res.tempFiles.find(n => n.fileType === 'video')
          this.compressMedia(videoItem ? [videoItem] : tempFiles)
        },
        fail () {
          wx.hideLoading()
        },

      })
    },
    async compressMedia (tempFiles) {
      const originLength = this.data?.pics?.length
      const list = []
      for (let i = 0, len = tempFiles.length; i < len; i++) {
        const item = tempFiles[i]
        wx.showLoading({
          mask: true,
        })
        try {
          if (item.fileType === 'image') {
            let wxFilePath = await getCompressWxMedia(item)
            const imgPromise =  this.autoUploadImg(wxFilePath,item,originLength + i)
         
            list.push(imgPromise)
          } else {
            // thumbTempFilePath
            const { duration, size } = item
            if (duration > 60 * 5) {
              common.showToast('该视频过长')
              return
            }
            if (size > getKB(1024 * 400)) {
              common.showToast('该视频过大')
              return
            }
            let wxFilePath = await getCompressWxMedia(item)
            await this.autoUploadVideo(wxFilePath, item, i)
            wx.hideLoading()
          }
        } catch (e) {
          return
        }
      }
      Promise.all(list).then(() => {
        wx.hideLoading()
      })
    },
    async autoUploadVideo (path, item, i) {
      wx.showLoading({
        title: '上传中',
        mask: true,
      })
      // eslint-disable-next-line require-await
      const promise = new Promise(async (resolve, reject) => {
        uploadFile(path, {
          folder: 'sp_mall',
        })
          .then(res => {
            if(res.err) {
              reject(res)
            }else {
              resolve(res)
            }
          })
          .catch(error => {
            // console.log('%c ===>上传视频出错:', 'font-size:20px;color:#5c5c;', error)
            reject(error)
          })
        uploadTask?.onProgressUpdate(res => {
          wx.showLoading({
            title: `已上传${res.progress}%`,
            mask: true,
          })
        })
      })
      const { fileType: type, width, height, thumbTempFilePath } = item

      try {
        const [res, resImage] = await Promise.all([
          promise,
          (async () => {
            return await uploadImage(thumbTempFilePath, {
              folder: 'sp_mall',
            })
          })(),
        ])
        wx.hideLoading()
        
        this.setImgData(
          {
            path,
            type,
            filePath: `${res.filePath}?width=${width}&height=${height}&poster=${encodeURIComponent(resImage.fullPath?.replace(/\./g, ';;;;;'))}`,
          },
          false,
          i
        )
        this.setData({
          hasVideo: true,
        })
        if (this.data.needCheck) {
          try {
            await checkImageFit(resImage.fullPath)
            // eslint-disable-next-line no-empty
          } catch (e) {}
        }
      } catch (error) {
        wx.hideLoading()
        common.showToast('上传失败，请重新上传')
      }
    },
    async autoUploadImg (path, item, i) {
      if (this.data.autoUpload) {
        try {
          let res = await uploadImage(path, {
            folder: 'sp_mall',
          })
          if (this.data.needCheck) {
            try {
              await checkImageFit(res.fullPath)
            } catch (e) {
              wx.hideLoading()
              return
            }
          }
          const { width, height } = await wx.getImageInfo({src: path})
          this.setImgData(
            {
              path,
              type: item.fileType,
              filePath: `${res.filePath}?width=${width}&height=${height}`,
            },
            false,
            i
          )
        } catch (e) {
          console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', e)
          wx.hideLoading()
        }
      } else {
        this.setImgData(
          {
            path,
            type: item.fileType,
            filePath: '',
          },
          false,
          i
        )
      }
    },
    setImgData (currentPics, first = false, i) {
      let { pics } = this.data
      let newPics = pics
      if (first) {
        newPics = first
      } else {
        if (i || i === 0) {
          newPics[i] = currentPics
        } else {
          newPics.push(currentPics)
        }
      }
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
                wx.hideLoading()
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
