const common = require('../../utils/common.js')
const siteCommon = require('../../utils/config/site.js')
import { getWyParkConfigByMallid, getWyParkConfig } from '../apis/config/index'
import { GroupMalls } from '../apis/shop/index'
import { carOwnerTypesConfig } from './config'

export function changeYzcMall(mid) {
  let url = `${getApp().globalData.domain}a/home/${mid}`
  common.setCookie('selectMallId', mid)
  common.setCookie('c_selectMallId', mid, 1)
  common.removeCookie('cancelSelectMallId')
  getApp().setMallId(mid)
  if (common.isLogin()) {
    common.removeCookie('_token')
    common.removeCookie('_uid')
    wx.navigateTo({
      url: `/pages/identity_c/identity?redirectUrl=${encodeURIComponent(url)}`,
    })
  } else {
    common.goRoutePage(url, 'reLaunch')
  }
}

function setHistoryShop(parkList) {
  const value = wx.getStorageSync('shopsListHistory')
  var shopHistoryList = []
  if (value) {
    shopHistoryList = JSON.parse(value)
  }
  shopHistoryList = shopHistoryList.filter(shop => {
    return parkList.some(ps => {
      return ps.mallid === shop.id
    })
  })
  wx.setStorage({
    key: 'shopsListHistory',
    data: JSON.stringify(shopHistoryList),
  })
}

export async function getMalls() {
  let parkPromise = getWyParkConfig(),
    shopPromise = GroupMalls()
  return new Promise((resolve, reject) => {
    try {
      Promise.all([parkPromise, shopPromise]).then(res => {
        let parkList = res[0],
          pyList = res[1]
        if (!Array.isArray(parkList) || !Array.isArray(pyList)) resolve([])
        pyList = pyList.filter(city => {
          if (Array.isArray(city?.list)) {
            city.list = city.list.filter(shop => {
              if (Array.isArray(shop?.list)) {
                shop.list = shop.list.filter(s => {
                  if (s.MallID === 11371) s.MallID = 12067//建邺吾悦特殊处理
                  return parkList.some(ps => {
                    return ps.mallid === s.MallID
                  })
                })
                return shop.list.length
              }
              return false
            })
            return city.list.length
          }
          return false
        })
        setHistoryShop(parkList)
        resolve(pyList)
      })
    } catch (e) {
      reject(e)
    }
  })
}

export function getArrayItem(arr, contrastKey, contrastValue, returnKey) {
  let rv = ''
  for (let i = 0; i < arr.length; i++) {
    if (arr[i][contrastKey] === contrastValue) {
      rv = arr[i][returnKey] || ''
      break
    }
  }
  return rv
}

function setMonthlyList(res) {
  res.monthlyList = []
  let min = res.maxMonthly && !res.minMonthly ? 1 : res.minMonthly
  if (res.maxMonthly && min) {
    for (let i = min; i <= res.maxMonthly; i++) {
      res.monthlyList.push({
        label: i,
        value: i,
      })
    }
  }
}

export function getParkConfig(refresh = false) {
  return new Promise(async resolve => {
    const parkConfig = getApp().globalData.parkConfig
    if (parkConfig && !refresh) {
      resolve(parkConfig)
    } else {
      const res = await getWyParkConfigByMallid()
      if (Array.isArray(res?.carOwnerTypes)) {
        res.carOwnerTypes = carOwnerTypesConfig.filter(t => {
          return res.carOwnerTypes.includes(t.value)
        })
      } else if (res) {
        res.carOwnerTypes = []
      }
      setMonthlyList(res)
      getApp().globalData.parkConfig = res
      resolve(res)
    }
  })
}
export function getRect(context, selector) {
  return new Promise(resolve => {
    wx.createSelectorQuery()
      .in(context)
      .select(selector)
      .boundingClientRect()
      .exec((rect = []) => resolve(rect[0]))
  })
}
export function debounce(fn, delay) {
  let timer = null
  return function(...args) {
    clearTimeout(timer)
    timer = setTimeout(
      function() {
        fn.call(this, ...args)
      }.bind(this),
      delay,
    )
  }
}

export function throttle(func, delay) {
  let prev = Date.now()
  return function(...args) {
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

export function dealWidthImage(src = '') {
  if (src && src.indexOf('http') < 0) {
    return (
      getApp().globalData.domain_dynamicImagePath +
      src
        .replace(/\//g, '')
        .replace(/sp_mall/g, 'sp_mall/')
        .replace(/mc/g, 'mc/')
    )
  }
  // http:// 强制升级为 https://
  return (src || '').replace(/^http:\/\//, 'https://')
}

/**
 * @description 获取token，跳转h5页面传参使用
 * @returns Promise<userToken>
 */
export function queryCMemberInfo() {
  return new Promise((resolve, reject) => {
    let data = {
      mallID: getApp().globalData.mallId,
      wxOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName), //小程序openid
      wxUnionId: common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName),
      wxServiceId: common.getWxOpenId(),
    }
    common.invokeAPI(getApp().globalData.domain + 'api/custom/XCWY/queryCMemberInfo', data, {
      successCallback: res => {
        if (res && res.d) {
          let resultData = res.d
          resolve(resultData.userToken)
        }
      },
      errorCallback: res => {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
        reject(res)
      },
    })
  })
}

export function getTomorrow() {
  const day = new Date()
  day.setTime(day.getTime() + 24 * 60 * 60 * 1000)
  return day.getFullYear() + '/' + (day.getMonth() + 1) + '/' + day.getDate()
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
    noWan = '0' + noWan
  }
  return overWan ? getWan(overWan) + '万' + getWan(noWan) : getWan(num)
}
