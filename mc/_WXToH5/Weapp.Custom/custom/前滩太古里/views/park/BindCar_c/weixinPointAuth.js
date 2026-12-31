const bindCarApi = require('../../../extra/apis/bindCar')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')

function getParamsFromWeixinPath(param, url) {
  var weixinPath = '&' + url + '&'
  var reg = new RegExp('&' + param + '=.*?&')
  var res = String(weixinPath.match(reg))
  return res.replace(param + '=', '').replace(/&/g, '')
}

function weixinPointAuth(item, weixinPointPath, wxPath) {
  let plate_number = item.plateNo
  let plate_color = plate_number.length === 8 ? 'GREEN' : 'BLUE'
  let wx_mnp_openid = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
  //微信授权要求的格式
  var params = {
    mchid: getParamsFromWeixinPath('mch_id', wxPath),
    sub_mchid: getParamsFromWeixinPath('sub_mch_id', wxPath),
    openid: wx_mnp_openid,
    plate_number: plate_number,
    plate_color: plate_color,
    trade_scene: 'PARKING',
  }
  wx.navigateToMiniProgram({
    appId: 'wxbcad394b3d99dac9',
    path: weixinPointPath,
    extraData: params,
    success() {
      wx.showToast({
        title: '正在跳转微信无感授权',
      })
    },
    fail() {
      //dosomething
    },
    complete() {
      //dosomething
    },
  })
}

function gotoWxPointOpen(item, weixinPathDefault, status) {
  bindCarApi
    .getBindCarWeixinPoint({
      plateBindID: item.id,
      plateNo: item.plateNo,
      wxappID: getApp().globalData.appId,
      needQueryState: status,
      isWXApp: true,
    })
    .then(res => {
      let pathRes = res.d
      let length = pathRes.split('?').length
      let wxPath = length > 1 ? pathRes.split('?')[1] : pathRes
      const weixinPointPath = length > 1 ? pathRes.split('?')[0] : weixinPathDefault
      weixinPointAuth(item, weixinPointPath, wxPath)
    })
}

module.exports = {
  gotoWxPointOpen,
}
