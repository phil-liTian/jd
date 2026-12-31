import request from '@/utils/request'

/**
 * 获取商场配置
 */
export function getMallConfig(data: { mallID: number }): Promise<any> {
  return request({
    url: '/api/shopping/MallConfig/GetMallConfig',
    method: 'get',
    params:data,
  })
}

/**
 * 保存商场配置
 */
export function addUpdate(data: any): Promise<any> {
  return request({
    url: '/api/shopping/MallConfig/AddUpdate',
    method: 'post',
    data,
  })
}

/**
 * 调整积分金额换算比率
 */
export function adjustBonusRate(data: any): Promise<any> {
  return request({
    url: '/api/shopping/MallConfig/AdjustBonusRate',
    method: 'post',
    data,
  })
}

/**
 * 重置积分金额换算比率
 */
export function resetBonusRate(data: any): Promise<any> {
  return request({
    url: '/api/shopping/MallConfig/ResetBonusRate',
    method: 'post',
    data,
  })
}

/**
 * 获取微信小程序AppID
 */
export function getMallWxAppID(data: { mallId: number }): Promise<any> {
  return request({
    url: `/api/shopping/WxMiniExpressConfig/GetMallWxAppID?mallID=${data.mallId}`,
    method: 'post',
    data,
  })
}

/**
 * 获取支付账号列表（用于商场抽佣）
 */
export function getSharePayAccountForDDL(data: { mallID: number }): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/GetSharePayAccountForDDL',
    method: 'post',
    data,
  })
}

/**
 * 获取会员卡等级配置
 */
export function getCardLevel(data: { mallId: number }): Promise<any> {
  return request({
    url: `/api/shopping/mallconfig/GetCardLevel?mallId=${data.mallId}`,
    method: 'post',
     data,
  })
}