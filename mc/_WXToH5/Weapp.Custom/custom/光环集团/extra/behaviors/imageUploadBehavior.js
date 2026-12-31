/**
 * 图片上传 Behavior
 * 封装图片选择、压缩、上传逻辑,支持各页面灵活使用
 */
const common = require('../../utils/common.js')
const { uploadImage: uploadImageApi } = require('../apis/upload')

module.exports = Behavior({
  methods: {
    /**
     * 选择并上传单张图片
     * @returns {Promise<{path: string, filePath: string}>}
     */
    chooseAndUploadSingleImage() {
      return new Promise((resolve, reject) => {
        wx.chooseMedia({
          count: 1,
          mediaType: ['image'],
          sourceType: ['album', 'camera'],
          success: async (res) => {
            try {
              const tempPath = res.tempFiles[0].tempFilePath
              wx.showLoading({ title: '上传中...', mask: true })
              // 压缩图片
              const compressedPath = await common.getCompressWxImage({
                path: tempPath,
                size: res.tempFiles[0].size
              })
              // 上传图片
              const uploadRes = await uploadImageApi(compressedPath, { folder: 'sp_mall' })
              wx.hideLoading()
              if (uploadRes.err) {
                throw new Error(uploadRes.err)
              }
              resolve({
                path: compressedPath,        // 临时路径
                filePath: uploadRes.filePath, // 服务器短路径
                fullPath: uploadRes.fullPath  // 服务器完整路径
              })
            } catch (e) {
              wx.hideLoading()
              reject(e)
            }
          },
          fail: reject
        })
      })
    },

    /**
     * 选择并上传多张图片
     * @param {number} count 最多选择数量
     * @returns {Promise<Array<{path: string, filePath: string}>>}
     */
    chooseAndUploadMultipleImages(count = 9) {
      return new Promise((resolve, reject) => {
        wx.chooseMedia({
          count,
          mediaType: ['image'],
          sourceType: ['album', 'camera'],
          success: async (res) => {
            try {
              const results = []
              wx.showLoading({ title: '上传中...', mask: true })
              for (const file of res.tempFiles) {
                // 压缩图片
                const compressedPath = await common.getCompressWxImage({
                  path: file.tempFilePath,
                  size: file.size
                })
                // 上传图片
                const uploadRes = await uploadImageApi(compressedPath, { folder: 'sp_mall' })
                if (uploadRes.err) {
                  throw new Error(uploadRes.err)
                }
                results.push({
                  path: compressedPath,
                  filePath: uploadRes.filePath,
                  fullPath: uploadRes.fullPath
                })
              }
              wx.hideLoading()
              resolve(results)
            } catch (e) {
              wx.hideLoading()
              reject(e)
            }
          },
          fail: reject
        })
      })
    },

    /**
     * 仅上传图片(不选择)
     * @param {string} tempPath 临时文件路径
     * @returns {Promise<{filePath: string, fullPath: string}>}
     */
    uploadImage(tempPath) {
      return new Promise(async (resolve, reject) => {
        try {
          wx.showLoading({ title: '上传中...', mask: true })
          // 先压缩
          const compressedPath = await common.getCompressWxImage({ path: tempPath })
          // 再上传
          const uploadRes = await uploadImageApi(compressedPath, { folder: 'sp_mall' })
          wx.hideLoading()
          if (uploadRes.err) {
            throw new Error(uploadRes.err)
          }
          resolve({
            path: compressedPath,
            filePath: uploadRes.filePath,
            fullPath: uploadRes.fullPath
          })
        } catch (e) {
          wx.hideLoading()
          reject(e)
        }
      })
    },

    /**
     * 上传多张图片(不选择)
     * @param {Array<string>} tempPaths 临时文件路径数组
     * @returns {Promise<Array<{filePath: string, fullPath: string}>>}
     */
    async uploadMultipleImages(tempPaths) {
      const results = []
      for (const tempPath of tempPaths) {
        const result = await this.uploadImage(tempPath)
        results.push(result)
      }
      return results
    },
  }
})
