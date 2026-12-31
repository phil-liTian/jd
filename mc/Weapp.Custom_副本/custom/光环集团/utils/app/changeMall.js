/**
 * 用户首次进入时候根据定位提示用户切换商场
 * @author zzk
 * @datetime 2021-03-29
 */
var common = require('../common.js')
var { requireScope } = require('./permissionGuard.js')
const { getLocationPoint } = require('../util/locationUtil.js')

/** 解析url中的mallid和参数 */
var analysisUrl = function (url) {
  var mallid = getApp().globalData.mallId
  var collection = []
  var matches = (url || '').match(/(\d{5})/)
  if (matches && matches.length > 0) {
    mallid = matches[0]
  }
  collection.push(mallid)
  return collection
}

var changeMall = {
  params: {
    hasInitExecute: false,
    nearBy: {},
  },
}

/**检查定位授权，未授权执行failCallback，已授权执行callback */
changeMall.checkAuth = function (callback, failCallback) {
  // 使用 permissionGuard.requireScope 统一权限守卫
  // checkOnly: 已授权才执行 callback（含隐私协议预检），未授权/从未询问/隐私协议未通过都执行 failCallback
  requireScope({
    scene: 'location',
    checkOnly: true,
    action: function () {
      callback()
    },
    deny: function () {
      typeof failCallback === 'function' && failCallback()
    },
  })
}

/**授权通过后，根据定位切换商场的主流程 */
changeMall.afterAuth = function (page) {
  const homePageRoute =
    getApp().globalData.homePageRoute || '/views/home/index/index'
  //没配置默认开启允许根据定位切换商场
  if (
    getApp().globalData?.notSwitchMallByLocation ||
    changeMall.params.hasInitExecute
  ) {
    return false
  }
  changeMall.params.hasInitExecute = true
  let nearByData = {}
  var data = {
    MallID: getApp().globalData.mallId,
    Platform: 11,
    AppId: getApp().globalData.appId,
  }
  const api = require('../config/api.js')
  common.invokeAPI(`${api.ApiRootUrl_LiteApp}lapp/gethomepage`, data, {
    successCallback: function (result) {
      //计算位置
      var res = JSON.parse(result.d).ExItemList
      if (
        res[0] &&
        res[0].PageAsse == 5 &&
        (res[0].SideBar == 3 || res[0].SideBar == 4)
      ) {
        //获取场景值
        let sidebardata = []
        if (res[0].SideBar == 3 && res[0].SideBarContent) {
          sidebardata = JSON.parse(res[0].SideBarContent)
        }
        if (res[0].SideBar == 4 && res[0].SideBarStyle4Content) {
          sidebardata = JSON.parse(res[0].SideBarStyle4Content)
        }
        //整理数组
        if (sidebardata.length) {
          let arr = [].concat(
            ...sidebardata.map((item, index) => {
              return item.Mall
            })
          )
          res[0].arr = arr
        }
        if (!res[0].arr || res[0].arr.length < 1) {
          return
        }
        getLocationPoint({
          type: 'gcj02',
          isHighAccuracy: true,
          fail: function (res) {
            common.logError(res.errMsg, 3, page.pageUrl)
          },
          complete: function (loc_res) {
            if (getApp().globalData.notSwitchMallByLocation) return
            const latitude = loc_res.latitude
            const longitude = loc_res.longitude
            if (!latitude) {
              return
            }
            getApp().globalData.location = {
              latitude: latitude,
              longitude: longitude,
            }
            let minDistance = 0
            let nearBy = {}
            let nearByArr = []
            let nearByArrTop3 = []
            let i = 0
            res[0].arr.map((item, index) => {
              if (item.Location) {
                let distance = common.getDistance(
                  latitude,
                  longitude,
                  item.Location.Latitude,
                  item.Location.Longitude
                )
                if (minDistance == 0 || minDistance - distance > 0) {
                  minDistance = distance
                  nearBy = item
                }
                if (item.MallId != getApp().globalData.mallId) {
                  item.distance = Math.round(distance * 1000)
                  nearByArr[i++] = item
                }
              }
            })
            nearByArr.sort((a, b) => a.distance - b.distance)
            nearByArrTop3 = nearByArr.slice(0, 3)

            changeMall.params.nearBy = nearBy
            if (getApp().globalData.mallId != nearBy.MallId) {
              let mallid = common.getCookie('selectMallId')
              if (!common.isNullOrEmpty(mallid)) {
                //不一致且非首次进入
                // 当前页面不为【注册开卡模块页面】才弹出切换商场弹窗
                if (
                  !page.route.includes('user/obc') &&
                  !page.route.includes('user/password') &&
                  !page.route.includes('user/passwordrest')
                ) {
                  page.setData({
                    ['layoutData.changeMallData']: {
                      isShowModal: true,
                      nearby: { minDistance, nearbyLocation: nearBy },
                      nearByArr: nearByArrTop3,
                    },
                  })
                  nearByData = { minDistance, nearbyLocation: nearBy }
                  changeMall.params.nearBy = nearByData
                  changeMall.params.nearByArr = nearByArrTop3
                } else {
                  // 否则的话放开执行程序锁，进入其他页面再重新执行程序
                  changeMall.params.hasInitExecute = false
                }
              } else {
                //不一致且首次进入
                if (nearBy.MallId && common.isNullOrEmpty(mallid)) {
                  // 当前页面为首页时才触发切换商场动作
                  if (homePageRoute.includes(page.route)) {
                    getApp().setMallId(nearBy.MallId)
                    common.setCookie('selectMallId', nearBy.MallId)
                    common.switchMall(() => {
                      common.goHomePage('reLaunch')
                    })
                  }
                }
              }
            }
          },
        })
      }
    },
    errorCallback: '',
    retryCount: 2,
  })
  page.acceptLocationCallBack = function () {
    let mid = nearByData.nearbyLocation?.MallId
    if (!mid) return
    getApp().setMallId(mid)
    common.setCookie('selectMallId', mid)
    common.goHomePage('reLaunch')
  }
}

/**第一次进入小程序的时候，进行的一些处理 */
changeMall.execute = function (page) {
  const gd = getApp().globalData
  // 非集团版不启动
  if (!gd.isGroup) {
    return false
  }
  // 扫码/外链带 noChooseMall=1 及 mallId 时，视为已选择商场
  const launchOptions = wx.getLaunchOptionsSync()
  const { noChooseMall, q, mallId, url } = launchOptions.query
  const decodeQ = decodeURIComponent(q || url) || ''
  const matchMallId = analysisUrl(decodeQ)
  if (
    (noChooseMall === '1' || decodeQ.includes('noChooseMall=1')) &&
    (mallId || matchMallId[0])
  ) {
    common.setCookie('selectMallId', mallId || matchMallId[0])
  }
  if (
    getApp().globalData?.notSwitchMallByLocation ||
    changeMall.params.hasInitExecute
  ) {
    return false
  }
  // 未选择过商场：已授权定位走就近自动切换，未授权定位跳选择商场页
  if (common.isNullOrEmpty(common.getCookie('selectMallId'))) {
    const { mallId: mid, domain } = getApp().globalData
    changeMall.checkAuth(
      function () {
        changeMall.afterAuth(page)
      },
      function () {
        if (!page?.route?.includes('views/home/chooseMall_c')) {
          common.goRoutePage(
            `${domain}a/home/${mid}/chooseMall/index?force=1`,
            'reLaunch'
          )
        }
      }
    )
    return false
  }
  // 未授权定位不启动，授权通过后进入切换商场主流程
  changeMall.checkAuth(function () {
    changeMall.afterAuth(page)
  })
}

module.exports = changeMall
