import request_auth from '@/utils/request_auth'
const api = '/api/gift/'
export function getConfig(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GiftConfig/GetConfig',
    data,
  })
}

export function updateConfig(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GiftConfig/UpdateConfig',
    data,
  })
}

export function getGiftPageList(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'Gift/GetGiftPageList',
    data,
  })
}

//变更权重
export function updateGiftRank(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'Gift/UpdateGiftRank',
    data,
  })
}

//变更库存
export function updateGiftStock(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'Gift/UpdateGiftStock',
    data,
  })
}

//变更积分
export function updateGiftBonus(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'Gift/UpdateGiftBonus',
    data,
  })
}

//变更金额
export function updateGiftMoney(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'Gift/UpdateGiftMoney',
    data,
  })
}

export function updateStatus(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'Gift/UpdateStatus',
    data,
  })
}

export function getGiftInfo(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'Gift/GetGiftInfo',
    data,
  })
}

export function updateGift(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'Gift/UpdateGift',
    data,
  })
}

export function getThirdGiftList(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'Gift/GetThirdGiftList',
    data,
  })
}

export function getGiftInfoOpLogList(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'Gift/GetGiftInfoOpLogList',
    data,
  })
}

export function batchUpdateStatus(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'Gift/BatchUpdateStatus',
    data,
  })
}
