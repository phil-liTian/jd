import request from '@/utils/request'

const API_BASE = '/api/shopping/ShopConfig'

export function getShopListAPI(data: any) {
  return request({
    url: `${API_BASE}/ShopListPage`,
    method: 'post',
    data,
  })
}

export function updateShopShowAPI(data: any) {
  return request({
    url: `${API_BASE}/UpdateShopShow`,
    method: 'post',
    data,
  })
}

export function exportShopListAPI(data: any) {
  return request({
    url: `${API_BASE}/ExportShopList`,
    method: 'post',
    data,
  })
}
