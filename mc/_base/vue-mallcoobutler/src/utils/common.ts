import { useUserStore } from '@/store/user'
import router from '../router/index'
import { showToast } from '@nutui/nutui'
import { appScanQRCode, appOpenNewPage } from './appbridge'
import wx from 'weixin-js-sdk'

// 函数防抖
export function useDebounce<T = unknown>(fn: (...args: any[]) => T, delay = 500) {
  const timerId = ref<any>(null)

  return (...args: any[]) => {
    if (timerId.value) {
      clearTimeout(timerId.value)
    }

    timerId.value = setTimeout(() => {
      fn(...args)
      timerId.value = null
    }, delay)
  }
}
// 时间格式化
// @date:日期 Date
// @format:yyMMddmmHHss String
export function dateFormat(date: any, format: string) {
  if (!(date instanceof Date)) {
    date = date.replace(/-/g, '/').replace('T', ' ')
    date = new Date(date)
  }

  const o = {
    'y+': date.getYear() + 1, // year
    'M+': date.getMonth() + 1, // month
    'd+': date.getDate(), // day
    'H+': date.getHours(), // hour
    'm+': date.getMinutes(), // minute
    's+': date.getSeconds(), // second
    'q+': Math.floor((date.getMonth() + 3) / 3), // quarter
    S: date.getMilliseconds(), // millisecond
  }
  if (/(y+)/.test(format)) {
    format = format.replace(RegExp.$1, `${date.getFullYear()}`.substr(4 - RegExp.$1.length))
  }
  for (const k in o) {
    if (new RegExp(`(${k})`).test(format)) {
      format = format.replace(RegExp.$1, RegExp.$1.length == 1 ? o[k] : `00${o[k]}`.substr(`${o[k]}`.length))
    }
  }
  return format
}
//useModel
const cacheMap = new WeakMap()
export function useVModel(props: any, propName: any, emit: any) {
  return computed({
    get() {
      if (cacheMap.has(props[propName])) {
        return cacheMap.get(props[propName])
      }
      const proxy = new Proxy(props[propName], {
        get(target, key) {
          return Reflect.get(target, key)
        },
        set(target, key, value) {
          emit('update:' + propName, {
            ...target,
            [key]: value,
          })
          return true
        },
      })
      cacheMap.set(props[propName], proxy)
      return proxy
    },
    set(val) {
      emit('update:' + propName, val)
    },
  })
}

//手机号中间四位隐藏
export function hideMobile(tel: number) {
  const telNum = tel.toString()
  const reg = /^(d{3})d{4}(d{4})$/
  return telNum.replace(reg, '$1****$2')
}

//needResult: 默认为0，扫描结果由微信处理，1则直接返回扫描结果(可被处理的)，
//t: 默认为0，直接返回url；1则返回带返回接口参数的url;2则返回callback
//url: 当needResult 为 1 时，扫码返回的结果
export function scanQRCode(needResult: any, t: any, url: string, callback: any) {
  if (useUserStore().platform === '1' || useUserStore().platform === '2') {
    //调用原生
    appScanQRCode(callback)
  } else if (useUserStore().platform === 'miniprogram' || useUserStore().platform === 'weixinh5') {
    //检查微信客户端是否支持该api
    wx.ready(function () {
      wx.checkJsApi({
        jsApiList: ['scanQRCode'],
        success: function (res: any) {
          if (res.errMsg == 'checkJsApi:ok') {
            //如果支持
            if (res?.checkResult?.scanQRCode) {
              wx.scanQRCode({
                needResult: needResult || 0, // 默认为0，扫描结果由微信处理，1则直接返回扫描结果(可被处理的)，
                scanType: ['qrCode', 'barCode'], // 可以指定扫二维码还是条形码，默认二者都有
                success: function (res01) {
                  var result = res01.resultStr // CODE_128,957019614694219
                  var isbc = 0
                  if (result.indexOf(',') > -1 && result.substr(0, 5).toLowerCase() == 'code_') {
                    //条形码
                    result = result.substr(result.indexOf(',') + 1)
                  }
                  callback(result)
                },
                fail: error => {
                  showToast.fail('扫码失败')
                },
              })
            } else {
              showToast.fail('您的微信客户端版本不支持该操作')
            }
          } else if (res.errMsg == 'config:invalid appid') {
            return
          } else {
          }
        },
      })
    })
  } else {
    showToast.fail('当前环境不支持')
  }
}
/**
 *
 * @param url
 * @param use_Router //内部跳转的
 */
export function openNewPage(url: string, isReplace?: boolean) {
  const { platform } = useUserStore()
  if (['1', '2'].includes(platform)) {
    if (url.startsWith('/')) {
      url = `${config.local}${url}`
    }
    appOpenNewPage(url)
  } else {
    const qIndex = url.indexOf('?')
    const qUrl = qIndex === -1 ? url : url.substring(0, qIndex) // 判断是否存在问号，并提取前面的部分
    const findpath = router.options?.routes[0]?.children.filter((item: any) => qUrl.indexOf(item.path) > -1)
    if (findpath?.length > 0) {
      const index = url.indexOf('?')
      let query: any
      if (index > -1) {
        query = Object.fromEntries(new URLSearchParams(url.substring(index, url?.length)).entries())
      }
      if (isReplace) {
        router?.replace({
          name: findpath[0].name,
          query: query,
        })
      } else {
        router?.push({
          name: findpath[0].name,
          query: query,
        })
      }
    } else {
      //找到本地匹配的地址
      if (isReplace) {
        window.location.replace(url)
      } else {
        window.location.href = url
      }
    }
  }
}

//判断是否为空字符或null
export function isNullOrEmpty(value: any) {
  if (value == null || String.prototype.trim.call(value) === '' || (typeof value === 'string' && (value.toLowerCase() === 'undefined' || value.toLowerCase() === 'null'))) {
    return true
  } else {
    return false
  }
}

export function stringFormat() {
  if (arguments.length === 0) return null
  let str = arguments[0]
  for (let i = 1; i < arguments.length; i++) {
    const re = new RegExp('\\{' + (i - 1) + '\\}', 'gm')
    str = str.replace(re, arguments[i])
  }
  return str
}
export function isMobile(value: string) {
  if (value.indexOf('-') > 0 && value.split('-')[0] != '86' && value.split('-')[1] != 'null' && value.split('-')[1] != '') {
    return true
  }
  const tMobile = /^1[0-9]\d{9}$/
  if (value != undefined && value != '' && tMobile.test(value)) {
    return true
  }
  return false
}

export function isMiniProgram(callback) {
  var ua = window.navigator.userAgent.toLowerCase()
  if (ua.indexOf('micromessenger') == -1) {
    callback(false)
  } else {
    if (!window.WeixinJSBridge || !WeixinJSBridge.invoke) {
      document.addEventListener(
        'WeixinJSBridgeReady',
        function () {
          callback(window.__wxjs_environment === 'miniprogram')
        },
        false
      )
    } else {
      callback(window.__wxjs_environment === 'miniprogram')
    }
  }
}

export function iosInputHandle() {
  var u = navigator.userAgent,
    flag,
    toScroll,
    isIOS = !!u.match(/\(i[^;]+;( U;)? CPU.+Mac OS X/)
  if (isIOS) {
    document.body.addEventListener('focusin', () => {
      flag = true
      clearTimeout(toScroll)
    })
    document.body.addEventListener('focusout', () => {
      flag = false
      if (!flag) {
        toScroll = setTimeout(function () {
          window.scrollTo({ top: 0, left: 0, behavior: 'smooth' })
        }, 20)
      } else {
        return
      }
    })
  } else {
    return
  }
}

/**
 * 将金额部位至百分位
 * @param {string|float} x
 * return {string}
 */
export function toDecimal2(x) {
  var f = parseFloat(x)
  if (isNaN(f)) {
    return false
  }
  var f = Math.round(x * 100) / 100
  var s = f.toString()
  var rs = s.indexOf('.')
  if (rs < 0) {
    rs = s.length
    s += '.'
  }
  while (s.length <= rs + 2) {
    s += '0'
  }
  return s
}

export function priceToYuan(price, round = true) {
  if (round) {
    return parseFloat(price / 100.0).toFixed(2)
  }
  return parseFloat(Math.floor(price) / 100.0).toFixed(2)
}

export function formatNumber(n) {
  n = n.toString()
  return n[1] ? n : '0' + n
}

export function onReachBottom(callback) {
  var clientHeight = document.documentElement.clientHeight || document.body.clientHeight // 设备/屏幕高度
  var scrollTop = window.pageYOffset || document.documentElement.scrollTop || document.body.scrollTop
  var scrollHeight = document.body.scrollHeight == 0 ? document.documentElement.scrollHeight : document.body.scrollHeight
  if (scrollTop + clientHeight + 1 >= scrollHeight) {
    // div 到头部的距离 + 屏幕高度 = 可滚动的总高度
    if (typeof callback == 'function') {
      callback()
    }
  }
}

// 返回首页
export function goHomePage() {
  const { platform } = useUserStore()
  if (platform === 'miniprogram') {
    wx.miniProgram.reLaunch({
      url: `/pages/home/index?type=jump&targeturl=${encodeURIComponent(config.local + '/#main/index')}`,
    })
  } else if (['1', '2'].includes(platform)) {
    appOpenNewPage(`${config.local}/m/butler/home/index`)
  } else {
    window.location.href = `${config.local}/m/butler/home/index`
  }
}

const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/

// 测试一些邮箱地址
const testEmails = ['test@example.com', 'user.name+tag+sorting@example.com', 'user@sub.example.com', 'user@123.123.123.123', 'user@[IPv6:2001:db8::1]', 'plainaddress', '@missingusername.com', 'username@.com']

testEmails.forEach(email => {
  const isValid = emailRegex.test(email)
  console.log(`${email} is ${isValid ? 'valid' : 'invalid'}`)
})
