const common = require('../../utils/common.js')
const uris = {
  getSmartParkingToolsUri: 'api/taikooli/park/ParkCombineList',
}

export const getSmartParkingTools = function(postData) {
  const api = getApp().globalData.domain + uris.getSmartParkingToolsUri
  return new Promise(resolve => {
    common.invokeAPI(api, postData, {
      successCallback: res => {
        resolve(res)
      },
      errorCallback: err => {
        common.showToast(err.e ? err.e : '网络异常,请重试')
      },
    })
  })
}
