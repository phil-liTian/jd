import request from '@/utils/request'
import type { ShopMessageConfig, GetShopMessageConfigParams, SaveShopMessageConfigParams } from './etypes'

/**
 * 获取商户短信提醒配置
 */
export function getShopMessageConfigAPI(params: GetShopMessageConfigParams) {
  return request<ShopMessageConfig>({
    url: '/api/shopping/ShopMessageConfig/Get',
    method: 'get',
    params,
  })
}

/**
 * 保存商户短信提醒配置
 */
export function saveShopMessageConfigAPI(data: SaveShopMessageConfigParams) {
  return request<number>({
    url: '/api/shopping/ShopMessageConfig/Save',
    method: 'post',
    data,
  })
}
