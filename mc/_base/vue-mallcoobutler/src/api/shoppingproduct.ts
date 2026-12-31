import request from '@/utils/request_shopping'

/**
 *  商品查询
 * @param data
 * @returns
 */
export function shoppingMallProductSearchAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/MallProduct/Search`,
    data,
  })
}
/**
 *  商场配置
 * @param data
 * @returns
 */
export function shoppingMallConfigGetAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/MallConfig/Get`,
    params: data,
    method: 'get',
  })
}
/**
 *  查询不同状态的商品数量
 * @param data
 * @returns
 */
export function shoppingMallProductSearchCountAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/MallProduct/SearchCount`,
    data,
  })
}
/**
 *  更改商品状态
 * @param data
 * @returns
 */
export function shoppingproductGetEntityAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/product/GetEntity`,
    params: data,
    method: 'get',
  })
}
/**
 *  更改商品状态
 * @param data
 * @returns
 */
export function shoppingproductUpdateOnSaleStatusAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/product/UpdateOnSaleStatus`,
    data,
  })
}
/**
 *  申请上架
 * @param data
 * @returns
 */
export function shoppingproductApplyOnSaleAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/product/ApplyOnSale/${data.id}?mallid=${data.mallId}`,
    data,
  })
}
/**
 *  根据mallid 获取小程序appid
 * @param data
 * @returns
 */
export function shoppingUserManagerGetMiniAppAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/UserManager/GetMiniApp`,
    data,
  })
}
/**
 *  根据获取商品的详情
 * @param data
 * @returns
 */
export function shoppingGetProductOneDomainAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/ShopProduct/GetProductOneDomain/${data.id}`,
    params: data,
    method: 'get',
  })
}
