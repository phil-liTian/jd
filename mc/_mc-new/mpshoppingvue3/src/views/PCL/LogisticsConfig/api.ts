import request from '@/utils/request'
import type { ExpressCompany, SaveExpressCompanyRequest } from './etypes'

/**
 * 获取物流公司列表
 */
export const getCompany = (data:any): Promise<ExpressCompany[]> => {
  return request({
    url: '/api/shopping/Express/GetCompanys',
    method: 'get',
    params:data
  })
}

/**
 * 保存物流公司
 */
export const saveCompany = (data: SaveExpressCompanyRequest): Promise<unknown> => {
  return request({
    url: 'api/shopping/LogisticsConfig/SaveCompany',
    method: 'post',
    data,
  })
}