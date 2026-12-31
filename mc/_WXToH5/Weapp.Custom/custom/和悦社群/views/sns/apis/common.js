import instance from './instance'
import siteCommon from '../../../utils/config/site'
import common from '../../../utils/common'

const uris = {
  getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
  getUserAndMallCard: 'api/custom/Common/GetUserAndMallCard',
  getFocusPhotos: 'api/custom/YDYun/GetFocusPhotos',
  wxMinLoginOut: 'a/liteapp/api//User/wxMinLoginOut',
}

/**
 * @describe: 通过后台配置的key获取配置 http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit?mallID=10653
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */

export const getMallExtentionConfig = function getMallExtentionConfig(data) {
  return instance(uris.getMallExtentionConfig, data, true)
}

/**
 * @describe: 获取user信息
 * @user: holmes
 * @date: 2021/12/7
 * @params:
 * @return:
 */
export const getUserAndMallCard = function getUserAndMallCard(data) {
  return instance(uris.getUserAndMallCard, data)
}
/**
 * @describe: 获取定制功能轮播图管理
 * @user: holmes
 * @date: 2022/6/8
 * @params:
 * @return:
 */
export const getFocusPhotos = function getFocusPhotos(data) {
  return instance(uris.getFocusPhotos, data, true, { mallIdKey: 'MallID' })
}
export const wxMinLoginOut = function wxMinLoginOut(data) {
  return instance(uris.wxMinLoginOut, data)
}
/* 内容安全检测-图片 */
export const imgSecCheck = function imgSecCheck(data) {
  return instance('a/liteapp/api/SecCheck/ImgSecCheck', data, true, {
    noShowLoading: true,
  })
}
/* 内容安全检测-文字 */
export const msgSecCheck = function msgSecCheck(data) {
  return instance('a/liteapp/api/SecCheck/MsgSecCheck', data, true, {
    noShowLoading: true,
  })
}
export let uploadTask = null
export function uploadFile(path, data) {
  const {
    globalData: { domain },
  } = getApp()
  return new Promise((resolve, reject) => {
    uploadTask = wx.uploadFile({
      url: `${domain}a/upload3/`, //仅为示例，非真实的接口地址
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
      success(res) {
        const jsonData = JSON.parse(res.data || '{}')
        resolve(jsonData)
      },
      fail(e) {
        reject(e)
      },
    })
  })
}
export function uploadImage(path, data) {
  const {
    globalData: { domain },
  } = getApp()
  return new Promise((resolve, reject) => {
    wx.uploadFile({
      url: `${domain}a/upload3/`, //仅为示例，非真实的接口地址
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
      success(res) {
        const jsonData = JSON.parse(res.data || '{}')
        resolve(jsonData)
      },
      fail(e) {
        reject(e)
      },
    })
  })
}
