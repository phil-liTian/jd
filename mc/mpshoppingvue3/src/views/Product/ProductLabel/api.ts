import request from '@/utils/request'

const API_BASE = '/api/shopping/Product'

// 获取商品标签列表
export function getProductLabelListAPI(data: any) {
  return request({
    url: `/api/shopping/Product/GetLabelActivities`,
    method: 'post',
    data,
  })
}

// 获取商品标签详情
export function getProductLabelDetailAPI(params: any) {
  return request({
    url: `${API_BASE}/ProductLabelDetail`,
    method: 'get',
    params,
  })
}

// 保存商品标签
export function saveProductLabelAPI(data: any) {
  return request({
    url: `${API_BASE}/ProductLabelSave`,
    method: 'post',
    data,
  })
}

// 更新商品标签状态
export function updateProductLabelStatusAPI(data: any) {
  return request({
    url: `${API_BASE}/UpdLabelActivityStatus?shopId=${data.shopId}`,
    method: 'post',
    data,
  })
}

// 删除商品标签
export function deleteProductLabelAPI(data: any) {
  return request({
    url: `${API_BASE}/ProductLabelDelete`,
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