import instance from './instance'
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



const uris = {
  getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
  getUserAndMallCard: 'api/custom/Common/GetUserAndMallCard',
  getFocusPhotos: 'api/custom/YDYun/GetFocusPhotos',
  wxMinLoginOut: 'a/liteapp/api//User/wxMinLoginOut',
  getModulsByName: 'api/customv3/CustomPage/getModulsByName',
}

/**
 * @describe: 通过后台配置的key获取配置 http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit?mallID=10653
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */

export const getMallExtentionConfig = function getMallExtentionConfig (data) {
  return instance(uris.getMallExtentionConfig, data, true)
}

/**
 * @describe: 获取user信息
 * @user: holmes
 * @date: 2021/12/7
 * @params:
 * @return:
 */
export const getUserAndMallCard = function getUserAndMallCard (data) {
  return instance(uris.getUserAndMallCard, data)
}
/**
 * @describe: 获取定制功能轮播图管理
 * @user: holmes
 * @date: 2022/6/8
 * @params:
 * @return:
 */
export const getFocusPhotos = function getFocusPhotos (data) {
  return instance(uris.getFocusPhotos, data, true, { mallIdKey: 'MallID' })
}
export const wxMinLoginOut = function wxMinLoginOut (data) {
  return instance(uris.wxMinLoginOut, data)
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


/**
 * @describe:
 * @user: holmes 自定义素材
 * @date: 2022/11/14
 * @return:
 * @param { Object } data
 */
export const getModulesByName = (data) => instance(uris.getModulsByName, data, true, { mallIdKey: 'MallID' })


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
