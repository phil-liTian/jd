import request from '@/utils/request'

const API_BASE = '/api/shopping/Product'

// 保存商品标签
export function saveProductLabelAPI(data: any) {
  return request({
    url: `${API_BASE}/SaveProductLabelActivity`,
    method: 'post',
    data,
  })
}

// 获取商品标签详情
export function getProductLabelDetailAPI(params: any) {
  return request({
    url: `${API_BASE}/GetProductLabelActivity`,
    method: 'post',
    params,
  })
}

// 获取商品列表(用于选择)
export function getProductsForSelectAPI(data: any) {
  return request({
    url: `${API_BASE}/GetProductForSelectView`,
    method: 'post',
    data,
  })
}

// 获取标签列表
export function getLabelListAPI(params: any) {
   return request({
      url: '/api/shopping/Label/GetLabelsForSelect',
      method: 'get',
      params,
    })
}

// 获取标签详情
export function getLabelDetailAPI(params: any) {
  return request({
    url: '/api/shopping/Label/GetLabelPhotos',
    method: 'get',
    params,
  })
}