import request from '@/utils/request'

const API_BASE = '/api/Product'

// 获取SKU列表
export function getSkuListAPI(data: any) {
  return request({
    url: `${API_BASE}/SelectSkuList`,
    method: 'post',
    data,
  })
}

// 获取商户列表
export function getShopListAPI(params: any) {
  return request({
    url: '/api/Shop/GetList',
    method: 'get',
    params,
  })
}