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
  const { width, height, type, quality, folder, shape } = imageOptions
  if(!src) {
    return  common.formatImgUrl('')
  }
  src = src.split('|')?.[0] || src
  if(src.indexOf('wxfile:') === 0) {
    return src
  }
  if(src.indexOf('http') === 0) {
    // http:// 强制升级为 https://
    return src.replace(/^http:\/\//, 'https://')
  }
  if(!/\/?sp_/.test(src)) {
    src = `sp_mall/${src}`
  }
  

  return common.formatImgUrl(src, width, height, type, quality, folder, shape)
}

export { withCdnSize } from './cdnImage'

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

/**
 * @describe: 获取第几页的Page对象
 * @user: holmes
 * @date: 2024/4/12
 * @params:
 * @return:
 */
export function getPageObj (n) {
  const pages = getCurrentPages()
  return pages.at(n)
}
/**
 * @describe: 批量获取页面路径
 * @user: holmes
 * @date: 2024/4/12
 * @params:
 * @return:
 */

export const getPageUrl = (paths) => {
  const {domain, mallId} = getApp().globalData
  return paths.reduce((res, item) => {
    res[`${item.name}Url`] = `${domain}a/${item.pre}/${mallId}${item.next ? `/${item.next}` : ''}`
    return res
  }, {})
}

export function goBack (url) {
  if (getCurrentPages().length === 1) {
    common.goRoutePage(url || getApp().globalData.homePageUrl, 'reLaunch')
  } else {
    wx.navigateBack({
      delta: 1,
    })
  }
}