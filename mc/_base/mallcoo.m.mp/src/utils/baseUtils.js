// import validationUtils from "./validationUtils"
import Vue from "vue"
import { Toast } from "vant"
import store from "@/store"

let _this = new Vue()
// const { isNullOrEmpty } = validationUtils

//判断是否为空字符或null
export function isNullOrEmpty(value) {
  if (
    value == null ||
    String.prototype.trim.call(value) === "" ||
    (typeof value === "string" && (value.toLowerCase() === "undefined" || value.toLowerCase() === "null"))
  ) {
    return true
  } else {
    return false
  }
}

//数字格式化，四舍五入
//@s:数字
//@n:位数
function numFormat(s, n) {
  n = n >= 0 && n <= 20 ? n : 2
  s = parseFloat((s + "").replace(/[^\d\.-]/g, "")).toFixed(n) + ""
  return s
}

//数字格式化，舍去
//@s:数字
//@n:位数
function numFormatWithRounding(s, n) {
  s = numFormat(s, n + 1)
  if (s.length > 1) {
    s = s.substr(0, s.length - 1)
  }
  return s
}

//字符串格式化
function stringFormat() {
  if (arguments.length == 0) return null
  var str = arguments[0]
  for (var i = 1; i < arguments.length; i++) {
    var re = new RegExp("\\{" + (i - 1) + "\\}", "gm")
    str = str.replace(re, arguments[i])
  }
  return str
}

//千分位数字
function milliFormat(number) {
  if (number == null || number === "") return ""
  var num = number + ""
  if (num === "0") return num
  num = num.replace(new RegExp(",", "g"), "")
  // 正负号处理
  var symble = ""
  if (/^([-+]).*$/.test(num)) {
    symble = num.replace(/^([-+]).*$/, "$1")
    num = num.replace(/^([-+])(.*)$/, "$2")
  }

  if (/^[0-9]+(\.[0-9]+)?$/.test(num)) {
    var num = num.replace(new RegExp("^[0]+", "g"), "")
    if (/^\./.test(num)) {
      num = "0" + num
    }

    var decimal = num.replace(/^[0-9]+(\.[0-9]+)?$/, "$1")
    var integer = num.replace(/^([0-9]+)(\.[0-9]+)?$/, "$1")

    var re = /(\d+)(\d{3})/

    while (re.test(integer)) {
      integer = integer.replace(re, "$1,$2")
    }
    return symble + integer + decimal
  } else {
    return number
  }
}

/**
 * 将金额部位至百分位
 * @param {string|float} x
 * return {string}
 */
function toDecimal2(x) {
  var f = parseFloat(x)
  if (isNaN(f)) {
    return false
  }
  var f = Math.round(x * 100) / 100
  var s = f.toString()
  var rs = s.indexOf(".")
  if (rs < 0) {
    rs = s.length
    s += "."
  }
  while (s.length <= rs + 2) {
    s += "0"
  }
  return s
}

//时间格式化
//@date:日期 Date
//@format:yyMMddmmHHss String
function dateFormat(date, format) {
  if (!(date instanceof Date)) {
    date = date.replace(/-/g, "/").replace("T", " ")
    date = new Date(date)
  }

  var o = {
    "y+": date.getYear() + 1, //year
    "M+": date.getMonth() + 1, //month
    "d+": date.getDate(), //day
    "H+": date.getHours(), //hour
    "m+": date.getMinutes(), //minute
    "s+": date.getSeconds(), //second
    "q+": Math.floor((date.getMonth() + 3) / 3), //quarter
    S: date.getMilliseconds(), //millisecond
  }
  if (/(y+)/.test(format)) format = format.replace(RegExp.$1, (date.getFullYear() + "").substr(4 - RegExp.$1.length))
  for (var k in o)
    if (new RegExp("(" + k + ")").test(format)) format = format.replace(RegExp.$1, RegExp.$1.length == 1 ? o[k] : ("00" + o[k]).substr(("" + o[k]).length))
  return format
}

function splitString(val, separator) {
  if (isNullOrEmpty(val)) return ""
  separator = separator || " "
  var len = val.length
  var res = ""
  for (var i = 0; i < len; i++) {
    if (i > 0 && i % 4 === 0) {
      res += separator
    }
    res += val[i]
  }
  return res
}

//a=1&b=2 => {a:1,b:2}
function queryStringToObj(val, separator) {
  if (isNullOrEmpty(val)) {
    return null
  }

  var data = {}
  try {
    separator = separator || "&"
    var array = val.split(separator)
    for (var i = 0; i < array.length; i++) {
      var temp = array[i].split("=")
      data[temp[0]] = decodeURIComponent(temp[1])
    }

    return data
  } catch (e) {
    return null
  }
}

//{a:1,b:2} => a=1&b=2
function objToQueryString(obj, separator) {
  if (!obj) {
    return null
  }

  var queStr = []
  try {
    separator = separator || "&"
    for (var i in obj) {
      if (!obj.hasOwnProperty(i) || obj[i] == null) {
        continue
      }
      queStr.push(i + "=" + encodeURIComponent(obj[i]))
    }

    return queStr.join("&")
  } catch (e) {
    return null
  }
}

// 获取url中的参数 a.aspx?id=123 => 123
function getQueryString(name) {
  var val = window.location.search.substr(1)
  if (isNullOrEmpty(val)) {
    return null
  }

  name = name || ""
  name = name.toLowerCase()

  var array = val.split("&")
  for (var i = 0; i < array.length; i++) {
    var temp = array[i].split("=")
    if (temp[0].toLowerCase() === name) {
      return temp.length > 1 ? temp[1] : null
    }
  }

  return null
}

function getCookie(key) {
  const value = document.cookie.match(new RegExp("(^| )" + key + "=([^;]*)(;|$)"))?.[2]
  return value ? decodeURIComponent(value) : null
}

/**
 * exp @number 默认30
 */
function setCookie(key, value, exp) {
  if (exp === 0) exp = 30 // H5环境默认30天
  // 有值
  if (exp) {
    exp = new Date().getTime() + exp * 3600 * 24 * 1000
  }
  // 无效值
  if (isNaN(exp)) {
    exp = 0
  }

  let exp_new = ""
  if (exp) {
    exp_new = new Date()
    exp_new.setTime(exp)
  }
  document.cookie = `${key}=${encodeURIComponent(value)};path=/;domain=${window.location.hostname};${exp_new ? "expires=" + exp_new.toGMTString() + ";" : ""}`
}

function removeCookie(key) {
  const exp_new = new Date()
  exp_new.setTime(exp_new.getTime() - 1)
  const cval = getCookie(key)
  if (cval != null) {
    document.cookie = `${key}=${cval};path=/;domain=${window.location.hostname};expires=${exp_new.toGMTString()};`
  }
}

//获取本地存储的值
function getLocalData(key) {
  var val = ""
  if (window.localStorage) {
    val = window.localStorage.getItem(key)
  } else {
    val = getCookie(key)
  }
  if (isNullOrEmpty(val) || val == "undefined") return ""
  return val
}

//设置本地存储的值
function setLocalData(key, val) {
  removeLocalData(key)
  if (window.localStorage) {
    window.localStorage.setItem(key, val)
  } else {
    setCookie(key, val)
  }
}

//删除本地存储
function removeLocalData(key) {
  if (window.localStorage) {
    window.localStorage.removeItem(key)
  } else {
    removeCookie(key)
  }
}

//隔位填值
function presentation(oldVcode, index, char) {
  var vcode = oldVcode.replace(/-|\ /gi, "")
  var newVCode = ""
  for (var i = 0; i < vcode.length; i++) {
    if (i % index == 0 && i > 0) {
      newVCode += char
    }
    newVCode += vcode[i]
  }
  return newVCode
}

function onReachBottom(callback) {
  const clientHeight = document.documentElement.clientHeight || document.body.clientHeight // 设备/屏幕高度
  const scrollTop = window.pageYOffset || document.documentElement.scrollTop || document.body.scrollTop
  const scrollHeight = document.body.scrollHeight == 0 ? document.documentElement.scrollHeight : document.body.scrollHeight
  if (scrollTop + clientHeight + 1 >= scrollHeight) {
    // div 到头部的距离 + 屏幕高度 = 可滚动的总高度
    if (typeof callback == "function") {
      callback()
    }
  }
}

function scrollToBottom(callback) {
  const clientHeight = document.documentElement.clientHeight || document.body.clientHeight // 设备/屏幕高度
  const scrollTop = window.pageYOffset || document.documentElement.scrollTop || document.body.scrollTop
  const scrollHeight = document.body.scrollHeight == 0 ? document.documentElement.scrollHeight : document.body.scrollHeight
  let scrollBodyHeight = scrollHeight
  // 兼容IOS小程序
  if (store.getters.isInsideMcApp_Ios) {
    scrollBodyHeight -= 64
  }
  // 当滚动到页面底部时触发
  if (scrollTop + clientHeight + 1 >= scrollBodyHeight) {
    callback && callback()
  }
}

function iosInputHandle() {
  var u = navigator.userAgent,
    flag,
    toScroll,
    isIOS = !!u.match(/\(i[^;]+;( U;)? CPU.+Mac OS X/)
  if (isIOS) {
    document.body.addEventListener("focusin", () => {
      flag = true
      clearTimeout(toScroll)
    })
    document.body.addEventListener("focusout", () => {
      flag = false
      if (!flag) {
        toScroll = setTimeout(function() {
          window.scrollTo({ top: 0, left: 0, behavior: "smooth" })
        }, 20)
      } else {
        return
      }
    })
  } else {
    return
  }
}

function getEnv() {
  const env = process.env.NODE_ENV === "development" ? "-t" : ""
  return env
}

function showToast(data) {
  Toast({
    message: data.title,
    type: data.type === "error" ? "fail" : "html",
  })
}

function showLoading(data) {
  Toast({
    type: "loading",
    message: data.title,
    forbidClick: true,
  })
}
function hideLoading() {
  Toast.clear()
}

function formatNumber(n) {
  n = n.toString()
  return n[1] ? n : "0" + n
}

function isMiniProgram(callback) {
  var ua = window.navigator.userAgent.toLowerCase()
  if (ua.indexOf("micromessenger") == -1) {
    callback(false)
  } else {
    if (!window.WeixinJSBridge || !WeixinJSBridge.invoke) {
      document.addEventListener(
        "WeixinJSBridgeReady",
        function() {
          callback(window.__wxjs_environment === "miniprogram")
        },
        false,
      )
    } else {
      callback(window.__wxjs_environment === "miniprogram")
    }
  }
}
//防止bindtap 多次点击
function throttle(fn, gapTime) {
  if (gapTime == null || gapTime == undefined) {
    gapTime = 1000
  }
  let _lastTime = null
  // 返回新的函数
  return function() {
    let _nowTime = +new Date()
    if (_nowTime - _lastTime > gapTime || !_lastTime) {
      fn.apply(this, arguments) //将this和参数传给原函数
      _lastTime = _nowTime
    }
  }
}

function setClipboardData(content) {
  const inputo = document.createElement("input")
  document.body.appendChild(inputo)
  inputo.value = content
  inputo.setAttribute("readOnly", "readOnly")
  inputo.select()
  document.execCommand("Copy")
  document.body.removeChild(inputo)
  Toast("复制成功")
}

//禁止蒙层穿透
var modalHelper = (function(className) {
  var scrollTop
  var $body = document.getElementsByTagName("body")[0]
  return {
    afterOpen: function() {
      scrollTop = window.pageYOffset || document.documentElement.scrollTop || document.body.scrollTop || 0
      if (!$body.className.includes(className)) {
        $body.className += className
      }
      window.scroll(0, 0)
    },
    beforeClose: function() {
      $body.className = $body.className.replace(new RegExp(className, "ig"), "")
      window.scroll(0, scrollTop)
    },
  }
})("body-fixed")

function querySelector(domName) {
  return new Promise(resolve => {
    const ele = document.querySelector(domName)
    const rect = ele.getBoundingClientRect()
    const res = {
      left: rect.left,
      top: rect.top,
      width: rect.width,
      height: rect.height,
    }
    resolve(res)
  })
}

function parseDateStringToMilliseconds(dateString) {
  const parts = dateString.split(" ")
  const dateParts = parts[0].split("-")
  const timeParts = parts[1].split(":")

  const year = parseInt(dateParts[0], 10)
  const month = parseInt(dateParts[1], 10) - 1
  const day = parseInt(dateParts[2], 10)
  const hours = parseInt(timeParts[0], 10)
  const minutes = parseInt(timeParts[1], 10)
  const seconds = parseInt(timeParts[2], 10)

  const date = new Date(year, month, day, hours, minutes, seconds)
  return date.getTime() // 返回毫秒数
}

export default {
  isNullOrEmpty,
  numFormat,
  numFormatWithRounding,
  stringFormat,
  milliFormat,
  toDecimal2,
  dateFormat,
  formatNumber,
  splitString,
  queryStringToObj,
  objToQueryString,
  getQueryString,
  setCookie,
  getCookie,
  removeCookie,
  getLocalData,
  setLocalData,
  removeLocalData,
  presentation,
  onReachBottom,
  scrollToBottom,
  iosInputHandle,
  getEnv,
  showToast,
  showLoading,
  hideLoading,
  isMiniProgram,
  throttle,
  setClipboardData,
  modalHelper,
  querySelector,
  parseDateStringToMilliseconds,
}
