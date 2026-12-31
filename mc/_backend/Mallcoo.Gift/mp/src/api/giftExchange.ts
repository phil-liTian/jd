import request_auth from '@/utils/request_auth'
const api = '/api/gift/'
export function getExchangePageList(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GiftExchange/GetExchangePageList',
    data,
  })
}

export function getCardInfo(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GiftExchange/GetCardInfo',
    data,
  })
}

export function doExchange(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GiftExchange/DoExchange',
    data,
  })
}

export function getCouponUseStatus(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GiftExchange/GetCouponUseStatus',
    data,
  })
}

export function preCheckForExchangeGift(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GiftExchange/PreCheckForExchangeGift',
    data,
  })
}
