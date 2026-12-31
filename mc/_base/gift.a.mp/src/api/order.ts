import request_auth from '@/utils/request_auth'
const api = '/api/gift/'
export function getOrderPageList(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GiftOrder/GetOrderPageList',
    data,
  })
}

export function recordExport(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GiftOrder/RecordExport',
    data,
  })
}

export function getLogByOrderId(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GiftOrder/GetLogByOrderId',
    data,
  })
}

export function confirmSend(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GiftOrder/ConfirmSend',
    data,
  })
}

export function updateGiftOrder(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GiftOrder/UpdateGiftOrder',
    data,
  })
}

export function updateRemarks(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GiftOrder/UpdateRemarks',
    data,
  })
}