import request from '@/utils/request'
const api = '/api/pay'

/**
 * @Author: fdb
 * @Date: 2021-11-29 19:50:51
 * @Desc: 获取隐私协议列表
 */
export function getConsumeOrderList(data: object): Promise<unknown> {
  return request({
    url: api + '/OfflineConsume/getOrderList',
    data,
  })
}

export function getConsumeRefundOrderList(data: object): Promise<unknown> {
  return request({
    url: api + '/OfflineConsume/getRefundOrderList',
    data,
  })
}
