import request from '@/utils/request'
import type { SearchForm, OrderStatisticsResponse } from './etypes'

/**
 * 获取商户订单统计列表
 * @param data 查询参数
 * @returns Promise<OrderStatisticsResponse>
 */
export function getShopOrderStatisticsListAPI(data: SearchForm): Promise<any> {
  return request({
    url: '/api/shopping/OrderStatistics/GetStatisticsForShop',
    method: 'post',
    data
  })
}

/**
 * 导出商户订单统计Excel
 * @param data 查询参数
 * @returns Promise<any>
 */
export function exportShopOrderStatisticsAPI(data: SearchForm): Promise<any> {
  return request({
    url: '/api/shopping/OrderStatistics/OrderStatisticsExportForShop',
    method: 'post',
    data
  })
}