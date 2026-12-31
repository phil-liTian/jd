import request from '@/utils/request'
const api = '/api/pms/'

// 获取所有项目
export function getMallListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'service/getMallBriList',
    data,
  })
}
/**
 * 获取集团下项目列表
 */
export function getMallListByGroupId(data: unknown): Promise<unknown> {
  return request({
    url: '/api/home/mall/getFlxList',
    data,
  })
}

/**
 * 获取项目下商户列表
 */
export function getShopListByMallId(data: unknown): Promise<unknown> {
  return request({
    url: '/api/home/shop/getSimList',
    data,
  })
}
