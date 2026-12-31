import request from '@/utils/request'

/**
 * GET ProductModule/ListView
 * 获取商品模块列表
 * @param data - 请求参数
 */
export function ProductModuleListViewAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/ProductModule/ListView',
    method: 'post',
    data
  })
}