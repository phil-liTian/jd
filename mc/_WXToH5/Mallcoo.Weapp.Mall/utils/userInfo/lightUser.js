/**
 * 操作用户相关信息
 * create by fl 2020-07-16
 */

// 获取轻应用的uid（mnpopenid）
var getLigthUIDSync = async function() {
  const common = require('../common.js')
  const api = require('../config/api.js')
  const siteCommon = require('../config/site.js')

  let curUrl = getCurrentPages().length > 0 ? getCurrentPages()[getCurrentPages().length - 1].route : ''
  if (!(curUrl.indexOf('/park/') > 0 || curUrl.indexOf('/mallcoopay/') > 0 || curUrl.indexOf('/user/') > 0)) {
    return
  }
  return new Promise(function(resolve, reject) {
    var lightUID = common.getCookie(siteCommon.Cookie_LightUID)
    if (!!lightUID) {
      resolve(lightUID)
      return
    }
    var wxMNPOpenID = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
    if (!wxMNPOpenID) {
      reject('')
      return
    }
    common.getcode(function(code) {
      common.invokeAPI(
        `${getApp().globalData.domain}api/passport/wx/mp/getLightUid`,
        { MallID: getApp().globalData.mallId, mpAppId: getApp().globalData.appId, mpAuthCode: code },
        {
          successCallback: function(res) {
            if (res != null && res.m == 1) {
              let luid = res.d ? res.d.LightUID : ''
              if (luid) {
                common.setCookie(siteCommon.Cookie_LightUID, luid)
                resolve(luid)
              } else {
                reject('')
              }
            } else {
              reject('')
            }
          },
          errorCallback: function(res) {
            reject('')
          },
        }
      )
    })
  })
}

var getLigthUID = function(cb) {
  const common = require('../common.js')
  const api = require('../config/api.js')
  const siteCommon = require('../config/site.js')
  var lightUID = common.getCookie(siteCommon.Cookie_LightUID)
  if (!!lightUID) {
    if (typeof cb === 'function') {
      cb()
    }
    return lightUID
  }

  var wxMNPOpenID = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
  if (!wxMNPOpenID) {
    getMiniOpenId(() => {
      getLigthUID(cb)
    })
    return
  }
  common.getcode(function(code) {
    common.invokeAPI(
      `${getApp().globalData.domain}api/passport/wx/mp/getLightUid`,
      {
        MallID: getApp().globalData.mallId,
        mpAppId: getApp().globalData.appId,
        mpAuthCode: code,
      },
      {
        successCallback: function(res) {
          let luid = res.d ? res.d.LightUID : ''
          if (luid) {
            common.setCookie(siteCommon.Cookie_LightUID, luid)
            if (typeof cb === 'function') {
              cb()
            }
            return luid
          } else {
            if (typeof cb === 'function') {
              cb()
            }
          }
        },
        errorCallback: function(res) {
          if (typeof cb === 'function') {
            cb()
          }
        },
      }
    )
  })
}

var getMiniOpenId = function(callback) {
  const common = require('../common.js')
  const siteCommon = require('../config/site.js')
  //先去小程序的openid，如果openid没有开始去取
  var currentOpenId = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
  if (currentOpenId) {
    callback && callback(currentOpenId)
    return //如果有值就return
  }

  var api = require('../config/api.js')
  const WXMINIOPENIDURL = api.ApiRootUrl_LiteApp + 'identitys/GetWxMiniOpenID'
  wx.login({
    success: function(res) {
      var authCode = res.code
      var postData = {
        AppId: getApp().globalData.appId,
        MallId: getApp().globalData.mallId,
        AuthCode: authCode,
      }
      common.invokeAPI(WXMINIOPENIDURL, postData, {
        successCallback: function(res) {
          if (res && res.m == 1) {
            //这边获取到了miniOpenId
            if (res.d && res.d.WxMiniOpenId) {
              common.setCookie(siteCommon.Cookie_MiniProgramOpenIDName, res.d.WxMiniOpenId)
              common.setCookie(siteCommon.Cookie_MiniProgramUnionIDName, res.d.WxMiniUnionId)
              callback && callback(res.d.WxMiniOpenId)
            }
          }
        },
      })
    },
  })
}

module.exports = {
  getLigthUID,
  getLigthUIDSync,
}
