
let isShown = false
let dataPromise = null;
import common from '../common'
function qdAd(page) {
  // 原有的 quAd 函数逻辑
  console.log('quAd function called');
  if(!isShown) {
    const {domain, appId, mallId} = getApp().globalData
    const handleAdData = (data) => {
      const {enableStatus, openScreenAdvertiseCode} = data
      page.setData({
        ['layoutData.showGlobalAd']: {
          isShow: enableStatus && openScreenAdvertiseCode,
          code: openScreenAdvertiseCode
        },
      })
      if(!enableStatus || !openScreenAdvertiseCode) {
         isShown = true
      }
    }
    if(!dataPromise) {
      dataPromise = common.invokeAPI(`${domain}api/customv3/advertise/getProjectAdvertise`, {
      MallID: mallId,
      miniProgramAppId: appId,
    })
    }
    dataPromise.then(res => {
      if(res.d.bizCode === 1) {
        handleAdData(res.d.data)
      }else {
        isShown = true
      }
    }).catch(() => {
      isShown = true
    })
    
    page.onGlobalAdClose = function () {
      isShown = true
    }
  }
}

function init() {
  // 初始化全局广告监听
  console.log('全局广告模块初始化完成');
}

module.exports = {
  qdAd: qdAd,
  init: init,
};