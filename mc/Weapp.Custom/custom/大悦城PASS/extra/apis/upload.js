import instance  from './instance'
import siteCommon from '../../utils/config/site'
import common from '../../utils/common'

export function requestLog (res, option = {}) {
  // 记录请求日志
  var traceId = res && res.header && res.header['R-TraceId']
  if (!traceId) {
    return
  }
  res.header = {
    'R-TraceId': traceId,
  }

  // 提供对res的压缩能力，使用base64算法
  common.logInfo({
    requestUrl: option.url,
    postData: option.data,
    res: JSON.stringify(res).length > 1000 ? {
      autoTruncate: true,
      header: {
        'R-TraceId': traceId,
      },
    } : res,
  }, 3, [traceId])
}

export let uploadTask = null
export function uploadFile (path, data) {
  const {
    globalData: { domain },
  } = getApp()
  const url = `${domain}a/upload3/`
  return new Promise((resolve, reject) => {
    uploadTask = wx.uploadFile({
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
export function uploadImage (path, data) {
  const {
    globalData: { domain },
  } = getApp()
  const url = `${domain}a/upload3/`
  return new Promise((resolve, reject) => {
    wx.uploadFile({
      url, // 仅为示例，非真实的接口地址
      filePath: path,
      method: 'POST',
      name: 'Filedata',
      header: {
        'content-type': 'multipart/form-data',
        SSOCookie: `${siteCommon.Cookie_TokenName}=${encodeURIComponent(common.getCookie(siteCommon.Cookie_TokenName))}`,
      },
      formData: {
        ...data,
        authType: 1,
      },
      success (res) {
        const jsonData = JSON.parse(res.data || '{}')
        resolve(jsonData)
      },
      fail (e) {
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

/* 内容安全检测-图片 */
export const imgSecCheck = function imgSecCheck (data) {
  return instance('a/liteapp/api/SecCheck/ImgSecCheck', data, true, {
    noShowLoading: true,
  })
}
/* 内容安全检测-文字 */
export const msgSecCheck = function msgSecCheck (data) {
  return instance('a/liteapp/api/SecCheck/MsgSecCheck', data, true, {
    noShowLoading: true,
  })
}


