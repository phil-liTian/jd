import instance from './instance'
import common from '../../utils/common'
import siteCommon from '../../utils/config/site.js'

const uri = {
  getChannelInfo: 'api/taikooli/ChannelCode/CollectFields',
}

export const GetChannel = data => {
  const wxOpenIdIArray = JSON.parse(common.getCookie(siteCommon.Cookie_WxOpenIDName) || '[]')
  const mallId = getApp().globalData.mallId
  const wxOpenIdItem = wxOpenIdIArray?.find(n => n.mallid === mallId)
  return instance(uri.getChannelInfo, {
    ...data,
    uuid: common.getLigthUID(),
    openId: wxOpenIdItem?.wxOpenid,
  })
}
