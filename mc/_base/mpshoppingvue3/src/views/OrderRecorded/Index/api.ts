import request from '@/utils/request'

/**
 * POST /api/shopping/OrderRecorded/OrderRecordedList
 * 查询订单推送失败列表
 * @param data 查询参数
 * @returns Promise<unknown>
 */
export function OrderRecordedOrderRecordedListAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/OrderRecorded/OrderRecordedList',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/OrderRecorded/Send
 * 全部推送
 * @param data 推送参数
 * @returns Promise<unknown>
 */
export function OrderRecordedSendAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/OrderRecorded/Send',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/OrderRecorded/SendSingle/{id}
 * 单条推送
 * @param id 订单ID
 * @returns Promise<unknown>
 */
export function OrderRecordedSendSingleAPI(id: number): Promise<unknown> {
  return request({
    url: `/api/shopping/OrderRecorded/SendSingle/${id}`,
    method: 'post'
  })
}