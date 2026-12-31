import request from '@/utils/request'
import type { SearchForm, OrderStatisticsResponse } from './etypes'

/**
 * 获取订单统计列表
 * @param data 查询参数
 * @returns Promise<OrderStatisticsResponse>
 */
export function getOrderStatisticsListAPI(data: SearchForm): Promise<any> {
  return request({
    url: '/api/shopping/OrderStatistics/GetStatistics',
    method: 'post',
    data
  })
}

/**
 * 导出订单统计Excel
 * @param data 查询参数
 * @returns Promise<any>
 */
export function exportOrderStatisticsAPI(data: SearchForm): Promise<any> {
  return request({
    url: '/api/shopping/OrderStatistics/OrderStatisticsExport',
    method: 'post',
    data
  })
}
/**
 * GET /api/shopping/OrderStatistics/GetShopByMallId
 * 获取商场下商户列表
 * @param data - {mallID} 商场ID
 * @returns Promise
 */
export function getShopByMallIdAPI(data: { MallID: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/OrderStatistics/GetShopByMallId',
    method: 'get',
    params: data,
  })
}