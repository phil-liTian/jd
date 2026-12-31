import common from '@/libs/utils/common'
import store from '@/store/index'

function createWholeUrl(url) {
  return `${store.getters.domain}a/parking/${store.getters.mid}${url}`
}

// 微信小程序绑车
function gotoWxMiniPark({ plateNo = '', path = '', wxPath = '', success = () => {} }) {
  const { appid, sub_appid, mch_id, sub_mch_id, nonce_str, sign_type, sign, sub_openid, openid } = common.queryStringToObj(wxPath)
  const extraData = {
    appid,
    sub_appid,
    mch_id,
    sub_mch_id,
    nonce_str,
    sign_type,
    sign,
    trade_scene: 'PARKING',
    plate_number: plateNo,
  }
  if (sub_openid != '' && sub_openid != null) {
    extraData['sub_openid'] = sub_openid
  } else {
    extraData['openid'] = openid
  }
  uni.navigateToMiniProgram({
    appId: 'wxbcad394b3d99dac9',
    extraData,
    path,
    success: (res) => {
      typeof success === 'function' && success(res)
    },
  })
}

// 微信小程序支付分绑车
function gotoWxMiniPointPark({ plateNo = '', openId = '', path = '', wxPath = '', success = () => {} }) {
  const { mch_id, sub_mch_id } = common.queryStringToObj(wxPath)
  const extraData = {
    mchid: mch_id,
    sub_mchid: sub_mch_id,
    openid: openId,
    plate_number: plateNo,
    plate_color: plateNo.length === 8 ? 'GREEN' : 'BLUE',
    trade_scene: 'PARKING',
  }
  uni.navigateToMiniProgram({
    appId: 'wxbcad394b3d99dac9',
    extraData,
    path,
    success: (res) => {
      typeof success === 'function' && success(res)
    },
  })
}

// 支付宝小程序绑车
function gotoAliPayMiniPark({ plateNo = '', isvAppId = '', isvCreditUrl = '', bindCar = true }) {
  let path = ''
  if (bindCar) {
    path = `pages/credit-parking/index?isvAppid=${isvAppId}&carNumber=${plateNo}&isvCreditUrl=${isvCreditUrl}` // 绑车
  } else {
    path = `pages/parking-fee/index` // 解绑
  }
  uni.navigateToMiniProgram({
    appId: '2021001102642986',
    path,
  })
}

export default {
  createWholeUrl,
  gotoWxMiniPark,
  gotoWxMiniPointPark,
  gotoAliPayMiniPark,
}
