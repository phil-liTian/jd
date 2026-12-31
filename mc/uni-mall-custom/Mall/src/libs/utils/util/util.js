import Vue from 'vue'
import axios from './request'
import store from '@/store/index'
import Storage from './storage'
import common from '../common'
import CryptoJS from 'crypto-js'

function showLoading(msg) {
  uni.showToast({
    title: msg,
    image: '/@sources_i1/sp_mall/67g8y2b8-e759-4bb5-a249-c9057c6ca0a5.png', //TODO loading的icon
  })
}

function showToast(msg, isIcon, duration) {
  uni.showToast({
    title: msg,
    icon: isIcon || 'none',
    duration: duration || 2000,
  })
}

//深拷贝一个对象
function copy(obj) {
  if (typeof obj !== 'object') {
    return obj
  }

  const newobj = {}

  for (const attr in obj) {
    newobj[attr] = copy(obj[attr])
  }

  return newobj
}

//覆盖原对象里面的属性
function extend(target, source) {
  for (const obj in source) {
    if (typeof source[obj] === 'object') {
      target[obj] || (target[obj] = {})
      extend(target[obj], source[obj])
    } else {
      if (typeof target[obj] === 'undefined') {
        target[obj] = source[obj]
      }
    }
  }

  return target
}

//节流 (多次点击, 图片懒加载，ajax数据请求加载)
function throttle(fn, gapTime) {
  if (gapTime == null || gapTime === undefined) {
    gapTime = 1000
  }

  let _lastTime = null // 返回新的函数

  return function () {
    const _nowTime = +new Date()

    if (_nowTime - _lastTime > gapTime || !_lastTime) {
      fn.apply(this, arguments) //将this和参数传给原函数

      _lastTime = _nowTime
    }
  }
}

// 防抖（滚动）
function debounce(func, wait, immediate) {
  var timeout, result
  function debounced() {
    var context = this,
      args = arguments
    if (timeout) clearTimeout(timeout)
    if (immediate) {
      var callNow = !timeout
      timeout = setTimeout(function () {
        result = func.apply(context, args)
      }, wait)
      if (callNow) result = func.apply(context, args)
    } else {
      timeout = setTimeout(function () {
        result = func.apply(context, args)
      }, wait)
    }
    return result
  }
  debounced.cancel = function () {
    cleatTimeout(timeout)
    timeout = null
  }
  return debounced
}

async function checkIntegral(url, common) {
    if (url.includes('a/code/v2/')) {
       common.goRoutePage({ url })
       return
    }
  const host = this.$store.getters.host
  console.log(host,'hostddd',this.$store.getters)
  if (url.indexOf('http://p') !== -1 && url.indexOf(host) !== -1) {
    const s = url.split('?')
    url = `${store.getters.domain}a/p?${s[1]}`
    getappid(url, common)
    return
  }

  if (url.indexOf('https:') !== -1 && url.indexOf(`${host}/a/p`) !== -1) {
    getappid(url, common)
    return
  }

  if (url.indexOf('http://') >= 0 || url.indexOf('https://') >= 0) {
    common.goRoutePage({ url })
  } else {
    const res = await axios({
      url: `api/custom/point/qrcode`,
      data: {
        mallid: store.getters.mid,
        fn: url,
      },
    })
    if (res.m === 1) {
      common.goRoutePage({ url: res.d })
    }
  }
}

async function getappid(url, common) {
  const options = {}
  let parametsArr = []

  if (url !== '' && url.indexOf('?') > 0) {
    parametsArr = url.substring(url.indexOf('?') + 1).split('&')

    if (parametsArr.length > 0) {
      for (const i in parametsArr) {
        options[parametsArr[i].split('=')[0]] = parametsArr[i].split('=')[1]
      }
    }
  }

  const postData = {}

  for (const key in options) {
    if (key !== 'pageUrl') {
      postData[key] = options[key]
    }
  }

  const res = await axios({
    url: `a/p/api/Config/GetAppConfig`,
    data: postData,
  })
  if (res.m === 1) {
    common.goRoutePage({ url: url + '&opsdata=' + res.d.AppID })
  } else {
    common.goRoutePage({ url })
  }
}

//方便以后扩展对接电商商品详情页其他接口拆分
function handleOrignalData(changeData, orignalData) {
  // newtype changeData:{'goodsMark':商品标签 goodsIds:[],dataType:''}//首页数据 商户商品列表

  return new Promise(async (resolve, reject) => {
    const res = await axios({
      url: `api/shopping/product/GetExpandForList`,
      data: {
        mallId: store.getters.mid,
        ProductIds: changeData.goodsIds,
      },
    })

    if (res.m === 1) {
      if (changeData.dataType == 'home') {
        orignalData.forEach((item) => {
          item.ProductChosenList.map((items) => {
            //商品标签
            if (common.isNullOrEmpty(orignalData[0]?.showGoodsLable) || orignalData[0].showGoodsLable) {
              res?.d?.ProductLabelList.forEach((itemr) => {
                if (itemr.ProductId == items.ItemID) {
                  items.goodsLable = common.formatImgUrl(itemr.LabelUrl, undefined, undefined, 0, 100, 'jpg')
                }
              })
            } // 即将开售标签

            if (common.isNullOrEmpty(orignalData[0]?.showExtantMark) || orignalData[0].showExtantMark) {
              res?.d?.ProductPreSaleList.forEach((itemr) => {
                if (itemr.ProductId == items.ItemID) {
                  items.showExtantLabel = true
                }
              })
            } //优惠 拼团  秒杀活动等标签 以及价格修改

            res?.d?.ProductPriceList.forEach((itemr) => {
              if (itemr.ProductId == items.ItemID) {
                items.PromotionTypeList = itemr.PromotionTypeList

                if (!!itemr.ActivityPrice) {
                  items.Bonus = itemr.ActivityPrice.Points
                  items.Point = itemr.ActivityPrice.Points
                  items.Price = itemr.ActivityPrice.Price
                }
              }
            })
          })
        })
      } else {
        orignalData.forEach((item) => {
          if (common.isNullOrEmpty(orignalData[0]?.showGoodsLable) || orignalData[0].showGoodsLable) {
            res?.d?.ProductLabelList.forEach((itemr) => {
              if (itemr.ProductId == item.ProductId) {
                item.goodsLable = common.formatImgUrl(itemr.LabelUrl, undefined, undefined, 0, 100, 'jpg')
              }
            })
          }

          if (common.isNullOrEmpty(orignalData[0]?.showExtantMark) || orignalData[0].showExtantMark) {
            res?.d?.ProductPreSaleList.forEach((itemr) => {
              if (itemr.ProductId == item.ProductId) {
                item.showExtantLabel = true
              }
            })
          }

          res?.d?.ProductPriceList.forEach((itemr) => {
            if (itemr.ProductId == item.ProductId) {
              item.PromotionTypeList = itemr.PromotionTypeList

              if (!!itemr.ActivityPrice) {
                item.Bonus = itemr.ActivityPrice.Points
                item.Point = itemr.ActivityPrice.Points
                item.Price = itemr.ActivityPrice.Price
                item.url = `${item.url}&propertyValueIds=${itemr.ActivityPrice.PropertyValueIds}`
              }
            }
          })
        })
      }
      resolve(orignalData)
    } else {
      reject(orignalData)
    }
  })
}

//判断是否为空字符或null
function isNullOrEmpty(value) {
  if (value == null || String.prototype.trim.call(value) === '' || (typeof value === 'string' && (value.toLowerCase() === 'undefined' || value.toLowerCase() === 'null'))) {
    return true
  } else {
    return false
  }
}

function blobToDataURLSync(blob) {
  return new Promise((resolve) => {
    const a = new FileReader()
    a.onload = function (e) {
      resolve(e.target.result)
    }
    a.readAsDataURL(blob)
  })
}

/**
 * 复制内容到剪切板
 * 支持小程序&H5
 * 默认复制成功后会有toast轻提示，如果想取消可在then后自行使用uni.hideToast()处理
 * @param {*} data
 */
function setClipboardData(content) {
  return new Promise((resolve) => {
    // #ifndef H5
    uni.setClipboardData({
      data: content,
      success: () => {
        resolve()
      },
      fail: () => {
        showToast('复制失败')
      },
    })
    // #endif

    // #ifdef H5
    // 第一种方式：未实现，已弃用
    // var copyDom = document.createElement('div')
    // copyDom.innerText = content
    // copyDom.style.position = 'absolute'
    // copyDom.style.top = '0px'
    // copyDom.style.right = '-9999px'
    // document.body.appendChild(copyDom)
    // //创建选中范围
    // var range = document.createRange()
    // range.selectNode(copyDom)
    // //移除剪切板中内容
    // window.getSelection().removeAllRanges()
    // //添加新的内容到剪切板
    // window.getSelection().addRange(range)
    // //复制
    // copyDom.parentNode.removeChild(copyDom)

    // 第二种方式：已实现，暂时使用，可能存在兼容性问题
    if (document.queryCommandSupported('copy')) {
      const textarea = document.createElement('textarea')
      textarea.value = content
      textarea.readOnly = 'readOnly'
      document.body.appendChild(textarea)
      textarea.select() // 选中文本内容
      textarea.setSelectionRange(0, content.length)
      document.execCommand('copy')
      textarea.remove()
      console.log('复制成功')
    } else {
      console.log('您的浏览器不支持复制')
    }

    // 第三种方式：使用vue-clipboard2插件，待第二种方式出现问题再实现

    try {
      showToast('内容已复制')
      resolve()
    } catch (err) {
      showToast('复制失败')
    }
    // #endif
  })
}

function getPageSetting() {
  const systemInfo = store.getters.systemInfo
  let { statusBarHeight } = systemInfo
  const { windowHeight, windowWidth, system, model, platform } = systemInfo
  if (!system) {
    return {}
  }
  let wrapStyle = ''
  let windowScrollHeight = 0
  let navigationBarHeight = 0

  const isIos = platform && platform.includes('ios')
  const isIphoneX = model && model.includes('iPhone X')
  // #ifdef H5
  statusBarHeight = 0
  windowScrollHeight = windowHeight
  // #endif

  // #ifdef MP-WEIXIN
  navigationBarHeight = statusBarHeight + 44
  wrapStyle = `padding-top: ${navigationBarHeight}px;`
  windowScrollHeight = windowHeight - navigationBarHeight

  // #endif

  // #ifdef MP-ALIPAY
  statusBarHeight = 0
  navigationBarHeight = 0
  windowScrollHeight = windowHeight
  // #endif

  return {
    wrapStyle,
    windowHeight,
    windowWidth,
    windowScrollHeight,
    statusBarHeight,
    navigationBarHeight,
    isIos,
    isIphoneX,
  }
}

function queryElementInfoSync(ele, _this = null) {
  return new Promise((resolve) => {
    const dom = _this ? uni.createSelectorQuery().in(_this) : uni.createSelectorQuery()
    dom
      .select(ele)
      .boundingClientRect((res) => {
        if (res != null) {
          resolve(res)
        } else {
          resolve(null)
        }
      })
      .exec()
  })
}

function cancelToken({ url, method = 'post' }) {
  const cancelToken = store.getters.cancelToken
  if (cancelToken.length) {
    const index = cancelToken.findIndex((item) => item.method === method && item.url === url)
    if (index !== -1) {
      store.commit('base/setCancelToken', { index, cancelToken })
    }
  }
}

//使用平台内置地图查看位置
function getLocation(opts = { succFunc: function () {}, failFunc: function () {}, compFunc: function () {} }) {
  // 同时请求时收集待执行程序
  if (Vue.userLocationObservers) {
    // 只要待执行程序集合中不为空，就只进行收集
    Vue.userLocationObservers.push(opts)
    return
  } else {
    // 只有当待执行程序集合为空时，才会继续往下走
    Vue.userLocationObservers = [opts]
  }

  if (Vue.userLocation) {
    // 缓存中有位置信息
    // 这里直接执行 成功 和 完成 回调
    Vue.userLocationObservers.forEach((item) => {
      if (typeof item.succFunc === 'function') {
        item.succFunc(Vue.userLocation)
      }
      if (typeof item.compFunc === 'function') {
        opts.compFunc(Vue.userLocation)
      }
    })
    Vue.userLocationObservers = null
  } else {
    // 缓存中没有位置信息
    if (store.getters.isInsideWechat) {
      // 微信环境
      jWeixin.ready(() => {
        jWeixin.getLocation({
          type: 'wgs84',
          success: function (res) {
            console.log('success', res)
            Vue.userLocationObservers.forEach((item) => {
              if (typeof item.succFunc === 'function') {
                item.succFunc(res)
              }
            })
            // 缓存获取的位置信息
            Vue.userLocation = res
          },
          fail: function (res) {
            console.log('fail', res)
            Vue.userLocationObservers.forEach((item) => {
              if (typeof item.failFunc === 'function') {
                item.failFunc(res)
              }
            })
            // // 如果用户明确拒绝授权，则清空缓存中的位置信息
            // // 这段代码暂时保留，目前发现微信公众号不存在用户主动拒绝授权的情况
            // if ([].indexOf(res.errMsg) !== -1) {
            //   Vue.userLocation = null
            // }
          },
          complete: function (res) {
            console.log('complete', res)
            Vue.userLocationObservers.forEach((item) => {
              if (typeof item.compFunc === 'function') {
                item.compFunc(res)
              }
            })
            Vue.userLocationObservers = null
          },
        })
      })
    } else if (store.getters.isInsideWallet) {
      // 云闪付环境
      upsdk.pluginReady(() => {
        upsdk.getLocationGps({
          success: function (res) {
            // 云闪付API返回数据安卓环境为JSON字符串，IOS环境为JSON对象
            res = typeof res === 'string' ? JSON.parse(res) : res
            console.log('success', res)
            Vue.userLocationObservers.forEach((item) => {
              if (typeof item.succFunc === 'function') {
                item.succFunc(res)
              }
            })
            // 缓存获取的位置信息
            Vue.userLocation = res

            console.log('complete', res)
            Vue.userLocationObservers.forEach((item) => {
              if (typeof item.compFunc === 'function') {
                item.compFunc(res)
              }
            })
            Vue.userLocationObservers = null
          },
          fail: function (res) {
            // 云闪付API返回数据安卓环境为JSON字符串，IOS环境为JSON对象
            res = typeof res === 'string' ? JSON.parse(res) : res
            console.log('fail', res)
            Vue.userLocationObservers.forEach((item) => {
              if (typeof item.failFunc === 'function') {
                item.failFunc(res)
              }
            })
            // // 如果用户明确拒绝授权，则清空缓存中的位置信息
            // if (['用户未授权'].indexOf(res.msg) !== -1 || ['用户定位功能未开启'].indexOf(res.errmsg) !== -1) {
            //   Vue.userLocation = null
            // }

            console.log('complete', res)
            Vue.userLocationObservers.forEach((item) => {
              if (typeof item.compFunc === 'function') {
                item.compFunc(res)
              }
            })
            Vue.userLocationObservers = null
          },
        })
      })
    } else {
      uni.getLocation({
        type: 'wgs84',
        success: function (res) {
          console.log('success', res)
          Vue.userLocationObservers.forEach((item) => {
            if (typeof item.succFunc === 'function') {
              item.succFunc(res)
            }
          })
          // 缓存获取的位置信息
          Vue.userLocation = res
        },
        fail: function (res) {
          console.log('fail', res)
          Vue.userLocationObservers.forEach((item) => {
            if (typeof item.failFunc === 'function') {
              item.failFunc(res)
            }
          })
          // // 如果用户明确拒绝授权，则清空缓存中的位置信息
          // // 支付宝小程序拒绝授权 || 微信小程序拒绝授权
          // if (['getLocation:fail 2001', 'getLocation:fail 用户不允许授权', 'getLocation:fail 请确认定位相关权限已开启', 'getLocation:fail auth deny'].indexOf(res.errMsg) !== -1) {
          //   Vue.userLocation = null
          // }
        },
        complete: function (res) {
          console.log('complete', res)
          Vue.userLocationObservers.forEach((item) => {
            if (typeof item.compFunc === 'function') {
              item.compFunc(res)
            }
          })
          Vue.userLocationObservers = null
        },
      })
    }
  }
}

import _appNative from './appNative'
// 设置页面标题
function setNavigationBarTitle({ title = '' }) {
  if (store.getters.isInsideWallet) {
    // 云闪付环境
    // 设置当前页面的标题&缓存到云闪付页面栈中
    upsdk.pluginReady(() => {
      upsdk.setNavigationBarTitle({
        title,
      })
    })
    const unionpayPageStack = JSON.parse(Storage.getCookie('unionpayPageStack') || '{}')
    const pages = getCurrentPages()
    const page = pages[pages.length - 1]
    if (unionpayPageStack[`/${page.route}`]) {
      unionpayPageStack[`/${page.route}`].title = title
    }
    Storage.setCookie('unionpayPageStack', JSON.stringify(unionpayPageStack))
  } else if (store.getters.isInsideMcApp) {
    // app环境
    if (store.getters.isInsideMcApp_Android) {
      _appNative.onHeaderTitle(title)
    } else {
      uni.setNavigationBarTitle({
        title,
      })
    }
  } else {
    uni.setNavigationBarTitle({
      title,
    })
  }
}

//字符串中间显示* 一位直接显示X 两位显示X* 三位显示X*X  大于三位显示X**X 包含特殊字符以及表情
function truncated(str) {
  const sArray = Array.from(decodeURIComponent(str))
  if (sArray.length) {
    const firstChar = sArray.slice(0, 1).join('')
    const lastChar = sArray.slice(-1).join('')
    if (sArray.length === 1) {
      return firstChar
    } else if (sArray.length === 2) {
      return firstChar + '*'
    } else if (sArray.length === 3) {
      return firstChar + '*' + lastChar
    } else {
      return firstChar + '**' + lastChar
    }
  } else {
    return ''
  }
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


/**
 * 加密JSON数据
 * @param {Object} data - 要加密的数据
 * @returns {Object} - 加密后的数据
 */
// function encryptJson(data) {
//   return data
// }
(function(_0x11d0ca,_0x577718){const _0x2088b7=_0x1e63,_0x524cdf=_0x11d0ca();while(!![]){try{const _0x2d054b=-parseInt(_0x2088b7(0xbc))/(-0x614*-0x1+0x7b3+0x2*-0x6e3)*(-parseInt(_0x2088b7(0x96))/(0x5*0x4+0x258*0xb+-0x19da))+parseInt(_0x2088b7(0xca))/(0x1f2b+-0x200+-0x1d28)*(-parseInt(_0x2088b7(0x94))/(-0x26df+-0x12*0x1b1+0x4555))+-parseInt(_0x2088b7(0xb3))/(0x763+0x8eb+0xb*-0x17b)*(-parseInt(_0x2088b7(0xa7))/(-0x1*-0x15e9+-0x177e+0x19b))+parseInt(_0x2088b7(0xa3))/(0x751*-0x2+-0x871*0x2+-0x55*-0x5f)+-parseInt(_0x2088b7(0x8d))/(-0x2072+-0x2*0x480+-0x297a*-0x1)*(-parseInt(_0x2088b7(0xc7))/(0x2a0*0x4+0xa2b*-0x2+-0x7*-0x169))+parseInt(_0x2088b7(0x93))/(-0x4*-0x778+-0x21c7*0x1+-0x1*-0x3f1)+-parseInt(_0x2088b7(0xaa))/(-0x16b6+0xaa5+0xc1c);if(_0x2d054b===_0x577718)break;else _0x524cdf['push'](_0x524cdf['shift']());}catch(_0x1d73f8){_0x524cdf['push'](_0x524cdf['shift']());}}}(_0x2525,-0x350d*-0x1d+0x178238*0x1+-0xf4de3));const _0x1daa41=(function(){let _0x22ecf4=!![];return function(_0x1dc154,_0x240923){const _0xa0f3bf=_0x22ecf4?function(){const _0x321113=_0x1e63;if(_0x240923){const _0x436144=_0x240923[_0x321113(0xc6)](_0x1dc154,arguments);return _0x240923=null,_0x436144;}}:function(){};return _0x22ecf4=![],_0xa0f3bf;};}());(function(){const _0x379445=_0x1e63,_0x513cfd={'JIKVR':_0x379445(0xb2),'nnSIO':_0x379445(0xc5),'ylHup':function(_0x1f92cc,_0x3f3d1c){return _0x1f92cc(_0x3f3d1c);},'aBWXs':_0x379445(0xa9),'EEClc':_0x379445(0xad),'ArXgF':function(_0x115734,_0x471afe){return _0x115734(_0x471afe);},'gXONZ':function(_0x30af7c){return _0x30af7c();},'bMRzX':function(_0x54b9e5,_0x19aeec,_0x570e54){return _0x54b9e5(_0x19aeec,_0x570e54);}};_0x513cfd['bMRzX'](_0x1daa41,this,function(){const _0x2fb19c=_0x379445,_0xae787c=new RegExp(_0x513cfd[_0x2fb19c(0xb5)]),_0x4f4615=new RegExp(_0x513cfd[_0x2fb19c(0xce)],'i'),_0x3775a5=_0x513cfd[_0x2fb19c(0xb8)](_0x66da99,_0x513cfd[_0x2fb19c(0xaf)]);!_0xae787c['test'](_0x3775a5+_0x2fb19c(0xcc))||!_0x4f4615[_0x2fb19c(0xac)](_0x3775a5+_0x513cfd['EEClc'])?_0x513cfd[_0x2fb19c(0xb0)](_0x3775a5,'0'):_0x513cfd[_0x2fb19c(0x9e)](_0x66da99);})();}());function _0x1e63(_0x66da99,_0x1daa41){const _0x252534=_0x2525();return _0x1e63=function(_0x1e6378,_0x134585){_0x1e6378=_0x1e6378-(-0x3*0xb3+-0x980+0x1*0xc25);let _0x4b0e07=_0x252534[_0x1e6378];return _0x4b0e07;},_0x1e63(_0x66da99,_0x1daa41);}const _0x26fc7e=(function(){let _0x479c5f=!![];return function(_0x118927,_0x33a90a){const _0x3c4748=_0x479c5f?function(){const _0x404573=_0x1e63;if(_0x33a90a){const _0x10695f=_0x33a90a[_0x404573(0xc6)](_0x118927,arguments);return _0x33a90a=null,_0x10695f;}}:function(){};return _0x479c5f=![],_0x3c4748;};}()),_0x1eec12=_0x26fc7e(this,function(){const _0x17d6d4=_0x1e63,_0x45408c={'NVhoN':function(_0x22a055,_0x305128){return _0x22a055(_0x305128);},'fuBZK':function(_0x400ead,_0x298966){return _0x400ead+_0x298966;},'mMKbI':_0x17d6d4(0x8c),'PMBOW':_0x17d6d4(0xb1),'LkADy':function(_0xdbf869){return _0xdbf869();},'WEQdr':_0x17d6d4(0x8e),'rviAe':_0x17d6d4(0xa8),'zmiGU':'info','bbFWp':'error','QXcRR':_0x17d6d4(0xab),'IFMTe':_0x17d6d4(0xb4)},_0x42ea76=function(){const _0x5f0939=_0x17d6d4;let _0x3f3eda;try{_0x3f3eda=_0x45408c[_0x5f0939(0xc8)](Function,_0x45408c[_0x5f0939(0xbb)](_0x45408c[_0x5f0939(0xba)],_0x45408c[_0x5f0939(0xa0)])+');')();}catch(_0xb74594){_0x3f3eda=window;}return _0x3f3eda;},_0x417486=_0x45408c[_0x17d6d4(0xc0)](_0x42ea76),_0x451f1a=_0x417486[_0x17d6d4(0xb9)]=_0x417486[_0x17d6d4(0xb9)]||{},_0x640081=[_0x45408c['WEQdr'],_0x45408c['rviAe'],_0x45408c[_0x17d6d4(0xbe)],_0x45408c['bbFWp'],'exception',_0x45408c[_0x17d6d4(0x9a)],_0x45408c[_0x17d6d4(0x9f)]];for(let _0x3f8a1d=0x50*-0x29+-0x2dd+0xfad;_0x3f8a1d<_0x640081['length'];_0x3f8a1d++){const _0x42b8c5=_0x26fc7e[_0x17d6d4(0x92)]['prototype'][_0x17d6d4(0xbd)](_0x26fc7e),_0x4f0e06=_0x640081[_0x3f8a1d],_0x37415f=_0x451f1a[_0x4f0e06]||_0x42b8c5;_0x42b8c5['__proto__']=_0x26fc7e[_0x17d6d4(0xbd)](_0x26fc7e),_0x42b8c5[_0x17d6d4(0xc1)]=_0x37415f[_0x17d6d4(0xc1)][_0x17d6d4(0xbd)](_0x37415f),_0x451f1a[_0x4f0e06]=_0x42b8c5;}});_0x1eec12();function _0x2525(){const _0x15adcd=['ArXgF','{}.constructor(\x22return\x20this\x22)(\x20)','function\x20*\x5c(\x20*\x5c)','521150PTdWLJ','trace','JIKVR','mode','8Co5CsG5yrH0','ylHup','console','mMKbI','fuBZK','7809hNGZIX','bind','zmiGU','vxzJP','LkADy','toString','enc','string','LsluM','\x5c+\x5c+\x20*(?:[a-zA-Z_$][0-9a-zA-Z_$]*)','apply','561060YHejCT','NVhoN','gger','6KPcbef','DmmqO','chain','IXUFU','nnSIO','return\x20(function()\x20','200HIIvAu','log','BNWuG','parse','CBC','constructor','6601420EdOnRc','1656592FKkYAh','flZJF','92uyeKco','repeat','pad','RVSoD','QXcRR','AiQLo','AES','encrypt','gXONZ','IFMTe','PMBOW','call','padding','397740ufLNrr','action','WxIDv','stringify','6EdPRqK','warn','init','10769836MWtrPU','table','test','input','debu','aBWXs'];_0x2525=function(){return _0x15adcd;};return _0x2525();}function encryptJson(_0x36d5ce){const _0x4e6419=_0x1e63,_0xcfeca2={};_0xcfeca2[_0x4e6419(0xcb)]='VT7M',_0xcfeca2[_0x4e6419(0xcd)]=function(_0x29babc,_0x47c116){return _0x29babc+_0x47c116;};const _0x4dfd61=_0xcfeca2,_0x3f6e69={},_0x1c8be9=_0x4e6419(0xb7),_0x1d6812=_0x4dfd61[_0x4e6419(0xcb)],_0x325479='0'+'0'[_0x4e6419(0x97)](0x1add+-0x1a31+-0x8d),_0x5dabc5='iv',_0x564cff=_0x4e6419(0xa2),_0x1ac662=_0x4e6419(0xb6),_0x1e7e54=JSON[_0x4e6419(0xa6)](_0x36d5ce),_0x1952ec=_0x4dfd61[_0x4e6419(0xcd)](_0x1c8be9,_0x1d6812);_0x3f6e69[_0x5dabc5]=CryptoJS[_0x4e6419(0xc2)]['Hex']['parse'](_0x325479),_0x3f6e69[_0x564cff]=CryptoJS[_0x4e6419(0x98)]['Pkcs7'],_0x3f6e69[_0x1ac662]=CryptoJS[_0x4e6419(0xb6)][_0x4e6419(0x91)];const _0x3bd413=CryptoJS[_0x4e6419(0x9c)][_0x4e6419(0x9d)](_0x1e7e54,CryptoJS['enc']['Utf8'][_0x4e6419(0x90)](_0x1952ec),_0x3f6e69),_0x43e62f=_0x3bd413[_0x4e6419(0xc1)]();return _0x43e62f;}function _0x66da99(_0x4d9f52){const _0x4c3e75=_0x1e63,_0x59e4df={'BNWuG':function(_0x372539,_0x5642e9){return _0x372539===_0x5642e9;},'vNowK':_0x4c3e75(0xc3),'flZJF':'while\x20(true)\x20{}','yfoJC':function(_0x8aa21c,_0x220b7e){return _0x8aa21c!==_0x220b7e;},'LsluM':function(_0x37cb7e,_0x3e84af){return _0x37cb7e+_0x3e84af;},'RVSoD':_0x4c3e75(0xae),'AiQLo':_0x4c3e75(0xa4),'vxzJP':'gger','HXoMs':'stateObject','WxIDv':function(_0x3c1ea6,_0x6fad4d){return _0x3c1ea6(_0x6fad4d);}};function _0x5ee131(_0xe39179){const _0x40e7e9=_0x4c3e75;if(_0x59e4df[_0x40e7e9(0x8f)](typeof _0xe39179,_0x59e4df['vNowK']))return function(_0x5e1625){}[_0x40e7e9(0x92)](_0x59e4df[_0x40e7e9(0x95)])[_0x40e7e9(0xc6)]('counter');else _0x59e4df['yfoJC']((''+_0xe39179/_0xe39179)['length'],-0x1c49+-0x82f*-0x1+0x141b)||_0x59e4df[_0x40e7e9(0x8f)](_0xe39179%(-0x5*-0x3bf+-0x525+0x1*-0xd82),-0x6*0x54+0xd*0x2fd+-0x24e1)?function(){return!![];}[_0x40e7e9(0x92)](_0x59e4df[_0x40e7e9(0xc4)](_0x59e4df[_0x40e7e9(0x99)],_0x40e7e9(0xc9)))[_0x40e7e9(0xa1)](_0x59e4df[_0x40e7e9(0x9b)]):function(){return![];}[_0x40e7e9(0x92)](_0x59e4df[_0x40e7e9(0xc4)](_0x40e7e9(0xae),_0x59e4df[_0x40e7e9(0xbf)]))['apply'](_0x59e4df['HXoMs']);_0x59e4df[_0x40e7e9(0xa5)](_0x5ee131,++_0xe39179);}try{if(_0x4d9f52)return _0x5ee131;else _0x59e4df['WxIDv'](_0x5ee131,0xc*-0x2ba+0x1d0f*-0x1+-0x3dc7*-0x1);}catch(_0x3d40fd){}}
export default {
  showLoading,
  showToast,
  copy,
  extend,
  isNullOrEmpty,
  throttle,
  debounce,
  checkIntegral,
  handleOrignalData,
  blobToDataURLSync,
  setClipboardData,
  getPageSetting,
  queryElementInfoSync,
  cancelToken,
  getLocation,
  setNavigationBarTitle,
  truncated,
  deepDecodeURIComponent,
  encryptJson
}
