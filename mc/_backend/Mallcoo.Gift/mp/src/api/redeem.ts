import request_auth from '@/utils/request_auth'
const api = '/api/gift/'
export function getRedeemCodePageList(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'RedeemCode/GetRedeemCodePageList',
    data,
  })
}

export function getRedeemCodeInfo(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'RedeemCode/GetRedeemCodeInfo',
    data,
  })
}

export function updateRedeemCode(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'RedeemCode/UpdateRedeemCode',
    data,
  })
}

export function getRedeemConfig(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'RedeemCode/GetConfig',
    data,
  })
}

export function updateRedeemConfig(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'RedeemCode/UpdateConfig',
    data,
  })
}

export function getRedeemRecordPageList(data: any): Promise<unknown> {
    return request_auth({
      url: api + 'RedeemRecord/GetRedeemRecordPageList',
      data,
    })
  }
  

  export function redeemRecordExport(data: any): Promise<unknown> {
    return request_auth({
      url: api + 'RedeemRecord/RedeemRecordExport',
      data,
    })
  }