import request from '@/utils/request'
import { settlementapi as api } from './config'
import type {
  baseListResp,
  TlementUnitListResp,
  TlementUnitListParams,
  LementUnitResp,
  LementUnitParams,
  SettlementListParams,
  SettlementListResp,
  DelSettlementUnitParams,
  ShopListParams,
  ShopListRespData,
  ShopListSelectRespData,
  TlementUnitSelectResp,
  resetExportTypeParams,
  PageListResp,
  PageListParams,
  RebuildStatisticsParams,
  commissionExportAddParams,
  commissionExportListParams,
} from './types/liquidation'
import {
  GetTlementUnitListConfig,
  GetTlementUnitAddConfig,
  GetTlementUnitUpdateConfig,
  GetSettlementListConfig,
  DelSettlementUnitConfig,
  GetShopListConfig,
  GetShopListSelectConfig,
  GetTlementUnitListSelectConfig,
  GetResetExportTypeConfig,
  GetPageListConfig,
  RebuildStatisticsConfig,
  commissionExportAddConfig,
  commissionExportListConfig,
} from './config/liquidation'

// 清算主体列表
function requestGetTlementUnitList(data: TlementUnitListParams): Promise<TlementUnitListResp[]> {
  return request({
    url: api + GetTlementUnitListConfig.url,
    method: GetTlementUnitListConfig.method,
    data,
  })
}
// 清算主体下拉
function requestGetTlementUnitSelect(data: ShopListParams): Promise<TlementUnitSelectResp> {
  return request({
    url: api + GetTlementUnitListSelectConfig.url,
    method: GetTlementUnitListSelectConfig.method,
    data,
  })
}
// 新增 清算主体接口
function requestTlementUnitAdd(data: LementUnitParams): Promise<LementUnitResp> {
  return request({
    url: api + GetTlementUnitAddConfig.url,
    method: GetTlementUnitAddConfig.method,
    data,
  })
}
// 编辑 清算主体接口
function requestTlementUnitUpdate(data: LementUnitParams): Promise<LementUnitResp> {
  return request({
    url: api + GetTlementUnitUpdateConfig.url,
    method: GetTlementUnitUpdateConfig.method,
    data,
  })
}
// 积分清算单列表接口
function requestGetSettlementList(data: SettlementListParams): Promise<SettlementListResp> {
  return request({
    url: api + GetSettlementListConfig.url,
    method: GetSettlementListConfig.method,
    data,
  })
}
// 清算主体删
function requestDelSettlementUnit(data: DelSettlementUnitParams): Promise<LementUnitResp> {
  return request({
    url: api + DelSettlementUnitConfig.url,
    method: DelSettlementUnitConfig.method,
    data,
  })
}
// 商户接口
function requestGetShopList(data: ShopListParams): Promise<ShopListRespData> {
  return request({
    url: api + GetShopListConfig.url,
    method: GetShopListConfig.method,
    data,
  })
}
// 商户接口 下拉
function requestGetShopSelectList(data: ShopListParams): Promise<ShopListSelectRespData> {
  return request({
    url: api + GetShopListSelectConfig.url,
    method: GetShopListSelectConfig.method,
    data,
  })
}
// 重新生成 积分清算单
function requestResetExportType(data: resetExportTypeParams): Promise<LementUnitResp> {
  return request({
    url: api + GetResetExportTypeConfig.url,
    method: GetResetExportTypeConfig.method,
    data,
  })
}

// 券清算单列表
function requestGetPageList(data: PageListParams): Promise<PageListResp> {
  return request({
    url: GetPageListConfig.url,
    method: GetPageListConfig.method,
    data,
  })
}

// 券重新生成
function requestRebuildStatistics(data: RebuildStatisticsParams): Promise<unknown> {
  return request({
    url: RebuildStatisticsConfig.url,
    method: RebuildStatisticsConfig.method,
    data,
  })
}

// 平台手续费 积分手续费明细
function requestcommissionExportAdd(data: commissionExportAddParams): Promise<LementUnitResp> {
  return request({
    url: api + commissionExportAddConfig.url,
    method: commissionExportAddConfig.method,
    data,
  })
}

// 平台手续费 积分手续费明细 列表
function requestcommissionExportList(data: commissionExportAddParams): Promise<commissionExportListParams> {
  return request({
    url: api + commissionExportListConfig.url,
    method: commissionExportListConfig.method,
    data,
  })
}

//测试 用
// function requestGetShopList(data: ShopListParams): Promise<ShopListRespBase<ShopListRespData>> {
//   return new Promise((resolve) => {
//     resolve({
//       bizCode: 0,
//       msg: 'success',
//       data: {
//         shops: [
//           {
//             category: {
//               id: 100,
//               name: '餐饮',
//             },
//             shops: [
//               {
//                 id: 1011482,
//                 name: '1436ERDOS',
//               },
//               {
//                 id: 1011484,
//                 name: 'lys测试',
//               },
//               {
//                 id: 1011485,
//                 name: '麦当劳',
//               },
//               {
//                 id: 1011512,
//                 name: '禾&绿',
//               },
//               {
//                 id: 1011913,
//                 name: '新商户',
//               },
//               {
//                 id: 1011915,
//                 name: '新雅食品',
//               },
//               {
//                 id: 1011953,
//                 name: '新源茶叶',
//               },
//               {
//                 id: 1012417,
//                 name: '肯德基',
//               },
//               {
//                 id: 1453544,
//                 name: '胡子大厨',
//               },
//               {
//                 id: 1454204,
//                 name: '牛牛&寿喜烧',
//               },
//               {
//                 id: 1011506,
//                 name: '吃吃',
//               },
//               {
//                 id: 1011914,
//                 name: '新商户2',
//               },
//             ],
//           },
//           {
//             category: {
//               id: 121,
//               name: '娱乐',
//             },
//             shops: [
//               {
//                 id: 1011505,
//                 name: '马其顿儿童',
//               },
//               {
//                 id: 1015589,
//                 name: 'vivo',
//               },
//             ],
//           },
//         ],
//       },
//     })
//   })
// }
export default {
  requestGetTlementUnitList,
  requestTlementUnitAdd,
  requestTlementUnitUpdate,
  requestGetSettlementList,
  requestDelSettlementUnit,
  requestGetShopList,
  requestGetShopSelectList,
  requestGetTlementUnitSelect,
  requestResetExportType,
  requestGetPageList,
  requestRebuildStatistics,
  requestcommissionExportAdd,
  requestcommissionExportList,
}
