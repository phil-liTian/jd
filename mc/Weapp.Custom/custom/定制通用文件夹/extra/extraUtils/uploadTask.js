import siteCommon from '../../utils/config/site'
import common from '../../utils/common'
import {requestLog} from '../apis/upload'

/**
 * 图片压缩（参考和悦广场 mc-uploadImg/utils.js 的 getCompressWxMedia）
 * @param {Object} file  wx.chooseMedia 返回的 tempFiles 项，含 size/tempFilePath
 * @returns {Promise<string>} 压缩后的临时路径
 */
export function getCompressWxImage (file) {
  const { size, tempFilePath: path } = file
  return new Promise((resolve, reject) => {
    if (size <= 500 * 1024) {
      resolve(path)
      return
    }
    let qlt = 50
    if (size <= 3 * 1024 * 1024) {
      qlt = 50
    } else if (size <= 10 * 1024 * 1024) {
      qlt = 30
    } else {
      qlt = 20
    }
    wx.compressImage({
      src: path,
      quality: qlt,
      success: (r) => resolve(r.tempFilePath),
      fail: () => reject(),
    })
  })
}

/**
 * 压缩并上传图片，返回 UploadTask 实例
 * @param {Object} file  wx.chooseMedia 返回的 tempFiles 项
 * @param {Object} data  额外 formData，如 { folder }
 * @returns {Promise<UploadTask>}
 */
export async function compressAndUpload (file, data) {
  const compressedPath = await getCompressWxImage(file)
  return new UploadTask(compressedPath, data)
}

export class UploadTask{
  constructor (path, data) {
    this.task = null
    this.promise = null
    const {
      globalData: { domain },
    } = getApp()
    const url = `${domain}a/upload3/`
    this.promise = new Promise((resolve, reject) => {
      this.task = wx.uploadFile({
        url, // 仅为示例，非真实的接口地址
        filePath: path,
        method: 'POST',
        timeout: 999000,
        name: 'Filedata',
        header: {
          'content-type': 'multipart/form-data',
          SSOCookie: `${siteCommon.Cookie_TokenName}=${encodeURIComponent(common.getCookie(siteCommon.Cookie_TokenName))}`,
        },
        formData: {
          folder: 'sp_mall',
          ...data,
          authType: 1,
        },
        success (res) {
          const jsonData = JSON.parse(res.data || '{}')
          console.log('%c ===>上传结果', 'font-size:20px;color:#5c5c;', jsonData)
          resolve(jsonData)
        },
        fail (e) {
          console.log('%c ===>upload error', 'font-size:20px;color:#5c5c;', e)
          reject(e)
        },
        complete (res) {
          requestLog(res, {
            url,
            data,
          })
        },
      })
    })
  }
}
