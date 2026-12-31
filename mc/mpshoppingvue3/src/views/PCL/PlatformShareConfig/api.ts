import request from '@/utils/request'
import type { PlatformShareConfig, PlatformShareConfigSearch } from './etypes'

/**
 * 获取平台分账商场配置列表
 * 对应 Controller: PlatformShareConfigController.ConfigListPage
 * 对应 API: CMSAPIUrlConfig.PlatformShareConfig_GetList
 * 复用通用接口: src/views/PlatformShareConfig/api.ts -> getConfigListAPI
 * 真实接口: POST /api/shopping/PlatformShareConfig/GetList
 */
export const getConfigList = (data: PlatformShareConfigSearch) => {
  return request({ url: '/api/shopping/PlatformShareConfig/GetList', method: 'post', data })
}

/**
 * 保存平台分账商场配置
 * 对应 Controller: PlatformShareConfigController.UpdateConfig
 * 对应 API: CMSAPIUrlConfig.PlatformShareConfig_UpdateConfig
 * 复用通用接口: src/views/PlatformShareConfig/api.ts -> updateConfigAPI
 * 真实接口: POST /api/shopping/PlatformShareConfig/UpdateConfig
 */
export const saveConfig = (data: any) => {
  return request({ url: '/api/shopping/PlatformShareConfig/UpdateConfig', method: 'post', data })
}

/**
 * 获取商场列表
 * 对应 Controller: PlatformShareConfigController.Index
 * 对应 API: CMSAPIUrlConfig.Order_GetOpenedMalls
 * 真实接口: GET /api/shopping/Order/GetOpenedMalls
 */
export const getMallList = () => {
  return request({ url: '/api/shopping/Order/GetOpenedMalls', method: 'get' })
}

/**
 * 获取渠道列表
 * 对应 Controller: PlatformShareConfigController.Index
 * 对应 API: CMSAPIUrlConfig.PCL_GetChannelsBySourceType
 * 真实接口: POST /api/shopping/ProductChannel/GetChannelsBySourceType
 */
export const getChannelList = (data: any) => {
  return request({ url: '/api/shopping/ProductChannel/GetChannelsBySourceType', method: 'post', data })
}

/**
 * 获取指定商场对应的收款商户号
 * 对应 Controller: PlatformShareConfigController.GetNotShopIdList
 * 对应 API: CMSAPIUrlConfig.PlatformShareConfig_GetNotShopIdList
 * 复用通用接口: src/views/PlatformShareConfig/api.ts -> getNotShopIdListAPI
 * 真实接口: GET /api/shopping/PlatformShareConfig/GetNotShopIdList?mallID={0}&id={1}
 */
export const getShopList = (mallID: number, id?: number) => {
  const url = id 
    ? `/api/shopping/PlatformShareConfig/GetNotShopIdList?mallID=${mallID}&id=${id}`
    : `/api/shopping/PlatformShareConfig/GetNotShopIdList?mallID=${mallID}`
  return request({ url, method: 'get' })
}