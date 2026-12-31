import siteCommon from '../config/site'
import storage from './storage'
import netUtil from './netUtil'
import store from '@/store/index'

// 格式化接口报错信息
function errMsg(res) {
  let msg = '加载失败，请稍后重试'

  if (res) {
    if (res.e) {
      msg = res.e
    } else {
      msg = '加载失败，请稍后重试'
    }

    if (res.m) {
      msg += '(code:' + res.m + ')'
    }
  }

  return msg
}

// 计算两个坐标点的距离
function getDistance(lat1, lng1, lat2, lng2) {
  const radLat1 = (lat1 * Math.PI) / 180.0
  const radLat2 = (lat2 * Math.PI) / 180.0
  const a = radLat1 - radLat2
  const b = (lng1 * Math.PI) / 180.0 - (lng2 * Math.PI) / 180.0
  let s = 2 * Math.asin(Math.sqrt(Math.pow(Math.sin(a / 2), 2) + Math.cos(radLat1) * Math.cos(radLat2) * Math.pow(Math.sin(b / 2), 2)))
  s = s * 6378.137 // EARTH_RADIUS;

  s = Math.round(s * 10000) / 10000
  return s
}

//获取带国际区号的手机号
function getInternationalMobile(code, mobile) {
  let internationalMobileCode = code

  if (internationalMobileCode) {
    if (internationalMobileCode === '86') {
      internationalMobileCode = ''
    } else {
      internationalMobileCode = internationalMobileCode + '-'
    }
  }

  return internationalMobileCode + mobile
}

function htmlEnCode(str) {
  let s = ''
  if (str.length === 0) return ''
  s = str.replace(/&/g, '&gt;')
  s = s.replace(/</g, '&lt;')
  s = s.replace(/>/g, '&gt;')
  s = s.replace(/    /g, '&nbsp;')
  s = s.replace(/\'/g, "'")
  s = s.replace(/\"/g, '&quot;')
  s = s.replace(/\n/g, '<br>')
  return s
}

function htmlDeCode(str) {
  let s = ''
  if (str.length === 0) return ''
  s = str.replace(/&amp;/g, '&')
  s = s.replace(/&lt;/g, '<')
  s = s.replace(/&gt;/g, '>')
  s = s.replace(/&nbsp;/g, '    ')
  s = s.replace(/'/g, "'")
  s = s.replace(/&quot;/g, '"')
  s = s.replace(/<br>/g, '\n')
  s = s.replace(/&#39;/g, "'")
  return s
}

//数字格式化，四舍五入
//@s:数字
//@n:位数
function numFormat(s, n) {
  n = n >= 0 && n <= 20 ? n : 2
  s = parseFloat((s + '').replace(/[^\d\.-]/g, '')).toFixed(n) + ''
  return s
}

//数字添加千位分隔符 数字的整数部分每三位一组，以“，”分节。小数部分不分节
function numSeparateFormat(num) {
  let res = num

  if (parseInt(num) >= 1000) {
    res = num.toString().replace(/\d+/, function (n) {
      // 先提取整数部分
      return n.replace(/(\d)(?=(\d{3})+$)/g, function ($1) {
        return $1 + ','
      })
    })
  }

  return res
}

function priceToYuan(price) {
  return parseFloat(price / 100.0).toFixed(2)
}

function signFigures(num, rank) {
  rank = rank || 10
  if (!num) return 0
  const sign = num / Math.abs(num)
  const number = num * sign
  const temp = rank - 1 - Math.floor(Math.log10(number))
  let ans = 0.0

  if (temp > 0) {
    ans = parseFloat(number.toFixed(temp))
  } else if (temp < 0) {
    ans = Math.round(number / Math.pow(10, temp)) * temp
  } else {
    ans = Math.round(number)
  }

  return ans * sign
}

//颜色值转rgba
function hexToRgba(hex, opacity = 1) {
  return hex && hex.replace(/\s+/g, '').length === 7 ? 'rgba(' + parseInt('0x' + hex.slice(1, 3)) + ',' + parseInt('0x' + hex.slice(3, 5)) + ',' + parseInt('0x' + hex.slice(5, 7)) + ',' + opacity + ')' : ''
}

//页面滚动头部navbar背景颜色
function scrollHeaderBg(initBgColor, bgColor, scrollTop, height, o = 0.2) {
  if (scrollTop === 0) {
    return hexToRgba(initBgColor)
  } else {
    return hexToRgba(bgColor, (scrollTop / height) * o)
  }
}

function hexify(color) {
  if (!color) {
    return null
  }

  const values = color
    .replace(/rgba?\(/, '')
    .replace(/\)/, '')
    .replace(/[\s+]/g, '')
    .split(',')
  const a = parseFloat(values[3] || 1)
  const r = Math.floor(a * parseInt(values[0]) + (1 - a) * 255)
  const g = Math.floor(a * parseInt(values[1]) + (1 - a) * 255)
  const b = Math.floor(a * parseInt(values[2]) + (1 - a) * 255)
  return '#' + ('0' + r.toString(16)).slice(-2) + ('0' + g.toString(16)).slice(-2) + ('0' + b.toString(16)).slice(-2)
}

// 获取url中的参数 a.aspx?id=123 => 123
/**
 *
 * @param {*} url
 * @param {*} k
 * @returns string|undefined
 */
function getQueryString(url, k) {
  const reg = new RegExp(`(?:\\?|&)${k}=([^&#]*)`)
  const s = url.match(reg)
  return s?.[1]
}

function matchUrl(url) {
  const dicData = {
    '{mid}': store.getters.mid,
    '{token}': encodeURIComponent(storage.getCookie(siteCommon.Cookie_TokenName)),
    '{mobile}': storage.getCookie('_mobile'),
    '{uid}': netUtil.getUid(),
  }

  return url.replace(/\{[^{^}]*\}/g, function (index) {
    return dicData[index]
  })
}

//a=1&b=2 => {a:1,b:2}
function queryStringToObj(val, separator, needDecode = true) {
  if (!val) {
    return null
  }
  const data = {}
  try {
    separator = separator || '&'
    const array = val.split(separator)
    for (let i = 0; i < array.length; i++) {
      const temp = array[i].split('=')
      data[temp[0]] = needDecode ? decodeURIComponent(temp[1]) : temp[1]
    }
    return data
  } catch (e) {
    return null
  }
}

//{a:1,b:2} => a=1&b=2
function objToQueryString(obj, needEncode = true) {
  var queStr = []
  try {
    for (var i in obj) {
      const v = needEncode ? encodeURIComponent(obj[i]) : obj[i]
      if (!obj.hasOwnProperty(i) || obj[i] == null) {
        continue
      }
      queStr.push(i + '=' + v)
    }

    return queStr.join('&')
  } catch (e) {
    return null
  }
}

function getShareUrl({ url = '', parameter = '' } = {}) {
  // 空值获取当前页面分享地址
  if (!url) {
    const currPage = getCurrentPages()[getCurrentPages().length - 1]
    if (currPage.$page.options && Object.keys(currPage.$page.options).length) {
      url = `${currPage.$page.path}?${objToQueryString(currPage.$page.options)}`
    } else {
      url = `${currPage.$page.fullPath}`
    }
  }
  const sharePageUrl = parameter !== '' ? (url.indexOf('?') !== -1 ? `${url}&${parameter}` : `${url}?${parameter}`) : url
  const u = `/v/index/index?mid=${this.$store.getters.mid}&url=${encodeURIComponent(sharePageUrl)}`
  return u
}

//手机号码脱敏，支持国际号码，国际号码请用-分割
function mobileDimmed(mobile, noNeedAreaCode) {
  const areaSplitChar = '-' //默认的国际区号分割字符

  const defaultAreaCode = '+86' //默认的国际区号

  const displayCount = 3 //显示的宽度

  const starChar = '*' //脱敏规则，使用区号不隐藏，号码段前面三位和后面三位不隐藏，其他的都不用*表示

  if (!mobile || typeof mobile !== 'string') {
    return ''
  }

  const isAreaMobile = mobile.indexOf(areaSplitChar) > 0
  const prefix = isAreaMobile ? '+' + mobile.split(areaSplitChar)[0] : defaultAreaCode //设置需要模糊处理的手机号码

  let dimmedMobile = mobile

  if (isAreaMobile) {
    dimmedMobile = mobile.substring(mobile.indexOf(areaSplitChar) + 1)
  }

  if (dimmedMobile.length > displayCount * 2) {
    const repeatStarCount = dimmedMobile.length - displayCount * 2 //重复star的数量

    dimmedMobile = dimmedMobile.substring(0, displayCount) + starChar.repeat(repeatStarCount) + dimmedMobile.substring(dimmedMobile.length - displayCount)
  }

  if (noNeedAreaCode) {
    return dimmedMobile
  }

  return prefix + ' ' + dimmedMobile
}

function formatNumber(n) {
  n = n.toString()
  return n[1] ? n : '0' + n
}

function formatTime(date, format = '/') {
  const year = date.getFullYear()
  const month = date.getMonth() + 1
  const day = date.getDate()
  const hour = date.getHours()
  const minute = date.getMinutes()
  const second = date.getSeconds()
  return [year, month, day].map(formatNumber).join(format) + ' ' + [hour, minute, second].map(formatNumber).join(':')
}

function formatMinutesToDay(time) {
  var days = time / 60 / 24
  var daysRound = Math.floor(days)
  var hours = time / 60 - 24 * daysRound
  var hoursRound = Math.floor(hours)
  var minutes = time - 24 * 60 * daysRound - 60 * hoursRound
  var minutesRound = Math.floor(minutes)
  var str = (daysRound > 0 ? daysRound + '天' : '') + (daysRound > 0 || hoursRound > 0 ? hoursRound + '小时' : '') + (minutesRound > 0 ? minutesRound + '分钟' : '')
  return str
}

function formatSecondsToDay(time) {
  var totalSeconds = Math.floor(time)
  var days = Math.floor(totalSeconds / (24 * 60 * 60))
  var hours = Math.floor((totalSeconds % (24 * 60 * 60)) / (60 * 60))
  var minutes = Math.floor((totalSeconds % (60 * 60)) / 60)
  var seconds = totalSeconds % 60
  var str = (days > 0 ? days + '天' : '') + (hours + '小时') + (minutes + '分钟') + (seconds + '秒')
  return str
}

//时间格式化
//@date:日期 Date
//@format:yyMMddmmHHss String
function dateFormat(date, format) {
  if (!(date instanceof Date)) {
    date = date.replace(/-/g, '/').replace('T', ' ')
    date = new Date(date)
  }

  const o = {
    'y+': date.getYear() + 1,
    //year
    'M+': date.getMonth() + 1,
    //month
    'd+': date.getDate(),
    //day
    'H+': date.getHours(),
    //hour
    'm+': date.getMinutes(),
    //minute
    's+': date.getSeconds(),
    //second
    'q+': Math.floor((date.getMonth() + 3) / 3),
    //quarter
    S: date.getMilliseconds(), //millisecond
  }
  if (/(y+)/.test(format)) {
    format = format.replace(RegExp.$1, (date.getFullYear() + '').substr(4 - RegExp.$1.length))
  }

  for (const k in o) {
    if (new RegExp('(' + k + ')').test(format)) {
      format = format.replace(RegExp.$1, RegExp.$1.length === 1 ? o[k] : ('00' + o[k]).substr(('' + o[k]).length))
    }
  }

  return format
}

function dateSlotFromat(date) {
  if (date.indexOf('-')) {
    date = date.replace('-', '/').replace('-', '/')
  }

  const oldTime = new Date(date)
  const nowTime = new Date()
  const difMinute = (nowTime - oldTime) / 1000 / 60

  if (difMinute <= 1) {
    //1分钟内，显示刚刚
    return '刚刚'
  }

  if (difMinute <= 60) {
    //一个小时以内显示具体多少分钟
    return Math.round(difMinute) + '分钟前'
  }

  const difHour = difMinute / 60

  if (difHour <= 24) {
    //一天内显示多少小时
    return Math.round(difHour) + '小时前'
  }

  const difDay = difHour / 24

  if (difDay <= 3) {
    //三天以内显示具体多少天
    return Math.round(difDay) + '天前'
  }

  //显示年月日时分
  return date.substring(0, 16)
}

//判断是前天、昨天、今天、明天、后天
function judgeDate(d) {
  const targetDay = new Date(d + '+0800')
  const today = new Date()

  const t1_start = new Date(dateFormat(targetDay, 'yyyy/MM/dd')).getTime()
  const t0_start = new Date(dateFormat(today, 'yyyy/MM/dd')).getTime()

  const t1 = targetDay.getTime()
  const t0 = today.getTime()

  const num = t0 - t1
  const count = (num > 0 ? t0 - t1_start : t1 - t0_start) / (24 * 60 * 60 * 1000)

  if (count < 1) {
    return '今天'
  } else if (count >= 1 && count < 2) {
    return num > 0 ? '昨天' : '明天'
  } else if (count >= 2 && count < 3) {
    return num > 0 ? '前天' : '后天'
  } else {
    return dateFormat(targetDay, 'yyyy-MM-dd')
  }
}

//获取昨天、前天、明天、后天的日期。
//昨天的日期，num就是-1， 前天的就是-2，依次类推。str表示年月日间的分割方式。
function getDay(num, str) {
  const today = new Date()
  const nowTime = today.getTime()
  const ms = 24 * 3600 * 1000 * num
  today.setTime(parseInt(nowTime + ms))
  const oYear = today.getFullYear()
  let oMoth = (today.getMonth() + 1).toString()
  if (oMoth.length <= 1) oMoth = '0' + oMoth
  let oDay = today.getDate().toString()
  if (oDay.length <= 1) oDay = '0' + oDay
  return oYear + str + oMoth + str + oDay
}

//秒杀，获取时间段
function getTimePeriod(num) {
  const h = Number(num)
  let h1 = h
  let h2 = h + 1
  if (h < 10) {
    h1 = `0${h}`
    h2 = `${h + 1}`
  }
  return {
    start: `${h1}:00:00`,
    end: `${h2}:59:59`,
    period: h,
  }
}

// rpx转px
function rpx2px(value) {
  const rate = uni.getSystemInfoSync().windowWidth / 750
  return Number(rate * value).toFixed(0)
}

function toNullTrim(vaule) {
  return vaule == null ? '' : vaule
}

/**
 * 转换对象属性首字母为大写
 * @param {*} obj
 * @returns
 */
function transformObjectPropertyFirstWordToUpperCase(obj) {
  let result = null
  if (Object.prototype.toString.call(obj) === '[object Object]') {
    result = {}
    Object.keys(obj).forEach((key) => {
      result[key.replace(key[0], key[0].toUpperCase())] = transformObjectPropertyFirstWordToUpperCase(obj[key])
    })
  } else if (Array.isArray(obj) && Object.prototype.toString.call(obj[0]) === '[object Object]') {
    result = obj.map((item) => {
      return transformObjectPropertyFirstWordToUpperCase(item)
    })
  } else {
    result = obj
  }
  return result
}

const formatDuring = (ms) => {
  const d = parseInt(ms / (1000 * 60 * 60 * 24))
  const h = parseInt((ms % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60))
  const m = parseInt((ms % (1000 * 60 * 60)) / (1000 * 60))
  const s = (ms % (1000 * 60)) / 1000
  return (d ? d + '天' : '') + (h ? (h < 10 ? '0' + h : h) + '时' : '') + (m ? (m < 10 ? '0' + m : m) + '分' : '') + (s ? (s < 10 ? '0' + s : s) : '00') + '秒'
}

export default {
  errMsg,
  getDistance,
  getInternationalMobile,
  htmlEnCode,
  htmlDeCode,
  numFormat,
  numSeparateFormat,
  priceToYuan,
  signFigures,
  hexToRgba,
  scrollHeaderBg,
  hexify,
  getQueryString,
  matchUrl,
  queryStringToObj,
  objToQueryString,
  getShareUrl,
  mobileDimmed,
  formatNumber,
  formatTime,
  formatMinutesToDay,
  formatSecondsToDay,
  dateFormat,
  dateSlotFromat,
  judgeDate,
  getDay,
  getTimePeriod,
  rpx2px,
  toNullTrim,
  transformObjectPropertyFirstWordToUpperCase,
  formatDuring,
}
