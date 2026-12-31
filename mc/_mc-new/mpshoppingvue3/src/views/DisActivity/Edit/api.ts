import request from '@/utils/request'

/**
 * 获取分销活动详情
 */
export function getDisDetailAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Distribution/GetDetail',
    method: 'post',
    data,
  })
}

/**
 * 保存分销活动
 */
export function saveDisActivityAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Distribution/Save',
    method: 'post',
    data,
  })
}

/**
 * 获取分销商品列表
 */
export function getDisItemListAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Distribution/GetDItemList',
    method: 'post',
    data,
  })
}

/**
 * 获取商品列表
 */
export function getDisProductListAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Distribution/GetProductAndSpecList',
    method: 'post',
    data,
  })
}

/**
 * 获取商户列表
 */
export function getShopsAPI(mallId: number, excludeDel: boolean, includeGroup: boolean): Promise<unknown> {
  return request({
    url: `/api/shopping/MallProduct/GetShops/${mallId}?excludeDel=${excludeDel}&includeGroup=${includeGroup}`,
    method: 'get',
  })
}