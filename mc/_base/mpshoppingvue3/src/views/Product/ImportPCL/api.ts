import request from '@/utils/request'

const API_BASE = '/api/Product'

// 获取公共商品库列表
export function getPCLProductListAPI(data: any) {
  return request({
    url: `${API_BASE}/PCL_ProductList`,
    method: 'post',
    data,
  })
}