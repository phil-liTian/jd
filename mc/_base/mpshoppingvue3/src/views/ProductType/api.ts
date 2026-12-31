import request from '@/utils/request'

/**
 * GET /api/shopping/ProductType/MyProductType
 * 获取商品品类树形数据
 * @param data 请求参数，包含 mallID
 */
export function ProductTypeMyProductTypeAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/ProductType/MyProductType',
    method: 'get',
    params: data
  })
}

/**
 * GET /api/shopping/ProductType/ProductTypeBasic
 * 获取商品品类基础数据（用于新增对话框）
 * @param data 请求参数
 */
export function ProductTypeProductTypeBasicAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/ProductType/ProductTypeBasic',
    method: 'get',
    params: data
  })
}

/**
 * POST /api/shopping/ProductType/Add
 * 新增商品品类
 * @param data 请求参数，包含 ids 和 mallId
 */
export function ProductTypeAddAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/ProductType/Add',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/ProductType/Delete
 * 删除商品品类
 * @param data 请求参数，包含 id 和 mallId
 */
export function ProductTypeDeleteAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/ProductType/Delete',
    method: 'post',
    data
  })
}