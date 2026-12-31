import { request } from '@/utils/request'
// 机会订单列表
export function getChanceGiveOrderList(data) {
  return request({
    url: '/Lottery/V1/ChanceGiveOrder/GetChanceGiveOrderList',
    data,
  })
}

// 机会渠道列表
export function getChanceGiveOrderDetailList(data) {
  return request({
    url: '/Lottery/V1/ChanceGiveOrder/GetChanceGiveOrderDetailList',
    data,
  })
}
// 导出机会发放
export function exportChanceSendList(data) {
  return request({
    url: '/Lottery/V1/ChanceGiveOrder/ExportChanceGiveOrderList',
    data,
  })
}