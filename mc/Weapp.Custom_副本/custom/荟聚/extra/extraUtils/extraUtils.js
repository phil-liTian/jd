import common from '../../utils/common'
import './polyfill'
export function getRect (context, selector) {
  return new Promise(resolve => {
    wx.createSelectorQuery()
      .in(context)
      .select(selector)
      .boundingClientRect()
      .exec((rect = []) => resolve(rect[0]))
  })
}
export function debounce (fn, delay) {
  let timer = null
  return function (...args) {
    clearTimeout(timer)
    timer = setTimeout(
      function () {
        fn.call(this, ...args)
      }.bind(this),
      delay
    )
  }
}

export function throttle (func, delay) {
  let prev = Date.now()
  return function (...args) {
    let now = Date.now()
    if (now - prev >= delay) {
      func.call(this, ...args)
      prev = Date.now()
    }
  }
}
/**
 * @describe: 处理图片
 * @user: holmes
 * @date: 2021/11/8
 * @params: [src]image src
 * @return: 图片src
 */
export function dealWidthImage (src = '', imageOptions = {}) {
  src = src.split('|')?.[0] || src
  const { width, height, type, quality = 100, folder = '_raw', shape } = imageOptions
  return common.formatImgUrl(src, width, height, type, quality, folder, shape)
}

// export function dealWidthImage(src = '') {
//   if (src && src.indexOf('http') < 0) {
//     return (
//       getApp().globalData.domain_dynamicImagePath +
//       src
//         .replace(/\//g, '')
//         .replace(/sp_mall/g, 'sp_mall/')
//         .replace(/mc/g, 'mc/')
//     )
//   }
//   return src
// }

export function getTomorrow () {
  const day = new Date()
  day.setTime(day.getTime() + 24 * 60 * 60 * 1000)
  return `${day.getFullYear()}/${day.getMonth() + 1}/${day.getDate()}`
}

/**
 * @describe: 数字转中文
 * @user: holmes
 * @date: 2021/11/25
 * @params: num => 转化的数字
 *          str => 小于0时，前面加的字符 例如：负、地下
 * @return: string 例如：一 二 三 负一 负二  地下一 地下二
 */
export const toChinesNum = (num, str) => {
  if (num < 0) {
    return str + toChinesNum(0 - num)
  }
  let changeNum = ['零', '一', '二', '三', '四', '五', '六', '七', '八', '九']
  let unit = ['', '十', '百', '千', '万']
  num = parseInt(num)
  let getWan = temp => {
    let strArr = temp
      .toString()
      .split('')
      .reverse()
    let newNum = ''
    for (var i = 0; i < strArr.length; i++) {
      newNum =
        (i === 0 && strArr[i] === 0
          ? ''
          : i > 0 && strArr[i] === 0 && strArr[i - 1] === 0
          ? ''
          : changeNum[strArr[i]] + (strArr[i] === 0 ? unit[0] : unit[i])) + newNum
    }
    return newNum
  }
  let overWan = Math.floor(num / 10000)
  let noWan = num % 10000
  if (noWan.toString().length < 4) {
    noWan = `0${noWan}`
  }
  return overWan ? `${getWan(overWan)}万${getWan(noWan)}` : getWan(num)
}
export function thousandSeparator (num) {
  return (
    num &&
    (num.toString().indexOf('.') !== -1
      ? num.toString().replace(/(\d)(?=(\d{3})+\.)/g, function ($1, $2) {
          return `${$2},`
        })
      : num.toString().replace(/(\d)(?=(\d{3})+\b)/g, function ($1, $2) {
          return `${$2},`
        }))
  )
}

export function  goBack () {
  if (getCurrentPages().length === 1) {
    // 说明当前是第一页
    common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
  } else {
    wx.navigateBack({
      delta: 1,
    })
  }
}


export const getPageUrl = (paths) => {
  const {domain, mallId} = getApp().globalData
  return paths.reduce((res, item) => {
    res[`${item.name}Url`] = `${domain}a/${item.pre}/${mallId}${item.next ?`/${item.next}`: ''}`
    return res
  }, {})
}


export function getPageObj (n) {
  const pages = getCurrentPages()
  return pages.at(n)
}