import request from '@/utils/request'
const api = '/api/pms/'

// 获取所有商场
export function getMallListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'service/getMallBriList',
    data,
  })
}
/**
 * 获取集团下商场列表
 */
export function getMallListByGroupId(data: unknown): Promise<unknown> {
  return request({
    url: '/api/home/mall/getFlxList',
    data,
  })
}

/**
 * 获取商场下商户列表
 */
export function getShopListByMallId(data: unknown): Promise<unknown> {
  return request({
    url: '/api/home/shop/getSimList',
    data,
  })
}
const sys_api = '/api/sysfunction/'

//获取系统跳转组件初始化值得data={resIDList:[186491]}
export function getSysfunctionResListApi(data: any): Promise<unknown> {
  return request({
    url: sys_api + 'GetSysfunctionResList',
    data,
  })
}

//获取系统跳转功能组件得sysfuntionid
export function updateSysfunctionResApi(data: any): Promise<unknown> {
  return request({
    url: sys_api + 'UpdateSysfunctionRes',
    data,
  })
}
/**
 * 获取商场楼层
 * GET /api/shopping/MallConfig/GetMallFloors
 * 获取商场楼层列表
 * @param data {mallID} 商场ID
 * @returns 楼层列表
 */
export function getMallFloorsAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/MallConfig/GetMallFloors',
    method: 'get',
    params: data,
  })
}

/**
 *
 * @param data 获取商场配置
 * @returns
 */

export function MallConfigGetAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/MallConfig/Get',
    method: 'get',
    params: data,
  })
}

/**
 * POST /api/shopping/Order/GetShops
 * 获取商户列表
 * @param data - 商场ID
 * @returns Promise
 */
export function OrderGetShopsAPI(data: { MallId: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/GetShops',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/OrdersForShop
 * 获取订单列表
 * @param data - 查询参数
 * @returns Promise
 */
export function OrderOrdersForShopAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/OrdersForShop',
    method: 'post',
    data,
  })
}

/**
 * GET /api/shopping/Region/GetProvinces
 * 获取省份列表
 */
export function RegionGetProvincesAPI(data:any): Promise<any> {
  return request({
    url: '/api/shopping/Region/Get',
    method: 'get',
    params:data
  })
}