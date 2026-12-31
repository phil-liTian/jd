import request_auth from '@/utils/request_auth'
const api = '/api/gift/'
export function getGiftCategoryListByMallID(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GiftCategory/GetGiftCategoryListByMallID',
    data,
  })
}

export function getCategory(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GiftCategory/GetCategory',
    data,
  })
}


export function updateCategory(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GiftCategory/UpdateCategory',
    data,
  })
}

export function updateCategoryRank(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GiftCategory/UpdateCategoryRank',
    data,
  })
}

export function getCategoryPageList(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GiftCategory/GetCategoryPageList',
    data,
  })
}

export function updateCategoryStatus(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'GiftCategory/UpdateCategoryStatus',
    data,
  })
}