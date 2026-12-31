import { request } from '@/utils/request'

export function getMemberCardTypeList(data) {
  return request({
    url: '/Lottery/V1/LotteryType/GetMemberCardTypeList',
    data,
  })
}

export function getStockCount(data) {
  return request({
    url: '/Lottery/V1/LotteryType/GetStockCount',
    data,
  })
}