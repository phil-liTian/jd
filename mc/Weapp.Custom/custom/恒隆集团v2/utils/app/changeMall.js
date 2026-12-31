/**
 * 用户首次进入时候根据定位提示用户切换商场
 * @author zzk
 * @datetime 2021-03-29
 */
var common = require('../common.js')
import { getMallList }  from '../../extra/extraUtils/getMall'
import {getPageObj} from '../../extra/extraUtils/extraUtils'

//解析mallid和相关参数
const analysisUrl = function (url) {
  var mallid = getApp().globalData.mallId;
  var params = "";
  var collection = [];
  if (url.indexOf("?") > -1) {
    var index = url.indexOf("?");
    var path = url.substring(0, index);
    params = url.substring(index + 1);
    var matches = path.match(/(\d{5})/);
    if (matches && matches.length > 0) {
      mallid = matches[0];
    }
  } else {
    var matches = url.match(/(\d{5})/);
    if (matches && matches.length > 0) {
      mallid = matches[0];
    }
  }
  collection.push(mallid);
  collection.push(params);
  return collection;
}


var changeMall = {
  params: {
    hasInitExecute: false,
    nearBy: {},
  },
}
/** 第一次进入小程序的时候，进行的一些处理 */
changeMall.execute = async function (page) {
  const gd = getApp().globalData
  // 非集团版不启动
  if (!gd.isGroup) { return false }
  const homePageRoute = getApp().globalData.homePageRoute || '/views/home/index/index'

  // 杭州恒隆跳过
  const launchOptions = wx.getLaunchOptionsSync()
  const {noChooseMall,q, mallId, url} = launchOptions.query
  const decodeQ =  decodeURIComponent(q || url) || ''
  const matchMallId = analysisUrl(decodeQ)
  console.log('%c ===>', 'font-size:20px;color:#5c5c;', decodeQ,matchMallId)
  if((noChooseMall === '1' || decodeQ?.includes('noChooseMall=1') ) && (mallId || matchMallId[0])) {
    common.setCookie('selectMallId',mallId || matchMallId[0] )
  }
  // 没配置默认开启允许根据定位切换商场
  if (getApp().globalData?.notSwitchMallByLocation || changeMall.params.hasInitExecute) {
    return false
  }
  let mallid = common.getCookie('selectMallId')
  if(!mallid) {
    const { mallId:mid, domain} = getApp().globalData
    const chooseMallUrl = `${domain}a/home/${mid}/chooseMall/index`
    if(!getPageObj(-1)?.pageUrl?.includes?.(chooseMallUrl)) {
      common.goRoutePage(`${domain}a/home/${mid}/chooseMall/index?force=1`, 'reLaunch')
    }
  }
  return
  changeMall.params.hasInitExecute = true
  let nearByData = {}
  const cityList = await getMallList()
  wx.getLocation({
    type: 'gcj02',
    isHighAccuracy: true,
    complete: function (loc_res) {
      const latitude = loc_res.latitude
      const longitude = loc_res.longitude
      const {mallId, domain} = getApp().globalData
      // 未授权
      if(loc_res?.errMsg?.includes('getLocation:fail')){
        return
      }
      if (!latitude) {
        common.goRoutePage(`${domain}a/home/${mallId}/chooseMall/index`, 'reLaunch')
        console.log('列表')
        return
      }
      getApp().globalData.location = { latitude: latitude, longitude: longitude }
      // 最小距离要求
      let minDistance = 100
      let nearBy = {}
      cityList.map(item => {
        if (item.Location) {
          let distance = common.getDistance(latitude, longitude, item.Location.Latitude, item.Location.Longitude)
          if (minDistance - distance > 0) {
            minDistance = distance
            nearBy = item
          }
        }
      })
      // 附近无商场 且非第一次
      if(!nearBy.MallId && !common.getCookie('selectMallId')){
        common.goRoutePage(`${domain}a/home/${mallId}/chooseMall/index`, 'reLaunch')
        return
      }
      changeMall.params.nearBy = nearBy
      if (getApp().globalData.mallId != nearBy.MallId && nearBy?.MallId) {
        let mallid = common.getCookie('selectMallId')
        if (!common.isNullOrEmpty(mallid)) {

          // 不一致且非首次进入
          // 当前页面不为【注册开卡模块页面】才弹出切换商场弹窗
          if (!page.route.includes('user/obc') && !page.route.includes('user/password') && !page.route.includes('user/passwordrest')) {
            page.setData({ ['layoutData.changeMallData']: { isShowModal: true, nearby: { minDistance, nearbyLocation: nearBy } } })
            nearByData = { minDistance, nearbyLocation: nearBy }
          } else {
            // 否则的话放开执行程序锁，进入其他页面再重新执行程序
            changeMall.params.hasInitExecute = false
          }
        } else {
          // 不一致且首次进入
          if (nearBy.MallId && common.isNullOrEmpty(mallid)) {
            debugger
            // 当前页面为首页时才触发切换商场动作
            if (homePageRoute.includes(page.route)) {
              getApp().setMallId(nearBy.MallId)
              common.switchMall()
              common.setCookie('selectMallId', nearBy.MallId)
              common.goHomePage('reLaunch')
            }
          }
        }
      }
    },
  })
  page.acceptLocationCallBack = function () {
    let mid = nearByData.nearbyLocation.MallId
    getApp().setMallId(mid)
    common.setCookie('selectMallId', mid)
    common.goHomePage('reLaunch')
  }
}

module.exports = changeMall
