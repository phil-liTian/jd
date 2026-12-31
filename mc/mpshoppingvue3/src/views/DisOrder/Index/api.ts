import request from '@/utils/request'
import type { SearchForm, DisOrderListResponse, DisOrderDetailListResponse } from './etypes'

/**
 * 获取商户列表
 * POST /api/shopping/MallProduct/GetShops/{mallID}?excludeDel={excludeDel}&includeGroup={includeGroup}
 */
export function getShopsAPI(data: { MallID: number; excludeDel: boolean; includeGroup: boolean }): Promise<unknown> {
  return request({
    url: `/api/shopping/MallProduct/GetShops/${data.MallID}?excludeDel=${data.excludeDel}&includeGroup=${data.includeGroup}`,
    method: 'get',
  })
}

/**
 * 获取分销订单列表
 * POST /api/shopping/DisOrder/GetDOrderList
 */
export function getDisOrderListAPI(data: SearchForm): Promise<unknown> {
  return request({
    url: '/api/shopping/DisOrder/GetDOrderList',
    method: 'post',
    data,
  })
}

/**
 * 获取分销订单明细
 * POST /api/shopping/DisOrder/GetDOrderDetail
 */
export function getDisOrderDetailAPI(data: { DOrderID: number; MallID: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/DisOrder/GetDOrderDetail',
    method: 'post',
    data,
  })
}

/**
 * 导出分销订单
 * POST /api/shopping/DisOrder/DisOrderExport
 */
export function exportDisOrderAPI(data: SearchForm): Promise<unknown> {
  return request({
    url: '/api/shopping/DisOrder/DisOrderExport',
    method: 'post',
    data,
  })
}

/**
 * 佣金发放失败重试
 * POST /api/shopping/DisOrder/ReleaseRetry?dTradeID={dTradeID}&mallId={mallId}
 */
export function releaseRetryAPI(data: { dTradeID: number; mallId: number }): Promise<unknown> {
  return request({
    url: `/api/shopping/DisOrder/ReleaseRetry?dTradeID=${data.dTradeID}&mallId=${data.mallId}`,
    method: 'post',
    data: {},
  })
}