import instance from './instance'
import common from '../../utils/common'
import siteCommon from '../../utils/config/site.js'

const uri = {
  GetBindCarWeixinPoint: 'api/taikooli/BindCar/GetBindCarWeixinPoint',
  getUserPlateNo: 'api/taikooli/BindCar/UserPlateNo',
  getUserPlateNoList: 'api/taikooli/Park/UserPlateNoList',
}

/**
 * @describe: 获取微信支付分授权地址
 * @user: holmes
 * @date: 2021/9/26
 * @params:
 * @return:
 */

export const getBindCarWeixinPoint = data => {
  const wxOpenIdIArray = JSON.parse(common.getCookie(siteCommon.Cookie_WxOpenIDName) || '[]')
  const mallId = getApp().globalData.mallId
  const wxOpenIdItem = wxOpenIdIArray?.find(n => n.mallid === mallId)
  return instance(uri.GetBindCarWeixinPoint, {
    ...data,
    uuid: common.getLigthUID(),
    openId: wxOpenIdItem?.wxOpenid,
  })
}

export const getUserPlateNo = data => {
  const wxOpenIdIArray = JSON.parse(common.getCookie(siteCommon.Cookie_WxOpenIDName) || '[]')
  const mallId = getApp().globalData.mallId
  const wxOpenIdItem = wxOpenIdIArray?.find(n => n.mallid === mallId)
  return instance(uri.getUserPlateNo, {
    ...data,
    uuid: common.getLigthUID(),
    openId: wxOpenIdItem?.wxOpenid,
  })
}
export const getUserPlateNoList = data => instance(uri.getUserPlateNoList, data)
