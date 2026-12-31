import request from '@/utils/request'
import type { RefundForm, OrderProduct } from './etypes'

/**
 * 根据订单号获取订单商品信息
 */
export function getOrderProduct(orderNo: string): Promise<unknown> {
  return request({
    url: `/api/shopping/ReturnOrder/GetOrderProduct?orderNo=${orderNo}`,
    method: 'post',
    data: { orderNo },
  })
}

/**
 * 手动退款
 */
export function refundByHand(data: RefundForm): Promise<unknown> {
  return request({
    url: '/api/shopping/ReturnOrder/RefundByHand',
    method: 'post',
    data,
  })
}

/**
 * 退运费
 */
export function refundPostFee(data: RefundForm): Promise<unknown> {
  return request({
    url: '/api/shopping/ReturnOrder/RefundPostFee',
    method: 'post',
    data,
  })
}