import type { IApiConfig } from '../types'

export const GetTlementUnitListConfig: IApiConfig = {
  author: 'ext.zhangyongkai',
  url: '/settlementUnit/getList',
  method: 'post',
}
export const GetTlementUnitListSelectConfig: IApiConfig = {
  author: 'ext.zhangyongkai',
  url: '/settlementUnit/dropdownList',
  method: 'post',
}
export const GetTlementUnitAddConfig: IApiConfig = {
  author: 'ext.zhangyongkai',
  url: '/settlementUnit/add',
  method: 'post',
}
export const GetTlementUnitUpdateConfig: IApiConfig = {
  author: 'ext.zhangyongkai',
  url: '/settlementUnit/update',
  method: 'post',
}
export const GetSettlementListConfig: IApiConfig = {
  author: 'ext.zhangyongkai',
  url: '/settlement/getList',
  method: 'post',
}
export const DelSettlementUnitConfig: IApiConfig = {
  author: 'ext.zhangyongkai',
  url: '/settlementUnit/delete',
  method: 'post',
}
// 商户接口
export const GetShopListConfig: IApiConfig = {
  author: 'ext.zhangyongkai',
  url: '/shop/getCategoryShopList',
  method: 'post',
}

// 商户接口 下拉
export const GetShopListSelectConfig: IApiConfig = {
  author: 'ext.zhangyongkai',
  url: '/shop/getList',
  method: 'post',
}
// 重新生成
export const GetResetExportTypeConfig: IApiConfig = {
  author: 'ext.zhangyongkai',
  url: '/settlement/resetExportType',
  method: 'post',
}

// 券清算单列表
export const GetPageListConfig: IApiConfig = {
  author: 'ext.gelian',
  url: '/a/coupon/api/Liquidation/GetPageList',
  method: 'post',
}
// 券 重新生成
export const RebuildStatisticsConfig: IApiConfig = {
  author: 'ext.gelian',
  url: '/a/coupon/api/Liquidation/RebuildStatistics',
  method: 'post',
}
// 平台手续费 积分手续费明细
export const commissionExportAddConfig: IApiConfig = {
  author: 'ext.zhangyongkai',
  url: '/commissionExport/add',
  method: 'post',
}
// 平台手续费 积分手续费明细 列表
export const commissionExportListConfig: IApiConfig = {
  author: 'ext.zhangyongkai',
  url: '/commissionExport/getList',
  method: 'post',
}
