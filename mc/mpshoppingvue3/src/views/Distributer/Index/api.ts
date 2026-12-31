import request from '@/utils/request'

/**
 * API 响应基础结构
 */
interface ApiResponse<T = any> {
  Code: number
  Data: T
  Message: string
}

/**
 * 获取分销员列表
 */
export const getDistributerList = (data: any): Promise<ApiResponse> => {
  return request({
    url: '/api/shopping/Distributer/GetDistributerList',
    method: 'post',
    data
  })
}

/**
 * 导出分销员列表
 */
export const exportDistributerList = (data: any): Promise<ApiResponse> => {
  return request({
    url: '/api/shopping/Distributer/DistributerExport',
    method: 'post',
    data
  })
}

/**
 * 获取商户列表
 */
export const getShopList = (mallID: number, excludeDel: boolean, includeGroup: boolean): Promise<ApiResponse> => {
  return request({
    url: `/api/shopping/MallProduct/GetShops/${mallID}?excludeDel=${excludeDel}&includeGroup=${includeGroup}`,
    method: 'get'
  })
}