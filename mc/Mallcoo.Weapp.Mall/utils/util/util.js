import encryptor from '../../lib/jsencrypt/index.js'

// 是否是正确的护照编号
// 规则：因私普通护照：14/15+7位数，G+8位数;因公普通护照：P.+7位数;公务护照：S.+7位数或者 S+8位数;外交护照：以D开头，D=diplomatic
function isPassPortCard(value) {
  var regRule = RegExp(/^([a-zA-z]|[0-9]){5,17}$/)
  return regRule.test(value)
}

// 是否是正确的港澳通行证编号
// 规则：字母 + 6到10位数字 + 任意字符（可选）
function isHKMacaoCard(value) {
  var regRule = RegExp(/^([A-Z]\d{6,10}(\w1)?)$/)
  return regRule.test(value)
}

// 是否是正确的台湾通行证编号
// 规则：字母 + 8数字
function isTaiwanCard(value) {
  var regRule = RegExp(/^\d{8}|^[a-zA-Z0-9]{10}|^\d{18}$/)
  return regRule.test(value)
}

// 是否是正确的军官证编号
// 规则：军/兵/士/文/职/广/（其他中文） + "字第" + 4到8位字母或数字 + "号"
function isOfficerCard(value) {
  var regRule = RegExp(/^[\u4E00-\u9FA5](字第)([0-9a-zA-Z]{4,8})(号?)$/)
  return regRule.test(value)
}
/**
 * 调用微信登录
 */
function getcodeSync() {
  return new Promise(function(reslove, reject) {
    wx.login({
      success(res) {
        reslove(res.code)
      },
      fail: function(err) {
        reject(err)
      },
    })
  })
}

function getcode(callback) {
  wx.login({
    success: function(data) {
      callback(data.code)
    },
    fail: function(err) {
      console.log('wx.login 接口调用失败，将无法正常使用开放接口等服务', err)
      callback(err)
    },
  })
}

/**
 * msg
 */
function showLoading(msg) {
  wx.showToast({
    title: msg,
    image: 'https://i1.mallcoo.cn/sp_mall/67g8y2b8-e759-4bb5-a249-c9057c6ca0a5.png', //TODO loading的icon
  })
}

function errMsg(res) {
  var msg = '加载失败，请稍后重试'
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

function showToast(msg, isIcon, duration) {
  wx.showToast({
    title: msg,
    icon: isIcon || 'none',
    duration: duration || 2000,
  })
}

/**
 *
 */
function mcDialog(title, msg, yesBtnName, yesCallback, noBtnName, noCallName) {
  wx.showModal({
    title: title,
    content: 'msg',
    showCancel: noBtnName ? true : false,
    confirmColor: 'red',
    success: function(res) {
      if (res.confirm) {
        //这里是点击了确定以后
        console.log('用户点击确定')
      } else {
        //这里是点击了取消以后
        console.log('用户点击取消')
      }
    },
  })
}

// //这个方法以后会变成判断用户是否已经登录
// var getAuthToken = function() {
//   return wx.getStorageSync('_token');
// }

/**
 * setStorageSync
 * 存入时加上时间戳
 * key:key
 * value:value
 * exp:过期时间，以天为单位，默认30天
 */
var setCookie = function(key, value, exp, path, domain) {
  if (!!key && value !== null) {
    var util = require('../../utils/util/dateUtil.js')
    path = path || '/'
    domain = domain || ''
    var expDate = new Date().getTime() + 30 * 24 * 60 * 60 * 1000
    if (typeof exp == 'number') {
      expDate = new Date().getTime() + exp * 24 * 60 * 60 * 1000
    }
    value = encodeURIComponent(value) + '|' + expDate + '|' + path + '|' + domain
    wx.setStorageSync(key, value) //同步改异步
    // wx.setStorage({
    //   key: key,
    //   data: value
    // })
  }
}

/**
 * setStorageSync
 * 存入时加上时间戳
 * key:key
 * value:value
 * exp:过期时间，以天为单位，默认30天
 */
var setCookieMinute = function(key, value, exp, path, domain) {
  if (!!key && value !== null) {
    var util = require('../../utils/util/dateUtil.js')
    path = path || '/'
    domain = domain || ''
    var expDate = new Date().getTime() + 30 * 24 * 60 * 60 * 1000
    if (typeof exp == 'number') {
      expDate = new Date().getTime() + exp * 1000
    }
    value = encodeURIComponent(value) + '|' + expDate + '|' + path + '|' + domain
    wx.setStorageSync(key, value) //同步改异步
    // wx.setStorage({
    //   key: key,
    //   data: value
    // })
  }
}

/**
 * getStorageSync
 * 取值时，验证时间戳，30天过期
 */
var getCookie = function(key, path, domain) {
  path = path || '/'
  domain = domain || ''
  if (!!key && wx.getStorageSync(key)) {
    var arrVal = wx.getStorageSync(key) ? wx.getStorageSync(key).split('|') : ''
    var expDate = arrVal[1]
    if (expDate < new Date().getTime()) {
      wx.removeStorageSync(key)
      return null
    }
    if (!path || path != arrVal[2]) {
      return null
    }
    if (!isNullOrEmpty(domain) || domain != arrVal[3]) {
      return null
    }
    //这边增加过滤undefined
    return decodeURIComponent(arrVal[0] || '')
  } else {
    return null
  }
}

var removeCookie = function(key, path, domain) {
  wx.removeStorageSync(key)
}

//深拷贝一个对象
var copy = function deepCopy(obj) {
  if (typeof obj != 'object') {
    return obj
  }
  var newobj = {}
  for (var attr in obj) {
    newobj[attr] = deepCopy(obj[attr])
  }
  return newobj
}

//覆盖原对象里面的属性 (此方法不适用于对象合并，请谨慎使用)
var extend = function(target, source) {
  for (var obj in source) {
    if (typeof source[obj] == 'object') {
      target[obj] || (source[obj] === null ? (target[obj] = null) : (target[obj] = {}))
      extend(target[obj], source[obj])
    } else {
      if (typeof target[obj] == 'undefined') {
        target[obj] = source[obj]
      }
    }
  }
  return target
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
//判断是否为空字符或null
var isNullOrEmpty = function(value) {
  if (
    value == null ||
    String.prototype.trim.call(value) === '' ||
    (typeof value == 'string' && (value.toLowerCase() == 'undefined' || value.toLowerCase() == 'null'))
  ) {
    return true
  } else {
    return false
  }
}

//是否是密码
var isPwd = function(value) {
  var tPwd = /^(?=.{6,20}$)(?![0-9]+$)(?![a-zA-Z]+$)[0-9a-zA-Z]+$/ //由数字、字母组成。
  if (value != undefined && tPwd.test(value)) {
    return true
  } else {
    return false
  }
}

//guid
function Guid(g) {
  var arr = new Array() //存放32位数值的数组
  if (typeof g == 'string') {
    //如果构造函数的参数为字符串
    initByString(arr, g)
  } else {
    initByOther(arr)
  }
  //返回一个值，该值指示 Guid 的两个实例是否表示同一个值。
  this.equals = function(o) {
    if (o && o.isGuid) {
      return this.toString() == o.toString()
    } else {
      return false
    }
  }

  //Guid对象的标记
  this.isGuid = function() {}

  //返回 Guid 类的此实例值的 String 表示形式。
  this.toString = function(format) {
    if (typeof format == 'string') {
      if (format == 'N' || format == 'D' || format == 'B' || format == 'P') {
        return toStringWithFormat(arr, format)
      } else {
        return toStringWithFormat(arr, 'D')
      }
    } else {
      return toStringWithFormat(arr, 'D')
    }
  }

  //由字符串加载
  function initByString(arr, g) {
    g = g.replace(/\{|\(|\)|\}|-/g, '')
    g = g.toLowerCase()
    if (g.length != 32 || g.search(/[^0-9,a-f]/i) != -1) {
      initByOther(arr)
    } else {
      for (var i = 0; i < g.length; i++) {
        arr.push(g[i])
      }
    }
  }

  //由其他类型加载
  function initByOther(arr) {
    var i = 32
    while (i--) {
      arr.push('0')
    }
  }

  /*
  根据所提供的格式说明符，返回此 Guid 实例值的 String 表示形式。
  N  32 位： xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
  D  由连字符分隔的 32 位数字 xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx
  B  括在大括号中、由连字符分隔的 32 位数字：{xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx}
  P  括在圆括号中、由连字符分隔的 32 位数字：(xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx)
  */
  function toStringWithFormat(arr, format) {
    switch (format) {
      case 'N':
        return arr.toString().replace(/,/g, '')
      case 'D':
        var str = arr.slice(0, 8) + '-' + arr.slice(8, 12) + '-' + arr.slice(12, 16) + '-' + arr.slice(16, 20) + '-' + arr.slice(20, 32)
        str = str.replace(/,/g, '')
        return str
      case 'B':
        var str = toStringWithFormat(arr, 'D')
        str = '{' + str + '}'
        return str
      case 'P':
        var str = toStringWithFormat(arr, 'D')
        str = '(' + str + ')'
        return str
      default:
        return new Guid()
    }
  }
}

//Guid 类的默认实例，其值保证均为零。
Guid.empty = new Guid()

//初始化 Guid 类的一个新实例。
Guid.newGuid = function() {
  var g = ''
  var i = 32
  while (i--) {
    g += Math.floor(Math.random() * 16.0).toString(16)
  }
  return new Guid(g)
}

//是否为手机号
var isMobile = function(value) {
  if (value.indexOf('-') > 0 && value.split('-')[0] != '86' && value.split('-')[1] != 'null' && value.split('-')[1] != '') {
    return true
  }
  var tMobile = /^1[0-9]\d{9}$/
  if (value != undefined && value != '' && tMobile.test(value)) {
    return true
  } else return false
}

//是否是正确的邮件格式
var isEmail = function(value) {
  var filter = /^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/
  if (value != undefined && value != '' && filter.test(value)) {
    return true
  } else {
    return false
  }
}

//是否有特殊字符（除了@和.符号）
var isSpecialChars = function(value) {
  var containSpecial = RegExp(/[(\~)(\!)(\！)(\#)(\$)(\￥)(\%)(\^)(\&)(\*)(\+)(\=)(\[)(\])(\{)(\})(\|)(\\)(\')(\")(\/)(\<)(\>)(\?)(\……)(\——)]+/)
  return containSpecial.test(value)
}

//内陆身份证：身份证号码为15位或者18位，15位时全为数字，18位前17位为数字，最后一位是校验位，可能为数字或字符X
var isCardNo = function(value) {
  var tCardNo = /(^\d{15}$)|(^\d{18}$)|(^\d{17}(\d|X|x)$)/
  if (value != undefined && value != '' && tCardNo.test(value)) {
    return true
  } else return false
}

//香港居民身份证：Ａ１２３４５６（０）
var isCardNoForHK = function(str) {
  var strValidChars = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ'
  if (str.length < 8) {
    return false
  }
  if (str.charAt(str.length - 3) == '(' && str.charAt(str.length - 1) == ')') str = str.substring(0, str.length - 3) + str.charAt(str.length - 2)
  // convert to upper case
  str = str.toUpperCase()
  // regular expression to check pattern and split
  var hkidPat = /^([A-Z]{1,2})([0-9]{6})([A0-9])$/
  var matchArray = str.match(hkidPat)
  // not match, return false
  if (matchArray == null) return false
  // the character part, numeric part and check digit part
  var charPart = matchArray[1]
  var numPart = matchArray[2]
  var checkDigit = matchArray[3]
  // calculate the checksum for character part
  var checkSum = 0
  if (charPart.length == 2) {
    checkSum += 9 * (10 + strValidChars.indexOf(charPart.charAt(0)))
    checkSum += 8 * (10 + strValidChars.indexOf(charPart.charAt(1)))
  } else {
    checkSum += 9 * 36
    checkSum += 8 * (10 + strValidChars.indexOf(charPart))
  }
  // calculate the checksum for numeric part
  for (var i = 0, j = 7; i < numPart.length; i++, j--) {
    checkSum += j * numPart.charAt(i)
  }
  // verify the check digit
  var remaining = checkSum % 11
  var verify = remaining == 0 ? 0 : 11 - remaining
  return verify == checkDigit || (verify == 10 && checkDigit == 'A')
}

//扫码
const scanQRCode = function(callback) {
  wx.scanCode({
    onlyFromCamera: false,
    scanType: ['barCode', 'qrCode'],
    success: function(res) {
      console.log(res)
      callback(res)
    },
    fail: function() {
      // wx.showToast({
      //   title: '调用微信扫码失败！',
      // })
    },
  })
}

//TODO 扫码积分，香港项目暂不部署 2024.03.14 fl
function checkIntegral(url, common) {
  if (url.indexOf('http://p') != -1 && url.indexOf('mallcoo.cn') != -1) {
    var s = url.split('?')
    url = getApp().globalData.domain + 'a/p1/?' + s[1]
    // if (url.indexOf(".m-t.") != -1) {
    //   url = "https://m-t.mallcoo.cn/a/p1/?" + s[1];
    // } else {
    //   url = "https://m.mallcoo.cn/a/p1/?" + s[1];
    // }
    getappid(url, common)
    //common.goRoutePage(url);
    return
  }
  if (url.indexOf('https:') != -1 && url.indexOf('mallcoo.cn/a/p') != -1) {
    getappid(url, common)
    return
  }
  if (url.indexOf('http://') >= 0 || url.indexOf('https://') >= 0) {
    common.goRoutePage(url, 'navigateTo', false, true)
    return
  } else {
    var api = require('../../utils/config/api.js')
    common.invokeAPI(
      api.ApiRootUrl_Custom + '/point/qrcode',
      {
        mallid: getApp().globalData.mallId,
        fn: url,
      },
      {
        successCallback: function(res) {
          common.goRoutePage(res.d, 'navigateTo', false, true)
        },
      }
    )
    return
  }
  wx.showToast({
    icon: 'none',
    duration: 2000,
    title: '请扫描正确的' + getApp().globalData.jifen + '二维码',
  })
}
function getappid(url, common) {
  var options = {}
  var parametsArr = []
  if (url != '' && url.indexOf('?') > 0) {
    parametsArr = url.substring(url.indexOf('?') + 1).split('&')
    if (parametsArr.length > 0) {
      for (var i in parametsArr) {
        options[parametsArr[i].split('=')[0]] = parametsArr[i].split('=')[1]
      }
    }
  }
  var postData = {}
  for (var key in options) {
    if (key != 'pageUrl') {
      postData[key] = options[key]
    }
  }
  common.invokeAPI(getApp().globalData.domain + 'a/p/api/Config/GetAppConfig', postData, {
    successCallback: function(res) {
      let data = res.d
      common.goRoutePage(url + '&opsdata=' + data.AppID)
    },
    errorCallback: function(res) {
      common.goRoutePage(url)
    },
  })
}
// 计算两个坐标点的距离
function getDistance(lat1, lng1, lat2, lng2) {
  var radLat1 = (lat1 * Math.PI) / 180.0
  var radLat2 = (lat2 * Math.PI) / 180.0
  var a = radLat1 - radLat2
  var b = (lng1 * Math.PI) / 180.0 - (lng2 * Math.PI) / 180.0
  var s = 2 * Math.asin(Math.sqrt(Math.pow(Math.sin(a / 2), 2) + Math.cos(radLat1) * Math.cos(radLat2) * Math.pow(Math.sin(b / 2), 2)))
  s = s * 6378.137 // EARTH_RADIUS;
  s = Math.round(s * 10000) / 10000
  return s
}

//获取带国际区号的手机号
function getInternationalMobile(code, mobile) {
  var internationalMobileCode = code
  if (!!internationalMobileCode) {
    if (internationalMobileCode == '86') {
      internationalMobileCode = ''
    } else {
      internationalMobileCode = internationalMobileCode + '-'
    }
  }
  return internationalMobileCode + mobile
}

function htmlEnCode(str) {
  var s = ''
  if (str.length == 0) return ''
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
  var s = ''
  if (str.length == 0) return ''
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
  var res = num
  if (parseInt(num) >= 1000) {
    res = num.toString().replace(/\d+/, function(n) {
      // 先提取整数部分
      return n.replace(/(\d)(?=(\d{3})+$)/g, function($1) {
        return $1 + ','
      })
    })
  }
  return res
}

const Cookie_WxOpenIDName = '_wx_openid'

//这个方法写在这儿，后面找到好一点的位置移走
//获取当前环境的微信公众号的openid
function getWxOpenId() {
  var wxOpenId = ''
  var mallid = getApp().globalData.mallId
  var wxOpenidString = getCookie(Cookie_WxOpenIDName) || '' //[{mallid:10008,wxOpenid:"123123123"},...]
  var openIdArray = []
  try {
    openIdArray = JSON.parse(wxOpenidString)
  } catch (e) {}
  openIdArray.map(function(item) {
    if (item.mallid == mallid) {
      wxOpenId = item.wxOpenid
    }
  })
  return wxOpenId
}

//设置微信公众号的openid
//2020.10.30增加入参mallid
function setWxOpenId(wxOpenId, setMallID) {
  var mallid = getApp().globalData.mallId
  if (setMallID) {
    mallid = setMallID
  }
  var wxOpenidString = getCookie(Cookie_WxOpenIDName) || '' //[{mallid:10008,wxOpenid:"123123123"},...]
  var openIdArray = []
  try {
    openIdArray = JSON.parse(wxOpenidString)
  } catch (e) {}

  var searchResult = false
  openIdArray.map(function(item, index) {
    if (item.mallid == mallid) {
      item.wxOpenid = wxOpenId
      searchResult = true
    }
  })

  if (!searchResult) {
    openIdArray.push({
      mallid: mallid,
      wxOpenid: wxOpenId,
    })
  }
  setCookie(Cookie_WxOpenIDName, JSON.stringify(openIdArray))
}

//移除当前环境中微信公众号的openid
function removeWxOpenId() {
  var mallid = getApp().globalData.mallId
  //[{mallid:10069,wxOpenid:"123123123"},{mallid:10296,wxOpenid:"123123123"}]
  var wxOpenidString = getCookie(Cookie_WxOpenIDName) || ''

  var openIdArray = []
  try {
    openIdArray = JSON.parse(wxOpenidString)
  } catch (e) {}

  var searchIndex = -1
  openIdArray.map(function(item, index) {
    if (item.mallid == mallid) {
      searchIndex = inedx
    }
  })
  if (searchIndex > -1) {
    openIdArray.splice(searchIndex, 1)
  }
  setCookie(Cookie_WxOpenIDName, JSON.stringify(openIdArray))
}

//页面滚动头部navbar背景颜色
function scrollHeaderBg(initBgColor, bgColor, scrollTop, height, o = 0.2) {
  if (scrollTop == 0) {
    return hexToRgba(initBgColor)
  } else {
    return hexToRgba(bgColor, (scrollTop / height) * o)
  }
}

//颜色值转rgba
function hexToRgba(hex, opacity = 1) {
  return hex && hex.replace(/\s+/g, '').length === 7
    ? 'rgba(' + parseInt('0x' + hex.slice(1, 3)) + ',' + parseInt('0x' + hex.slice(3, 5)) + ',' + parseInt('0x' + hex.slice(5, 7)) + ',' + opacity + ')'
    : ''
}

//使用微信内置地图查看位置
function getLocation(opts = { type: '', succFunc: function() {}, failFunc: function() {}, compFunc: function() {} }) {
  wx.getLocation({
    type: opts.type,
    success: function(res) {
      if (typeof opts.succFunc == 'function') {
        opts.succFunc(res)
      }
    },
    fail: function(res) {
      if (typeof opts.failFunc == 'function') {
        opts.failFunc(res)
      }
    },
    complete: function(res) {
      // 记录最近一次获取的位置信息
      if (res.longitude && res.latitude) {
        wx.setStorage({
          key: 'userLocation',
          data: {
            longitude: res.longitude,
            latitude: res.latitude,
          },
        })
      }
      if (typeof opts.compFunc == 'function') {
        opts.compFunc(res)
      }
    },
  })
}

function priceToYuan(price) {
  return parseFloat(price / 100.0).toFixed(2)
}

function signFigures(num, rank) {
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

function hexify(color) {
  if (!color) {
    return null
  }
  var values = color
    .replace(/rgba?\(/, '')
    .replace(/\)/, '')
    .replace(/[\s+]/g, '')
    .split(',')
  var a = parseFloat(values[3] || 1),
    r = Math.floor(a * parseInt(values[0]) + (1 - a) * 255),
    g = Math.floor(a * parseInt(values[1]) + (1 - a) * 255),
    b = Math.floor(a * parseInt(values[2]) + (1 - a) * 255)
  return '#' + ('0' + r.toString(16)).slice(-2) + ('0' + g.toString(16)).slice(-2) + ('0' + b.toString(16)).slice(-2)
}

//方便以后扩展对接电商商品详情页其他接口拆分
function handleOrignalData(changeData, orignalData) {
  // newtype changeData:{'goodsMark':商品标签 goodsIds:[],dataType:''}//首页数据 商户商品列表
  let self = this
  let api = require('../config/api.js')
  let common = require('../common.js')
  return new Promise(function(resolve, reject) {
    var url = api.ApiRootUrl_Shopping + '/product/GetExpandForList'
    common.invokeAPI(
      url,
      { mallId: getApp().globalData.mallId, ProductIds: changeData.goodsIds, IncludeStore: true },
      {
        successCallback: function(res) {
          // if (res?.d?.ProductLabelList?.length || res?.d?.ProductPreSaleList?.length) {
          let result = res.d
          // 首页分类数据处理  首页数据列表结构特殊
          if (changeData.dataType == 'home') {
            orignalData.forEach(item => {
              item.ProductChosenList.map(items => {
                //商品标签
                if (common.isNullOrEmpty(orignalData[0]?.showGoodsLable) || orignalData[0].showGoodsLable) {
                  res?.d?.ProductLabelList.forEach(itemr => {
                    if (itemr.ProductId == items.ItemID) {
                      items.goodsLable = common.formatImgUrl(itemr.LabelUrl, undefined, undefined, 0, 100, 'png')
                    }
                  })
                }
                // 即将开售标签
                if (common.isNullOrEmpty(orignalData[0]?.showExtantMark) || orignalData[0].showExtantMark) {
                  res?.d?.ProductPreSaleList.forEach(itemr => {
                    if (itemr.ProductId == items.ItemID) {
                      items.showExtantLabel = true
                    }
                  })
                }
                //优惠 拼团  秒杀活动等标签 以及价格修改
                res?.d?.ProductPriceList.forEach(itemr => {
                  if (itemr.ProductId == items.ItemID) {
                    items.PromotionTypeList = itemr.PromotionTypeList
                    if (!!itemr.ActivityPrice) {
                      items.Bonus = itemr.ActivityPrice.Points
                      items.Point = itemr.ActivityPrice.Points
                      items.Price = itemr.ActivityPrice.Price
                    }
                  }
                })
                //已售罄标签
                res?.d?.ProductStoreList.forEach(itemstore => {
                  if (itemstore.ProductId == items.ItemID && !itemstore.HaveStore) {
                    items.showExtSaleOut = -1
                  }
                })
              })
            })
          } else {
            orignalData.forEach(item => {
              if (common.isNullOrEmpty(orignalData[0]?.showGoodsLable) || orignalData[0].showGoodsLable) {
                res?.d?.ProductLabelList.forEach(itemr => {
                  if (itemr.ProductId == item.ProductId) {
                    item.goodsLable = common.formatImgUrl(itemr.LabelUrl, undefined, undefined, 0, 100, 'png')
                  }
                })
              }
              if (common.isNullOrEmpty(orignalData[0]?.showExtantMark) || orignalData[0].showExtantMark) {
                res?.d?.ProductPreSaleList.forEach(itemr => {
                  if (itemr.ProductId == item.ProductId) {
                    item.showExtantLabel = true
                  }
                })
              }
              res?.d?.ProductPriceList.forEach(itemr => {
                if (itemr.ProductId == item.ProductId) {
                  item.PromotionTypeList = itemr.PromotionTypeList
                  if (!!itemr.ActivityPrice) {
                    item.Bonus = itemr.ActivityPrice.Points
                    item.Point = itemr.ActivityPrice.Points
                    item.Price = itemr.ActivityPrice.Price
                    item.url = `${item.url}&propertyValueIds=${itemr.ActivityPrice.PropertyValueIds}`
                    if (itemr.ActivityPrice.MarketPrice) {
                      item.MarketPrice = itemr.ActivityPrice.MarketPrice
                    }
                  }
                }
              })
              //已售罄标签
              res?.d?.ProductStoreList.forEach(itemstore => {
                if ((itemstore.ProductId == item.ItemID || itemstore.ProductId == item.ID) && !itemstore.HaveStore) {
                  item.showExtSaleOut = true
                }
              })
            })
          }
          // }
          resolve(orignalData)
        },
        errorCallBack: function(error) {
          reject(orignalData)
        },
      }
    )
  })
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
    Object.keys(obj).forEach(key => {
      result[key.replace(key[0], key[0].toUpperCase())] = transformObjectPropertyFirstWordToUpperCase(obj[key])
    })
  } else if (Array.isArray(obj) && Object.prototype.toString.call(obj[0]) === '[object Object]') {
    result = obj.map(item => {
      return transformObjectPropertyFirstWordToUpperCase(item)
    })
  } else {
    result = obj
  }
  return result
}

// 解码URL多次编码
function deepDecodeURIComponent(targetURL) {
  return (function fn() {
    var finished =
      !targetURL ||
      targetURL.startsWith('//') ||
      targetURL.startsWith('/') ||
      targetURL.startsWith('a/') ||
      targetURL.startsWith('v/') ||
      targetURL.startsWith('https://') ||
      targetURL.startsWith('http://') ||
      targetURL.startsWith('plugin-private://')
    if (!finished) {
      targetURL = decodeURIComponent(targetURL)
      fn()
    }
    return targetURL
  })()
}
function strWrap(val, maxlength) {
  if (val && val.length > maxlength) {
    const count = Math.floor(val.length / maxlength)
    let str = ''
    for (let i = 0; i < count; i++) {
      str += `${val.slice(maxlength * i, maxlength * (i + 1))}\n`
    }
    return `${str}${val.slice(maxlength * count, val.length)}`
  }
  return val
}

// 同步查询DOM模型信息
function queryElementInfoSync(ele, _this = null) {
  return new Promise((resolve, reject) => {
    const dom = _this ? wx.createSelectorQuery().in(_this) : wx.createSelectorQuery()
    dom
      .select(ele)
      .boundingClientRect(res => {
        if (res != null) {
          resolve(res)
        } else {
          resolve(null)
        }
      })
      .exec()
  })
}

//根据配置文件中的“domain”配置的值，获取到环境（正式、测试）及一级域名
function getDomainArr(str) {
  let f_domain = str.match(/\.([^/]+)/)[1]
  let env = str.includes('https://m.') ? '' : str.includes('m-t.') ? '-t' : '-p'
  return { f_domain, env }
}

/**
 * 获取ip地址
 */
function getIP() {
  return new Promise(resolve => {
    if (wx.canIUse('getLocalIPAddress')) {
      try {
        wx.getLocalIPAddress({
          success: res => {
            if (!res.localip || res.localip === '0.0.0.0') {
              res.localip = 'unknown'
            }
            resolve(res.localip)
          },
          fail: () => {
            resolve('unknown')
          },
        })
      } catch (e) {
        resolve('unknown')
      }
    } else {
      resolve('unknown')
    }
  })
}

module.exports = {
  showLoading,
  showToast,
  mcDialog,
  errMsg,
  copy,
  extend,
  isNullOrEmpty,
  isPwd,
  Guid,
  throttle,
  isMobile,
  isEmail,
  isSpecialChars,
  isCardNo,
  isCardNoForHK,
  isPassPortCard,
  isHKMacaoCard,
  isTaiwanCard,
  isOfficerCard,
  getcode,
  getcodeSync,
  setCookie,
  getCookie,
  setCookieMinute,
  scanQRCode,
  checkIntegral,
  getDistance,
  removeCookie,
  getInternationalMobile,
  htmlEnCode,
  htmlDeCode,
  numFormat,
  numSeparateFormat,
  priceToYuan,
  signFigures,
  //wxopenid的特殊操作
  getWxOpenId,
  setWxOpenId,
  removeWxOpenId,
  hexToRgba,
  scrollHeaderBg,
  getLocation,
  hexify,
  handleOrignalData,
  transformObjectPropertyFirstWordToUpperCase,
  deepDecodeURIComponent,
  queryElementInfoSync,
  strWrap,
  getDomainArr,
  encryptJson: encryptor.encryptJson,
  getIP,
}
