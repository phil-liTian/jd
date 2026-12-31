import request from '@/utils/request'
/**
 * 获取弹框中需要添加的 微信或者支付宝的appid
 */

export function customeGetMiniAppsAPI(data: any): Promise<unknown> {
  return request({
    url: `${config.liteApp}api/QRCodeConfigApi/GetMiniApps`,
    data,
  })
}
/**
 *更新普通二维码
 */
export function customeUpdateMiniAppCodeAPI(data: any): Promise<unknown> {
  return request({
    url: `${config.liteApp}api/QRCodeConfigApi/UpdateMiniAppCode`,
    data,
  })
}
/**
 * 获取普通二维码列表
 */
export function customeGetUniversalCodeListAPI(data: any): Promise<unknown> {
  return request({
    url: `${config.liteApp}api/QRCodeConfigApi/GetUniversalCodeList`,
    data,
  })
}
/**
 * 删除普通二维码列表
 */
export function customeDelUniversalCodeAPI(data: any): Promise<unknown> {
  return request({
    url: `${config.liteApp}api/QRCodeConfigApi/DelUniversalCode`,
    data,
  })
}
/**
 * 生成短码
 */
export function customeGetUniversalUrlAPI(data: any): Promise<unknown> {
  return request({
    url: `${config.liteApp}api/QRCodeConfigApi/GetUniversalUrl`,
    data,
  })
}

