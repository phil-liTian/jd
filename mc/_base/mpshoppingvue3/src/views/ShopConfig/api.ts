import request from '@/utils/request'

import type { ShopMarketingConfig, RebateConfig, ShopListSearchParams, ShopInfo, ShopPlateConfig, BatchSettingsParams, SharePayAccount } from './etypes'
import { method } from 'lodash'

/**
 * 获取营销活动配置
 * GET /api/shopping/ShopConfig/GetShopMarketingConfig
 * @param mallID 商场ID
 * @param shopID 商户ID
 */
export function ShopConfigGetShopMarketingConfigAPI(mallID: number, shopID?: number): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/GetShopMarketingConfig',
    method: 'get',
    params: { mallID, shopID },
  })
}

/**
 * 保存营销活动配置
 * POST /api/shopping/ShopConfig/SaveShopMarketingConfig
 * @param data 营销活动配置数据
 */
export function ShopConfigSaveShopMarketingConfigAPI(data: ShopMarketingConfig): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/SaveShopMarketingConfig',
    method: 'post',
    data,
  })
}

/**
 * 获取分账比例配置
 * GET /api/shopping/ShopConfig/GetRebateConfig
 * @param mallID 商场ID
 * @param shopID 商户ID
 */
export function ShopConfigGetRebateConfigAPI(mallID: number, shopID: number): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/GetRebateConfig',
    method: 'get',
    params: { mallID, shopID },
  })
}

/**
 * 保存分账比例配置
 * POST /api/shopping/ShopConfig/SaveRebateConfig
 * @param data 分账比例配置数据
 */
export function ShopConfigSaveRebateConfigAPI(data: RebateConfig): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/SaveRebateConfig',
    method: 'post',
    data,
  })
}

/**
 * 获取分享收款账号列表
 * GET /api/shopping/ShopConfig/GetSharePayAccountList
 * @param mallID 商场ID
 */
export function ShopConfigGetSharePayAccountListAPI(mallID: number): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/GetSharePayAccountList',
    method: 'get',
    params: { mallID },
  })
}

/**
 * 获取商户列表
 * GET /api/shopping/ShopConfig/GetShopList
 * @param params 搜索参数
 */
export function ShopConfigGetShopListAPI(params: ShopListSearchParams): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/GetShopList',
    method: 'get',
    params,
  })
}

/**
 * 导出商户列表
 * GET /api/shopping/ShopConfig/ExportShopList
 * @param params 搜索参数
 */
export function ShopConfigExportShopListAPI(params: ShopListSearchParams): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/ExportShopList',
    method: 'post',
    data:params,
    // responseType: 'blob',
  })
}

/**
 * 批量更新商户
 * POST /api/shopping/ShopConfig/BatchUpdateShop
 * @param data 批量设置参数
 */
export function ShopConfigBatchUpdateShopAPI(data: BatchSettingsParams): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/BatchUpdateShop',
    method: 'post',
    data,
  })
}

/**
 * 获取商户板块配置
 * GET /api/shopping/ShopConfig/GetShopPlateConfig
 * @param mallID 商场ID
 */
export function ShopConfigGetShopPlateConfigAPI(mallID: number): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/GetShopPlateConfig',
    method: 'get',
    params: { mallID },
  })
}

/**
 * 保存商户板块配置
 * POST /api/shopping/ShopConfig/SaveShopPlateConfig
 * @param data 商户板块配置数据
 */
export function ShopConfigSaveShopPlateConfigAPI(data: ShopPlateConfig): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/SaveShopPlateConfig',
    method: 'post',
    data,
  })
}

/**
 * 获取商户列表页面数据
 * POST /api/shopping/ShopConfig/GetShowShopList
 * @param params 搜索参数
 */
export function ShopConfigGetShopListPageAPI(params: ShopListSearchParams): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/GetShowShopList',
    method: 'post',
    data: params,
  })
}

/**
 * 更新商户板块配置
 * POST /api/shopping/ShopConfig/UpdateShopShowSetting
 * @param data 配置数据
 */
export function ShopConfigUpdateShopShowSettingAPI(data: any): Promise<any> {
  return request({
    url: '/api/shopping/MallConfig/UpdateShopShowSetting',
    method: 'post',
    data,
  })
}

/**
 * 批量更新商户设置
 * POST /api/shopping/ShopConfig/BatchUpdateSettings
 * @param data 批量设置参数
 */
export function ShopConfigBatchUpdateSettingsAPI(data: any): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/BatchUpdateSettings',
    method: 'post',
    data,
  })
}

/**
 * 获取商场楼层
 * GET /api/shopping/MallConfig/GetMallFloors
 * @param mallID 商场ID
 */
export function GetMallFloorsAPI(mallID: number): Promise<any> {
  return request({
    url: '/api/shopping/MallConfig/GetMallFloors',
    method: 'get',
    params: { mallID },
  })
}

/**
 * 商户入驻
 * POST /api/shopping/MallShop/ShopSettleIn
 * @param data 入驻参数
 */
export function MallShopShopSettleInAPI(data: any): Promise<any> {
  return request({
    url: '/api/shopping/MallShop/ShopSettleIn',
    method: 'post',
    data,
  })
}

/**
 * 获取商铺信息
 * GET /api/shopping/MallShop/GetECShops
 * @param mallId 商场ID
 */
export function GetSelBusinessIndexAPI(data: any): Promise<any> {
  return request({
     baseURL: config.local,
    params:data,
    withCredentials: true,
    method: 'post',
    url: `/SelBusiness/Index`,
  })
  
}
/**
 * 获取已存在的电商商铺
 * GET /api/shopping/MallShop/GetECShops
 * @param mallId 商场ID
 */
export function MallShopGetECShopsAPI(mallId: number): Promise<any> {
  return request({
    url: '/api/shopping/MallShop/GetECShops',
    method: 'get',
    params: { mallId },
  })
}

/**
 * 更新商场抽佣比例
 * POST /api/shopping/ShopConfig/UpdateMallBrokerageScale
 * @param data 抽佣比例参数
 */
export function ShopConfigUpdateMallBrokerageScaleAPI(data: any): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/UpdateMallBrokerageScale',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/ShopConfig/GetSharePayAccountForDDL
 * 获取分享收款账号列表
 * @param mallID 商场ID
 */
export function ShopConfigGetSharePayAccountForDDLAPI(mallID: number): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/GetSharePayAccountForDDL',
    method: 'post',
    data: { mallID },
  })
}

/**
 * POST /api/shopping/ShopConfig/UpdProductChangeOnSale
 * 更新商品上架是否审核
 * @param data 商品上架审核参数
 */
export function ShopConfigUpdProductChangeOnSaleAPI(data: any): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/UpdProductChangeOnSale',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/ShopConfig/UpdQwKfStatus
 * 更新企微客服状态
 * @param data 企微客服状态参数
 */
export function ShopConfigUpdQwKfStatusAPI(data: any): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/UpdQwKfStatus',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/ShopConfig/UpdQwKfID
 * 更新企微客服ID
 * @param data 企微客服ID参数
 */
export function ShopConfigUpdQwKfIDAPI(data: any): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/UpdQwKfID',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/ShopConfig/UpdWxExpressStatus
 * 更新微信物流助手状态
 * @param data 微信物流助手状态参数
 */
export function ShopConfigUpdWxExpressStatusAPI(data: any): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/UpdWxExpressStatus',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/ShopConfig/UpdWxExpressConfig
 * 更新微信物流助手配置
 * @param data 微信物流助手配置参数
 */
export function ShopConfigUpdWxExpressConfigAPI(data: any): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/UpdWxExpressConfig',
    method: 'post',
    data,
  })
}

/**
 * 更新商户展示配置（统一接口）
 * POST /api/shopping/ShopConfig/AddOrUpdateShopShow
 * 用于：状态变更、合同号变更、排序变更、消费积分变更、商场审核退款变更、商场自营商户变更
 * @param data 商户展示配置参数
 */
export function ShopConfigUpdateShopShowAPI(data: any): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/AddOrUpdateShopShow',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/ShopConfig/GetWxExpressConfigList
 * 获取微信物流助手配置列表
 * @param data 查询参数
 */
export function ShopConfigGetWxExpressConfigListAPI(data: any): Promise<any> {
  return request({
    url: '/api/shopping/WxMiniExpressConfig/GetList',
    method: 'post',
    data,
  })
}

/**
 * GET /api/shopping/MallConfig/CheckInAccountAuth
 * 检查商户入驻权限
 * @param mallID 商场ID
 */
export function MallConfigCheckInAccountAuthAPI(mallID: number): Promise<any> {
  return request({
    url: `/api/shopping/MallConfig/CheckInAccountAuth?mallid=${mallID}`,
    method: 'post',
    data: { mallID },
  })
}


