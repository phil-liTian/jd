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
 * 获取分销员客户列表
 */
export const getDisCustomerList = (data: any): Promise<ApiResponse> => {
  return request({
    url: '/api/shopping/Distributer/GetDisCustomerList',
    method: 'post',
    data
  })
}

/**
 * 导出分销员客户列表
 */
export const exportDisCustomerList = (data: any): Promise<ApiResponse> => {
  return request({
    url: '/api/shopping/Distributer/DisCustomerExport',
    method: 'post',
    data
  })
}

/**
 * 分销员解绑
 */
export const unbindCustomer = (id: number): Promise<ApiResponse> => {
  return request({
    url: '/api/shopping/Distributer/Unbind',
    method: 'post',
    data: { ID: id }
  })
}