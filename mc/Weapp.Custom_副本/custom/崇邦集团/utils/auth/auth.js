/**
 * 小程序页面身份控制相关js
 * @author fanli
 * @date 2019年1月2日
 * 默认不需要登录，只有强制需要登录的时候，在onload方法中执行强制跳转登录页面
 * 需要保存onload相关参数
 */
const iMaster = require('../IMaster.js')
const common = require('../common.js')
var isSearch = false
var siteCommon = require('../../utils/config/site.js')
var auth = iMaster.create()
const agreement = require('../app/userAgreement.js')
var util = require('../../utils/util/util.js')
const trustdecision = require('../../utils/util/trustdecision.js')
const wxAuthCode = require('./wxAuthCode.js')
auth.prototype = {
  initialize: function(page, options) {
    const isAuthCodeBack = !!(options?.authcode && String(options?.fromWxAuthCode) === '1')
    const callback = function() {
      if (page.autologinCallback) {
        page.autologinCallback.call(page)
      }
    }
    //先判断是否已经登录&&是否在小程序已经查询过登录信息了
    //判断小程序token是否存在，如果已存在自动登录，如果不存在则用MNPopenid去获取user
    if (common.getAuthToken()) {
      callback.call(page)
      return
    } else if (!isSearch || isAuthCodeBack) {
      login({
        page,
        authCode: isAuthCodeBack ? options.authcode : '',
        complete: function(res) {
          callback.call(page, res)
          isSearch = true
        },
      })
    } else {
      callback.call(page)
    }
  },
}

/**
 * 获取MNPopenid，根据MNPopenid获取user【同步方法】
 */
var AcceptMNPTokenSync = function(page) {
  return new Promise(async (resolve, reject) => {
    try {
      login({
        page,
        successCallback: function(res){
          resolve(res)
        },
        errorCallback: function(res){
          if (res?.m == 328 || res?.m == 334) {
            resolve(res)
          } else {
            reject(res)
          }
        },
      })
    } catch (e) {
      reject(e)
    }
  })
}

// 自动登录
async function login(opt) {
  const blackBox = await trustdecision(this)
  common.getcode(function(code) {
    common.invokeAPI(
      `${getApp().globalData.domain}api/passport/td/wx/mp/login`,
      {
        mallId: getApp().globalData.mallId,
        mpAppId: getApp().globalData.appId,
        mpAuthCode: code,
        authCode: opt?.authCode || '',
      },
      {
        header: {
          'TD-Requested-BlackBox': blackBox,
        },
        successCallback: function(res) {
          if (res?.m == 1) {
            common.setUserCookie(res)
            agreement.execute(opt.page)
            typeof opt?.successCallback === 'function' && opt.successCallback(res)
            typeof opt?.complete === 'function' && opt.complete(res)
          }
        },
        errorCallback: function(res) {
          // 授权回跳后不再重复跳授权；发起跳转时等待新页面续登。
          if (res?.m === 308 && !opt?.authCode && wxAuthCode.goGetAuthCode()) {
            return
          }
          if (res?.m === -1) {
            if (res?.d?.Result === 'decline') {
              common.removeUserCookie()
            }
          }
          if (res?.m == 328 || res?.m == 334) {
            util.setCookie(siteCommon.Cookie_MiniProgramOpenIDName, res.d.mpOpenId)
            util.setCookie(siteCommon.Cookie_LightUID, res.d.lightUid)
          }
          typeof opt?.errorCallback === 'function' && opt.errorCallback(res)
          typeof opt?.complete === 'function' && opt.complete(res)
        },
      }
    )
  })
}

module.exports = {
  auth: auth,
  AcceptMNPTokenSync,
}
