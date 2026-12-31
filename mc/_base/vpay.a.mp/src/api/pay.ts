import request from '@/utils/request'

/**
 * 获取消费订单列表
 */
export function getConsumeOrderList(data: any) {
  return request({
    url: '/api/pay2/OfflineConsume/getOrderList',
    method: 'post',
    data
  })
}

/**
 * 获取消费退款订单列表
 */
export function getConsumeRefundOrderList(data: any) {
  return request({
    url: '/api/pay2/OfflineConsume/getRefundOrderList',
    method: 'post',
    data
  })
}

/**
 * 导出订单列表
 */
export function exportOrderList(data: any) {
  return request({
    url: '/api/pay2/OfflineConsume/exportOrderList',
    method: 'post',
    data
  })
}