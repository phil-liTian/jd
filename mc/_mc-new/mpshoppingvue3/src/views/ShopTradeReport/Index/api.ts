import request from '@/utils/request'
import type { ShopTradeReportSearch, ShopReportModel } from './etypes'

/**
 * POST - /api/shopping/Report/ShopTradeReport
 * 获取商户交易趋势数据
 * @param data 查询参数
 * @returns 交易趋势响应数据
 */
export function getShopTradeReportAPI(data: ShopTradeReportSearch) {
  return request<ShopReportModel>({
    url: '/api/shopping/Report/ShopTradeReport',
    method: 'post',
    data,
  })
}
