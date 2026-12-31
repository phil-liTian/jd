const common = require('../../utils/common')

export function getOpenId () {
  return new Promise(function (resolve, reject) {
    var openId = common.getCookie('_mnp_openid')
    if (!!openId) {
      resolve(openId)
      return
    }
    common.getcode(function (code) {
      common.invokeAPI(
        `${getApp().globalData.domain}api/passport/wx/mp/getLightUid`,
        { MallID: getApp().globalData.mallId, mpAppId: getApp().globalData.appId, mpAuthCode: code },
        {
          successCallback (res) {
            if (res?.m === 1) {
              let mpOpenId = res.d ? res.d.mpOpenId : ''
              resolve(mpOpenId)
            } else {
              reject('')
            }
          },
          errorCallback () {
            reject('')
          },
        }
      )
    })
  })
}