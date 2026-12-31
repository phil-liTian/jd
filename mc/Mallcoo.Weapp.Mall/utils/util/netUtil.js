import privacyApiInterceptor from '../../lib/jsencrypt/privacyApiInterceptor.js'
import apiSecurity from '../../lib/apiSecurity/index.js'

var netHelper = {
  log: {},
  params: {
    hasInit: false,
    systemInfo: [],
  },
  init: function() {
    if (!this.params.hasInit) {
      this.params.systemInfo = wx.getSystemInfoSync()
      this.params.hasInit = true
      this.log = require('../log/log.js')
    }
  },
  /**获取当前网络地址 */
  getCurrentPageUrl: function() {
    var pages = getCurrentPages()
    var pageUrl = getApp().globalData.homePageUrl
    if (pages != null && pages.length > 0) {
      pageUrl = pages[pages.length - 1].pageUrl
    }
    return pageUrl
  },
  /**获取网络类型 */
  getNetType: function(callback, failCallBack) {
    wx.getNetworkType({
      success: function(res) {
        console.log(res)
        if (res && res.networkType == 'none') {
          console.log('当前网络不能用')
          return
        }
        callback()
      },
      fail: function(res) {
        failCallBack()
      },
    })
  },
}

let last429ToastTime = 0
const TOAST_INTERVAL = 2000 // 2秒内只提示一次
function handle429() {
  const now = Date.now()
  if (now - last429ToastTime > TOAST_INTERVAL) {
    last429ToastTime = now
    wx.showToast({
      title: '太火爆了，请稍后再试',
      icon: 'none',
      duration: 2000,
    })
  }
}

/**调用网络接口的方法 */
netHelper.invoke = function(url, data = {}, option = {}) {
  netHelper.init()
  //尝试去去pageUrl
  let pageUrl = netHelper.getCurrentPageUrl()
  option = {
    method: option.method || 'POST',
    successCallback: option.successCallback,
    errorCallback: option.errorCallback,
    completeCallback: option.completeCallback,
    retryCount: option.retryCount || 0,
    isShowLoading: option.isShowLoading || false,
    contentType: option.contentType || 'application/json',
    tokenInvalid: option.tokenInvalid || null,
    url: url,
    pageUrl: pageUrl,
    data: data,
    noLog: option.noLog,
    header: option.header || {},
  }
  if (!option.noHeader) {
    data.Header = {
      Token: tokenUtil.getAuthToken(),
      systemInfo: {
        model: netHelper.params.systemInfo.model,
        SDKVersion: netHelper.params.systemInfo.SDKVersion,
        system: netHelper.params.systemInfo.system,
        version: netHelper.params.systemInfo.version,
        miniVersion: getApp().globalData.currentVersion,
      },
    }
  }
  return new Promise(async function(resolve, reject) {
    if (option.isShowLoading) {
      wx.showLoading({
        title: '数据加载中',
      })
    }
    let requestData = {
      url,
      data,
    }
    let requestHeaders = {
      'Content-Type': option.contentType,
    }
    if (option.header && Object.keys(option.header)?.length > 0) {
      requestHeaders = {
        ...requestHeaders,
        ...option.header,
      }
      console.log('requestHeaders:', requestHeaders)
    }
    try {
      // 对部分隐私字段进行加密
      requestData = await privacyApiInterceptor.encryptRequestData(url, data)
    } catch (e) {}
    try {
      // 获取安全请求头参数
      const signInfo = await apiSecurity.getSecurityHeaders()
      requestHeaders = {
        ...requestHeaders,
        ...signInfo.headers,
      }
    } catch (e) {}

    // 获取安全API URL
    const apiUrl = apiSecurity.getSecurityUrl(requestData.url)
    wx.request({
      url: apiUrl,
      data: requestData.data,
      method: option.method,
      header: requestHeaders,
      success: function(res) {
        if (res.statusCode === 429) {
          handle429(res)
          return
        }
        if (res.statusCode >= 500) {
          netHelper.errorCallback(res, option, reject, url)
          return
        }
        netHelper.successCallback(res, option, url, resolve, reject)
      },
      fail: function(res) {
        netHelper.errorCallback(res, option, reject, url)
      },
      complete: function(res) {
        netHelper.completeCallback(res, option, url)
      },
    })
  })
}
/**成功回调的方法 */
netHelper.successCallback = async function(res, option, url, resolve, reject) {
  netHelper.setPageServerTime(res)
  res = netHelper.processData(res.data, url)
  if (res?.d) {
    // 对部分返回隐私字段进行解密
    await privacyApiInterceptor.decryptReponseData(url, res.d)
  }
  switch (res.m) {
    case 1:
      if (typeof option.successCallback == 'function') {
        option.successCallback(res)
      } else {
        if (typeof option.errorCallback == 'function') {
          option.errorCallback(res)
        } else {
          //TODO 弹框
          resolve(res)
        }
      }
      break
    case 320: //320:token 不正确;
    case 311: //311:redis存在的token 对应的UID DB里面不存在
      //清空登录信息
      tokenUtil.removeUserCookie()

      //先执行当前页面是否拥有tokenInvalid事件
      if (netHelper.invokeTokenProcess()) {
        return false
      }

      //再判断请求中是否包含tokenInvalid事件
      if (option.tokenInvalid) {
        //如果外面传递了tokenInvalid的方法，就不执行页面默认跳转
        option.tokenInvalid()
        return false
      }

      //跳转登录
      var route = require('../route/route.js')
      route.goAuthPage(option.pageUrl, '', '', 'redirectTo')
      return false
      break
    default:
      if (typeof option.errorCallback == 'function') {
        option.errorCallback(res)
      } else {
        reject(res)
      }
      break
  }
}

//主动唤起页面的token事件
netHelper.invokeTokenProcess = function() {
  var pages = getCurrentPages()
  if (pages != null && pages.length > 0) {
    if (pages[pages.length - 1].hooks && pages[pages.length - 1].hooks.tokenInvalid) {
      pages[pages.length - 1].hooks.tokenInvalid.call(pages[pages.length - 1])
    } else {
      return false
    }
  }
  return true
}

/**错误回调的方法 */
netHelper.errorCallback = async function(res, option, reject, url) {
  if (res?.data?.d) {
    // 对部分返回隐私字段进行解密
    await privacyApiInterceptor.decryptReponseData(url, res.data.d)
  }
  netHelper.setPageServerTime(res)
  if (!option.noLog) {
    this.log.logError(JSON.stringify(res), 2, url, '', res.statusCode)
  }
  if (option.retryCount && option.retryCount > 0) {
    console.log('开始重试:')
    option.retryCount--
    netHelper.invoke(option.url, option.data, option)
    return
  }
  if (typeof option.errorCallback == 'function') {
    option.errorCallback(res.data)
  } else {
    reject(res)
  }
}

/**页面记录服务器当前时间 */
netHelper.setPageServerTime = function(res) {
  const common = require('../common.js')
  //记录服务器的时间差
  var serverDate = res && res.header && res.header['Date']
  if (serverDate) {
    let timeDiff = parseInt(new Date(serverDate) - new Date())
    common.setTimeDiff(timeDiff)
    var pages = getCurrentPages()
    if (pages != null && pages.length > 0) {
      if (pages[pages.length - 1].serverData && !pages[pages.length - 1].serverData.isSetServerTime) {
        pages[pages.length - 1].serverData.isSetServerTime = true
        pages[pages.length - 1].serverData.serverTimeDiff = timeDiff
      }
    }
  }
}

/**对页面的结果进行处理 */
netHelper.processData = function(data, url) {
  try {
    if (getApp().globalData.jifen === '积分' || url?.includes('/api/shopping')) {
      return data
    }
    if (data) {
      var newData = JSON.stringify(data).replace(/积分/g, getApp().globalData.jifen)
      return JSON.parse(newData)
    }
  } catch (e) {}
  return data
}

/**接口调用完成的方法 */
netHelper.completeCallback = function(res, option, url) {
  if (typeof option.completeCallback === 'function') {
    option.completeCallback(res.data)
  }
  //记录请求日志
  var traceId = res && res.header && (res.header['R-TraceId'] || res.header['R-Traceid'])
  if (option.isShowLoading) {
    wx.hideLoading()
  }
  if (!traceId) {
    return
  }
  res.header = {
    'R-TraceId': traceId,
  }

  //提供对res的压缩能力，使用base64算法
  if (!option.noLog) {
    netHelper.log.logInfo('', 2, url, traceId, res.statusCode)
  }
}

/**相关token的工具类 */
var tokenUtil = {
  getAuthToken: function() {
    var util = require('../../utils/util/util.js')
    return util.getCookie('_token')
  },
  isLogin: function() {
    return !!tokenUtil.getAuthToken()
  },
  getUid: function() {
    var util = require('../../utils/util/util.js')
    return util.getCookie('_uid')
  },
  removeUserCookie: function() {
    const common = require('../common.js')
    const siteCommon = require('../config/site.js')
    common.removeCookie(siteCommon.Cookie_TokenName)
    common.removeCookie(siteCommon.Cookie_UidName)
    common.removeCookie(siteCommon.Cookie_WxOpenIDName) //清除所有的wxopenid
    common.removeCookie(siteCommon.Cookie_Mobile)
  },
  setUserCookie: function(res = {}) {
    const common = require('../common.js')
    const siteCommon = require('../config/site.js')
    res.d?.token && common.setCookie(siteCommon.Cookie_TokenName, `${res.d.token},${res.d.projectType}`)
    res.d?.userId && common.setCookie(siteCommon.Cookie_UidName, res.d.userId)
    res.d?.mpOpenId && common.setCookie(siteCommon.Cookie_MiniProgramOpenIDName, res.d.mpOpenId)
    res.d?.unionId && common.setCookie(siteCommon.Cookie_MiniProgramUnionIDName, res.d.unionId)
    res.d?.lightUid && common.setCookie(siteCommon.Cookie_LightUID, res.d.lightUid)
    res.d?.mobile && common.setCookie(siteCommon.Cookie_Mobile, res.d.mobile)
  },
}

var netUtil = {
  invokeAPI: netHelper.invoke,
  getAuthToken: tokenUtil.getAuthToken,
  isLogin: tokenUtil.isLogin,
  getUid: tokenUtil.getUid,
  getNetType: netHelper.getNetType,
  removeUserCookie: tokenUtil.removeUserCookie,
  setUserCookie: tokenUtil.setUserCookie,
}

module.exports = netUtil
