import request from '@/utils/request'

const API_BASE = '/api/shopping/ShopProduct'

/**
 * GET /api/shopping/producttypebasic/ProductType
 * 获取商场商品品类树（参考 ProductType/Index.cshtml MyProductType 接口逻辑）
 * @param data { mallId, productTypeId }
 */
export function getProductTypeCategoryAPI(data: { mallId: number; productTypeId: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/producttypebasic/ProductType',
    method: 'get',
    params: data,
  })
}

export function getProductListAPI(data: any) {
  return request({
    url: `${API_BASE}/ProductList`,
    method: 'post',
    data,
  })
}

export function getProductAPI(id: number) {
  return request({
    url: `${API_BASE}/GetOneDomain?id=${id}`,
    method: 'get',
  })
}

export function addUpdateProductAPI(data: any) {
  return request({
    url: `${API_BASE}/AddUpdate`,
    method: 'post',
    data,
  })
}

export function preCheckProductAPI(data: any) {
  return request({
    url: `${API_BASE}/PreCheck`,
    method: 'post',
    data,
  })
}
