import request from '@/utils/request'

const API_BASE = '/api/shopping/CustomerCategory'

export function getCustomerCategorySearchListAPI(data: any) {
  return request({
    url: `${API_BASE}/SearchList`,
    method: 'post',
    data,
  })
}

export function getCustomerCategoryAPI(id: number, mallId: number) {
  return request({
    url: `${API_BASE}/Get/${id}?mallId=${mallId}`,
    method: 'get',
  })
}

export function addUpdateCustomerCategoryAPI(data: any) {
  return request({
    url: `${API_BASE}/AddUpdate`,
    method: 'post',
    data,
  })
}
