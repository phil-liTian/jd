import apiSecurity from '../../../lib/apiSecurity/index.js'

const formatTime = date => {
  const year = date.getFullYear()
  const month = date.getMonth() + 1
  const day = date.getDate()
  const hour = date.getHours()
  const minute = date.getMinutes()
  const second = date.getSeconds()

  return [year, month, day].map(formatNumber).join('-') + ' ' + [hour, minute, second].map(formatNumber).join(':')
}

const formatNumber = n => {
  n = n.toString()
  return n[1] ? n : '0' + n
}

//公共netUtil中用于api接口调用的invoke
const invokeAPI_Util = (url, data = {}, option = {}) => {
  var netUtil = require('../../../utils/util/netUtil.js')
  return netUtil.invokeAPI(url, data, option)
}

//封装wx.request promise
const invokeAPI = (url, data, option) => {
  option = option || {}
  data = data || {}
  var _option = {
    dataType: option.dataType || 'json',
    method: option.method || 'POST',
    contentType: option.contentType || 'text/plain', //"application/json",//
    timeout: option.timeout || 15000, //超时时间，默认15秒
    async: typeof option.async != 'undefined' ? option.async : true, //默认设置下，所有请求均为异步请求。如果需要发送同步请求，请将此选项设置为 false
    successCallback: option.successCallback,
    errorCallback: option.errorCallback,
    showLoadingFun: option.showLoadingFun,
    hideLoadingFun: option.hideLoadingFun,
    retryCount: option.retryCount || 0,
    isShowLoading: option.isShowLoading || false,
    header: option.header || {},
  }
  data.Header = {
    Token: getAuthToken(),
  }
  return new Promise(async function(resolve, reject) {
    let requestHeaders = {
      Accept: 'application/json; charset=utf-8',
    }
    if (_option.header && Object.keys(_option.header)?.length > 0) {
      requestHeaders = {
        ...requestHeaders,
        ..._option.header,
      }
    }
    try {
      // 获取安全请求头参数
      const signInfo = await apiSecurity.getSecurityHeaders()
      requestHeaders = {
        ...requestHeaders,
        ...signInfo.headers,
      }
    } catch (e) {}
    if (_option.isShowLoading) {
      wx.showLoading({
        title: '数据加载中',
      })
    }
    // 获取安全API URL
    const apiUrl = apiSecurity.getSecurityUrl(url)
    wx.request({
      url: apiUrl,
      header: requestHeaders,
      method: _option.method,
      data: data,
      dataType: _option.dataType,
      responseType: 'text',
      success(res) {
        wx.hideLoading()
        wx.stopPullDownRefresh() //停止当前页面下拉刷新
        console.log('res.data.m', res)
        if (res != null && res.data != null && (res.data.m == 320 || res.data.m == 311)) {
          //清空登录信息
          wx.clearStorage()
          //跳转登录
          const common = require('../../../utils/common.js')
          common.goAuthPage()
          return false
        } else {
          //_option.successCallback(res);
          resolve(res)
        }
      },
      fail(res) {
        //_option.errorCallback(res);
        if (_option.retryCount && _option.retryCount > 0) {
          console.log('开始重试:')
          option.retryCount--
          invokeAPI(url, data, option)
          return
        }
        if (res.errMsg.indexOf('request:fail') > -1 || res.errMsg.indexOf('request:timeout') > -1) {
          wx.showToast({
            icon: 'none',
            title: '网络故障，请重试',
          })
          console.log(res, '网络故障，请重试')
        }

        reject(res)
      },
      complete: function() {
        if (_option.isShowLoading) {
          wx.hideLoading()
        }
      },
    })
  })
}

//这个方法以后会变成判断用户是否已经登录
const getAuthToken = function() {
  var util = require('../../../utils/util/util.js')
  return util.getCookie('_token')
}

//封装wx.request 非promise
let currentValidTaskId = null // 全局变量，记录当前最新的任务ID
const invokeAPI_Task = (url, data, option) => {
  option = option || {}
  data = data || {}
  var _option = {
    dataType: option.dataType || 'json',
    method: option.method || 'POST',
    contentType: option.contentType || 'text/plain', //"application/json",//
    timeout: option.timeout || 15000, //超时时间，默认15秒
    async: typeof option.async != 'undefined' ? option.async : true, //默认设置下，所有请求均为异步请求。如果需要发送同步请求，请将此选项设置为 false
    successCallback: option.successCallback,
    errorCallback: option.errorCallback,
    showLoadingFun: option.showLoadingFun,
    hideLoadingFun: option.hideLoadingFun,
    header: option.header || {},
  }

  data.Header = {
    Token: getAuthToken(),
  }

  // 创建基础的 headers
  let requestHeaders = {
    Accept: 'application/json; charset=utf-8',
  }

  if (_option.header && Object.keys(_option.header)?.length > 0) {
    requestHeaders = {
      ...requestHeaders,
      ..._option.header,
    }
  }

  // 1. 生成唯一 ID (使用时间戳 + 随机数，保证唯一性)
  const taskId =
    Date.now() +
    '-' +
    Math.random()
      .toString(36)
      .substr(2, 5)

  currentValidTaskId = taskId

  let isAborted = false
  let realTask = null

  // 立即创建包装对象
  const taskItem = {
    abort: function() {
      if (isAborted) return
      isAborted = true
      console.log(`[🚫 取消任务] ID: ${taskId}, URL: ${url}`, realTask)
      if (realTask) {
        realTask.abort()
      }
    },
  }

  // 异步获取安全头并启动请求
  const getSecurityHeadersAndRequest = async () => {
    try {
      const signInfo = await apiSecurity.getSecurityHeaders()
      requestHeaders = {
        ...requestHeaders,
        ...signInfo.headers,
      }
    } catch (error) {}

    // 检查是否已取消（在发送请求之前）
    if (isAborted) {
      console.log(`[⏱️ 启动前取消] ID: ${taskId} 在发送请求前已被取消`)
      return
    }

    // 获取安全API URL
    const apiUrl = apiSecurity.getSecurityUrl(url)

    // 创建请求，但在回调中检查是否已取消
    realTask = wx.request({
      url: apiUrl,
      header: requestHeaders,
      method: _option.method,
      data: data,
      dataType: _option.dataType,
      responseType: 'text',
      success(res) {
        //【防线1：基础取消检查】
        if (isAborted) {
          console.log(`[🛡️ 拦截成功回调] ID: ${taskId} (这是旧请求，已忽略)`)
          return
        }
        // 【防线2：令牌/竞态检查】—— 核心防覆盖逻辑
        if (taskId !== currentValidTaskId) {
          console.log(`[🛡️ 拦截成功回调] ID: ${taskId} 是旧请求 (当前最新: ${currentValidTaskId})，丢弃数据!`)
          return
        }
        // --- 只有最新的、未被取消的请求能走到这里 ---
        console.log(`[✅ 正常响应] ID: ${taskId}`, res.data)
        wx.hideLoading()
        wx.stopPullDownRefresh() //停止当前页面下拉刷新
        if (res != null && res.data != null && (res.data.m == 320 || res.data.m == 311)) {
          //清空登录信息
          wx.clearStorage()
          //跳转登录
          const common = require('../../../utils/common.js')
          common.goAuthPage()
          return
        } else {
          _option.successCallback(res)
        }
      },
      fail(res) {
        if (isAborted) {
          console.log(`[🛡️ 拦截失败回调] ID: ${taskId} (因主动取消而忽略)`)
          return
        }
        if (taskId !== currentValidTaskId) {
          console.log(`[🛡️ 拦截失败回调] ID: ${taskId} 是旧请求，忽略错误`)
          return
        }
        _option.errorCallback(res)
      },
    })
  }

  // 启动流程
  getSecurityHeadersAndRequest()
  return taskItem
}

const toNullTrim = v => {
  return v == null ? '' : v
}

const revert = time => {
  var days = time / 60 / 24
  var daysRound = Math.floor(days)
  var hours = time / 60 - 24 * daysRound
  var hoursRound = Math.floor(hours)
  var minutes = time - 24 * 60 * daysRound - 60 * hoursRound
  var minutesRound = Math.floor(minutes)
  var str = (daysRound > 0 ? daysRound + '天' : '') + (hoursRound > 0 ? hoursRound + '小时' : '') + (minutesRound > 0 ? minutesRound + '分钟' : '')
  return str
}

const priceToYuan = price => {
  return parseFloat(price / 100.0).toFixed(2)
}

const inArray = (array, obj) => {
  for (let i = 0; i < array.length; i++) {
    if (array[i] == obj)
      //如果要求数据类型也一致，这里可使用恒等号===
      return true
  }
  return false
}

const newGoToPage = (url, routetype) => {
  //console.log(url);
  var len = getCurrentPages().length
  console.log('newGoToPage', len)
  if (len >= 10) {
    routetype = 'redirectTo'
  }
  var common = require('../../../utils/common.js')
  common.goRoutePage(url, routetype || 'navigateTo', false, true)
}

const createWholeUrl = url => {
  const app = getApp()
  return app.globalData.domain + 'a/parking' + url
}

const apiPrefix = url => {
  // return `http://parkapi1.m-t.mallcoo.cn${url}`
  const app = getApp()
  return app.globalData.domain + 'api/park' + url
}

const globalData = () => {
  return {
    // park_m_url: "https://m-t.mallcoo.cn/a/parking",
    // park_api_url: "https://m-t.mallcoo.cn/api/park",
    // prak_content_api_url: "https://m-t.mallcoo.cn/api/content/",
    // mallID: 10070,
    // UID: 1187155,
    // OpenID: "oIeBTw5J2F032Gq8MjWmdkDNrfqU",
    heightKey: '_windowHeight',
    isIphoneXKey: 'isIphoneX',
  }
}

//覆盖原对象里面的属性
var extend = function(target, source) {
  for (var obj in source) {
    if (typeof source[obj] == 'object') {
      target[obj] || (target[obj] = {})
      extend(target[obj], source[obj])
    } else {
      target[obj] = source[obj]
    }
  }
  return target
}

const isNullOrEmpty = value => {
  return value == undefined || value == null || String.prototype.trim.call(value) === ''
}

var ext = {
  data: {},
}

const parkBuild = page => {
  ext.data = {
    mDomain: getApp().globalData.domain + 'a/parking',
    mallID: getApp().globalData.mallId,
    apiDomain: getApp().globalData.domain + 'api/park',
    minHeight: getApp().globalData.windowHeight || '',
    isIphoneX: getApp().globalData.isIphoneX || false,
  }
  extend(page, ext)
  return page
}

const signFigures = (num, rank) => {
  rank = rank || 10
  if (!num) return 0
  var sign = num / Math.abs(num)
  var number = num * sign
  var temp = rank - 1 - Math.floor(Math.log10(number))
  var ans = 0.0
  if (temp > 0) {
    ans = parseFloat(number.toFixed(temp))
  } else if (temp < 0) {
    ans = Math.round(number / Math.pow(10, temp)) * temp
  } else {
    ans = Math.round(number)
  }
  return ans * sign
}

const getLoginStatus = obj => {
  var common = require('../../../utils/common.js')
  var siteCommon = require('../../../utils/config/site.js')
  let token = common.getAuthToken()
  let uid = common.getUid(),
    openid = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
  if (token) {
    obj.setData({
      IsLogin: true,
      uid: uid,
      openid: openid,
    })
  } else {
    obj.setData({
      IsLogin: false,
      uid: 0,
      openid: '',
    })
  }
}

/*判断返回数据中是否是正常数据 */
const isHasData = obj => {
  return (
    (obj != null && obj.data != undefined && obj.data != null && obj.data.m != null && obj.data.m == 1 && obj.data.d != null) ||
    (obj != null && obj.m != null && obj.m == 1 && obj.d != null)
  )
}

const trim = str => {
  return str.replace(/(^\s*)|(\s*$)/g, '')
}

//覆盖原对象里面的属性
const extend_Fn = function(target, source) {
  for (var obj in source) {
    if (typeof source[obj] == 'object') {
      if (typeof source[obj].length == 'number') {
        target[obj] = source[obj]
      } else {
        target[obj] || (target[obj] = {})
        extend_Fn(target[obj], source[obj])
      }
    } else if (typeof source[obj] == 'function') {
      target[obj] = source[obj]
    } else {
      if (typeof target[obj] == 'undefined') {
        target[obj] = source[obj]
      }
    }
  }
  return target
}

const getCustomized = page => {
  try {
    //取对应customized
    var customized = require('../utils/customized.js')
    customized.invoice.init(page)
    // customized.discount.init(page);
    //util.extend_Fn(this, customized.invoice);
  } catch (ex) {
    console.info('ex', ex)
    console.info('../utils/customized.js not found')
  }
}

const getCurentPageUrlWithArgs = () => {
  const pages = getCurrentPages()
  const currentPage = pages[pages.length - 1]
  const url = currentPage.route
  const options = currentPage.options
  let urlWithArgs = `/${url}?`
  for (let key in options) {
    const value = options[key]
    urlWithArgs += `${key}=${value}&`
  }
  urlWithArgs = urlWithArgs.substring(0, urlWithArgs.length - 1)
  return urlWithArgs
}

const base64_encode = str => {
  // 编码，配合encodeURIComponent使用
  var c1, c2, c3
  var base64EncodeChars = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/='
  var i = 0,
    len = str.length,
    strin = ''
  while (i < len) {
    c1 = str.charCodeAt(i++) & 0xff
    if (i == len) {
      strin += base64EncodeChars.charAt(c1 >> 2)
      strin += base64EncodeChars.charAt((c1 & 0x3) << 4)
      strin += '=='
      break
    }
    c2 = str.charCodeAt(i++)
    if (i == len) {
      strin += base64EncodeChars.charAt(c1 >> 2)
      strin += base64EncodeChars.charAt(((c1 & 0x3) << 4) | ((c2 & 0xf0) >> 4))
      strin += base64EncodeChars.charAt((c2 & 0xf) << 2)
      strin += '='
      break
    }
    c3 = str.charCodeAt(i++)
    strin += base64EncodeChars.charAt(c1 >> 2)
    strin += base64EncodeChars.charAt(((c1 & 0x3) << 4) | ((c2 & 0xf0) >> 4))
    strin += base64EncodeChars.charAt(((c2 & 0xf) << 2) | ((c3 & 0xc0) >> 6))
    strin += base64EncodeChars.charAt(c3 & 0x3f)
  }
  return strin
}

const base64_decode = input => {
  // 解码，配合decodeURIComponent使用
  var base64EncodeChars = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/='
  var output = ''
  var chr1, chr2, chr3
  var enc1, enc2, enc3, enc4
  var i = 0
  input = input.replace(/[^A-Za-z0-9\+\/\=]/g, '')
  while (i < input.length) {
    enc1 = base64EncodeChars.indexOf(input.charAt(i++))
    enc2 = base64EncodeChars.indexOf(input.charAt(i++))
    enc3 = base64EncodeChars.indexOf(input.charAt(i++))
    enc4 = base64EncodeChars.indexOf(input.charAt(i++))
    chr1 = (enc1 << 2) | (enc2 >> 4)
    chr2 = ((enc2 & 15) << 4) | (enc3 >> 2)
    chr3 = ((enc3 & 3) << 6) | enc4
    output = output + String.fromCharCode(chr1)
    if (enc3 != 64) {
      output = output + String.fromCharCode(chr2)
    }
    if (enc4 != 64) {
      output = output + String.fromCharCode(chr3)
    }
  }
  return utf8_decode(output)
}

const utf8_decode = utftext => {
  // utf-8解码
  var string = ''
  let i = 0
  let c = 0
  let c1 = 0
  let c2 = 0
  while (i < utftext.length) {
    c = utftext.charCodeAt(i)
    if (c < 128) {
      string += String.fromCharCode(c)
      i++
    } else if (c > 191 && c < 224) {
      c1 = utftext.charCodeAt(i + 1)
      string += String.fromCharCode(((c & 31) << 6) | (c1 & 63))
      i += 2
    } else {
      c1 = utftext.charCodeAt(i + 1)
      c2 = utftext.charCodeAt(i + 2)
      string += String.fromCharCode(((c & 15) << 12) | ((c1 & 63) << 6) | (c2 & 63))
      i += 3
    }
  }
  return string
}

module.exports = {
  base64_decode,
  base64_encode,
  formatTime: formatTime,
  invokeAPI_Util: invokeAPI_Util,
  invokeAPI: invokeAPI,
  invokeAPI_Task: invokeAPI_Task,
  toNullTrim: toNullTrim,
  revert: revert,
  priceToYuan: priceToYuan,
  inArray: inArray,
  newGoToPage: newGoToPage,
  globalData: globalData,
  createWholeUrl: createWholeUrl,
  signFigures: signFigures,
  getLoginStatus: getLoginStatus,
  parkBuild: parkBuild,
  isHasData: isHasData,
  apiPrefix: apiPrefix,
  trim: trim,
  extend_Fn: extend_Fn,
  getCustomized: getCustomized,
  getCurentPageUrlWithArgs: getCurentPageUrlWithArgs,
}
