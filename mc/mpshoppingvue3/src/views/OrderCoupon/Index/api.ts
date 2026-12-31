import request from '@/utils/request'

/**
 * POST /api/shopping/OrderCoupon/QueryList
 * 查询抖音券明细列表
 * @param data 查询参数
 * @returns Promise<unknown>
 */
export function OrderCouponQueryListAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/OrderCoupon/GetList',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/OrderCoupon/Export
 * 导出抖音券明细Excel
 * @param data 导出参数
 * @returns Promise<unknown>
 */
export function OrderCouponExportAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/OrderCoupon/Export',
    method: 'post',
    data
  })
}