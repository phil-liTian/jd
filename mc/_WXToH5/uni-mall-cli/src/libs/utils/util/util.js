import Vue from 'vue'
import axios from './request'
import store from '@/store/index'
import Storage from './storage'
import common from '../common'
import { encryptJson } from './secure'

function showLoading(msg) {
  uni.showToast({
    title: msg,
    image: 'https://i1.mallcoo.cn/sp_mall/67g8y2b8-e759-4bb5-a249-c9057c6ca0a5.png', //TODO loading的icon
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
  if (url.indexOf('http://p') !== -1 && url.indexOf('mallcoo.cn') !== -1) {
    const s = url.split('?')
    url = `${store.getters.domain}a/p?${s[1]}`
    getappid(url, common)
    return
  }

  if (url.indexOf('https:') !== -1 && url.indexOf('mallcoo.cn/a/p') !== -1) {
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
    url: `${process.env.VUE_APP_API_P}/Config/GetAppConfig`,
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
function deepDecodeURIComponent(targetURL, maxIterations = 100) {
  let iterations = 0

  while (
    targetURL &&
    !targetURL.startsWith('//') &&
    !targetURL.startsWith('/') &&
    !targetURL.startsWith('a/') &&
    !targetURL.startsWith('v/') &&
    !targetURL.startsWith('https://') &&
    !targetURL.startsWith('http://') &&
    !targetURL.startsWith('plugin-private://') &&
    iterations < maxIterations
  ) {
    try {
      targetURL = decodeURIComponent(targetURL)
      iterations++
    } catch (e) {
      // 如果 decodeURIComponent 抛出错误（如非法字符），则停止循环
      break
    }
  }

  // 如果达到最大迭代次数，记录或抛出警告
  if (iterations >= maxIterations) {
    console.warn('deepDecodeURIComponent reached maximum iterations, might be an infinite loop risk.')
  }

  return targetURL
}

// 解码字符
function deepDecodeURIComponent2(encodedStr) {
  let decodedStr = encodedStr
  let previousStr
  do {
    previousStr = decodedStr
    try {
      decodedStr = decodeURIComponent(decodedStr)
    } catch (e) {
      // 如果解码失败（例如字符串已经是完全解码的），则停止解码
      break
    }
  } while (decodedStr !== previousStr)
  return decodedStr
}

/**
 * 检查并更新 mid
 * @param {string} mid - 传入的 mid
 */
async function checkMid(mid) {
  //如果是h5环境直接return
  // #ifdef H5
  store.commit('base/updateMid', mid)
  // #endif

  // #ifndef H5

  const ext = store.getters.ext
  const isGroup = ext.isGroup
  const extMid = ext.mallId

  if (!isGroup) {
    // 如果不是集团，则判断传入的 mid 与 ext 中的是否相等
    if (String(mid) !== String(extMid)) {
      store.commit('base/setMid', String(extMid))
    }
  } else {
    // 如果是集团
    const mallList = store.getters.mallIdList
    if (mallList && mallList.length > 0) {
      // 如果 mallList 不为空，判断是否包含传入的 mid
      if (mallList.includes(parseInt(mid, 10))) {
        store.commit('base/updateMid', mid)
      } else {
        store.commit('base/updateMid', extMid)
      }
    } else {
      // 如果 mallList 为空，则调用接口获取
      const res = await axios({
        url: 'api/home/Mall/GetListByMallID',
        data: {
          MallID: extMid,
          ProjectAPPID: 0,
          IsSameAPPID: 0,
        },
      })
      if (res.m === 1 && res.d && res.d.MallList) {
        const mallList = res.d.MallList
        const idList = mallList.map((item) => item.ID)
        // 缓存商场列表ID
        store.commit('base/setMallIdList', idList)
        // 判断返回结果中的 ID 是否包含 mid
        if (idList.includes(parseInt(mid, 10))) {
          store.commit('base/updateMid', mid)
        } else {
          // 如果不存在则保存 ext 中的 mallId
          store.commit('base/updateMid', extMid)
        }
      }
    }
  }
  // #endif
}

/**
 * 获取本地局域网 IP（非公网 IP）
 */
function getIP() {
  return new Promise((resolve) => {
    // #ifdef MP-WEIXIN
    if (wx.canIUse('getLocalIPAddress')) {
      try {
        wx.getLocalIPAddress({
          success: (res) => {
            const ip = res.localip
            if (!ip || ip === '0.0.0.0') {
              resolve('unknown')
            } else {
              resolve(ip)
            }
          },
          fail: () => resolve('unknown'),
        })
      } catch (e) {
        resolve('unknown')
      }
    } else {
      resolve('unknown')
    }
    // #endif

    // #ifndef MP-WEIXIN
    resolve('unknown')
    // #endif
  })
}

/**
 * H5环境下载文件（Blob方式，兼容微信和非微信浏览器）
 * 微信内置浏览器不支持 a[download]，按文件类型分别降级处理
 * @param {Blob|String} data - Blob对象或Base64字符串
 * @param {Object} options - 下载配置
 * @param {String} options.fileName - 下载文件名（需含扩展名，如 'file.png'）
 * @param {String} [options.mimeType] - MIME类型，如 'image/png'、'application/pdf'
 * @returns {Promise<void>}
 */
function downloadBlobFile(data, options = {}) {
  return new Promise((resolve, reject) => {
    try {
      const { fileName, mimeType } = options
      let blob = null

      // 1. 统一转换为 Blob 对象
      if (data instanceof Blob) {
        blob = data
      } else if (typeof data === 'string') {
        // Base64 转 Blob
        const base64Data = data.includes(',') ? data.split(',')[1] : data
        const type = mimeType || (data.includes(',') ? data.match(/data:([^;]+)/)?.[1] : 'application/octet-stream')
        const bytes = atob(base64Data)
        const arr = new Uint8Array(bytes.length)
        for (let i = 0; i < bytes.length; i++) {
          arr[i] = bytes.charCodeAt(i)
        }
        blob = new Blob([arr], { type: type || 'application/octet-stream' })
      } else {
        reject(new Error('不支持的data类型，请传入Blob对象或Base64字符串'))
        return
      }

      // 2. 检测环境（复用项目已有的微信环境判断）
      const isWeixin = store.getters.isInsideWechat

      // 3. 创建 Blob URL
      const blobUrl = window.URL.createObjectURL(blob)

      if (isWeixin) {
        // 微信内置浏览器不支持 a[download]
        if (mimeType && mimeType.startsWith('image/')) {
          // 图片：直接展示，用户长按保存
          const img = document.createElement('img')
          img.src = blobUrl
          img.style.cssText = 'position:fixed;top:50%;left:50%;transform:translate(-50%,-50%);max-width:90vw;max-height:90vh;z-index:999999'
          img.alt = '长按图片保存'
          document.body.appendChild(img)
          setTimeout(() => {
            document.body.removeChild(img)
            window.URL.revokeObjectURL(blobUrl)
          }, 5000)
        } else {
          uni.showModal({
            title: '提示',
            content: '微信内不支持直接下载此类型文件。请复制链接到手机浏览器中打开下载。',
            confirmText: '复制链接',
            cancelText: '知道了',
            success: (res) => {
              if (res.confirm) {
                // 复制当前页面链接，用户去浏览器粘贴
                setClipboardData(blobUrl)
              }
            },
          })
        }
        resolve()
      } else {
        // 非微信浏览器：标准 a[download] 方式
        const link = document.createElement('a')
        link.href = blobUrl
        link.download = fileName || `download_${Date.now()}`
        link.style.display = 'none'
        document.body.appendChild(link)
        link.click()
        document.body.removeChild(link)
        // 延迟释放Blob URL，避免下载中断
        setTimeout(() => {
          window.URL.revokeObjectURL(blobUrl)
        }, 1000)
        resolve()
      }
    } catch (err) {
      reject(err)
    }
  })
}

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
  downloadBlobFile,
  setClipboardData,
  getPageSetting,
  queryElementInfoSync,
  cancelToken,
  getLocation,
  setNavigationBarTitle,
  truncated,
  deepDecodeURIComponent,
  deepDecodeURIComponent2,
  encryptJson,
  checkMid,
  getIP,
}
