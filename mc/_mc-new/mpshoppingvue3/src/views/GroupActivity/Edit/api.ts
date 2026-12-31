import request from '@/utils/request'

/**
 * 获取商城配置
 * GET /api/shopping/MallConfig/Get
 */
export function getMallConfigAPI(params: any): Promise<unknown> {
  return request({
    url: '/api/shopping/MallConfig/Get',
    method: 'get',
    params
  })
}

/**
 * 获取商场下商户列表
 * GET /api/shopping/MallProduct/GetShops/{mallID}?excludeDel={excludeDel}&includeGroup={includeGroup}
 */
export function getShopListAPI(mallID: number, excludeDel: boolean = true, includeGroup: boolean = true): Promise<unknown> {
  return request({
    url: `/api/shopping/MallProduct/GetShops/${mallID}?excludeDel=${excludeDel}&includeGroup=${includeGroup}`,
    method: 'get',
  })
}