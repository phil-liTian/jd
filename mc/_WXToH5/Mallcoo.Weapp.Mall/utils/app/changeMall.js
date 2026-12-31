/**
 * 用户首次进入时候根据定位提示用户切换商场
 * @author zzk
 * @datetime 2021-03-29
 */
var common = require("../common.js");
var changeMall = {
  params: {
    hasInitExecute: false,
    nearBy: {}
  }
};
/**第一次进入小程序的时候，进行的一些处理 */
changeMall.execute = function (page) {
  const gd = getApp().globalData
  // 非集团版不启动
  if (!gd.isGroup) { return false }
  const homePageRoute = getApp().globalData.homePageRoute || '/views/home/index/index'
  //没配置默认开启允许根据定位切换商场
  if (getApp().globalData?.notSwitchMallByLocation || changeMall.params.hasInitExecute) {
    return false;
  }
  changeMall.params.hasInitExecute = true;
  let nearByData = {};
  var data = {
    MallID: getApp().globalData.mallId,
    Platform: 11,
    AppId: getApp().globalData.appId
  };
  const api = require('../config/api.js');
  common.invokeAPI(
    api.ApiRootUrl_LiteApp + 'lapp/gethomepage',
    data, {
    successCallback: function (result) {
      //计算位置
      var res = JSON.parse(result.d).ExItemList;
      if (res[0] && res[0].PageAsse == 5 && (res[0].SideBar == 3 || res[0].SideBar == 4)) {
        //获取场景值
        let sidebardata = []
        if (res[0].SideBar == 3 && res[0].SideBarContent) {
          sidebardata = JSON.parse(res[0].SideBarContent);
        };
        if (res[0].SideBar == 4 && res[0].SideBarStyle4Content) {
          sidebardata = JSON.parse(res[0].SideBarStyle4Content);
        };
        //整理数组
        if (sidebardata.length) {
          let arr = [].concat(
            ...sidebardata.map((item, index) => {
              return item.Mall
            })
          )
          res[0].arr = arr
        }
        if (!res[0].arr || res[0].arr.length < 1) { return }
        wx.getLocation({
          type: 'gcj02',
          isHighAccuracy:true,
          fail:function(res){
            common.logError(res.errMsg, 3,page.pageUrl);
          },
          complete: function (loc_res) {
            const latitude = loc_res.latitude
            const longitude = loc_res.longitude
            if (!latitude) { return }
            getApp().globalData.location = { latitude: latitude, longitude: longitude }
            let minDistance = 0
            let nearBy = {}
            let nearByArr=[]
            let nearByArrTop3=[]
            let i=0;
            res[0].arr.map((item,index) => {
              if (item.Location) {
                let distance = common.getDistance(latitude, longitude, item.Location.Latitude, item.Location.Longitude)
                if (minDistance == 0 || minDistance - distance > 0) {
                  minDistance = distance
                  nearBy = item
                }
                if(item.MallId!=getApp().globalData.mallId){
                  item.distance= Math.round(distance*1000);
                  nearByArr[i++]=item;
                }
              }
            })
            nearByArr.sort((a,b)=>a.distance-b.distance);
            nearByArrTop3=nearByArr.slice(0,3);
 
            changeMall.params.nearBy = nearBy
            if (getApp().globalData.mallId != nearBy.MallId) {
              let mallid = common.getCookie('selectMallId')
              if (!common.isNullOrEmpty(mallid)) {
                //不一致且非首次进入
                // 当前页面不为【注册开卡模块页面】才弹出切换商场弹窗
                if (!page.route.includes('user/obc') && !page.route.includes('user/password') && !page.route.includes('user/passwordrest')) {
                  page.setData({ ['layoutData.changeMallData']: { isShowModal: true, nearby: { minDistance, nearbyLocation: nearBy },nearByArr: nearByArrTop3} })
                  nearByData = { minDistance, nearbyLocation: nearBy };
                  changeMall.params.nearBy = nearByData
                  changeMall.params.nearByArr = nearByArrTop3;
                } else {
                  // 否则的话放开执行程序锁，进入其他页面再重新执行程序
                  changeMall.params.hasInitExecute = false;
                }
              } else {
                //不一致且首次进入
                if (nearBy.MallId && common.isNullOrEmpty(mallid)) {
                  // 当前页面为首页时才触发切换商场动作
                  if (homePageRoute.includes(page.route)) {
                    getApp().setMallId(nearBy.MallId)
                    common.setCookie('selectMallId', nearBy.MallId)
                    common.switchMall(()=>{
                      common.goHomePage('reLaunch')
                    })
                  }
                }
              }
            }
          }
        })
      }
    },
    errorCallback: '',
    retryCount: 2
  }
  );
  page.acceptLocationCallBack = function () {
    let mid = nearByData.nearbyLocation.MallId
    getApp().setMallId(mid)
    common.setCookie('selectMallId', mid)
    common.goHomePage('reLaunch')
  }
}

module.exports = changeMall;