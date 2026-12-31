import request from '@/utils/request'

const API_BASE = '/api/shopping/Express'

export function getCompanyListAPI() {
  return request({
    url: `${API_BASE}/GetCompanys`,
    method: 'get',
  })
}

export function saveCompanyAPI(data: any) {
  return request({
    url: `${API_BASE}/SaveCompany`,
    method: 'post',
    data,
  })
}
