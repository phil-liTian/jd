import request from '@/utils/request'

/**
 * GET /api/shopping/Order/Get
 * 获取订单详情
 */
export function OrderGetAPI(params: { orderID: number; mallId?: number; shopId?: number }): Promise<any> {
  return request({
    url: '/api/shopping/Order/Get',
    method: 'get',
    params,
  })
}