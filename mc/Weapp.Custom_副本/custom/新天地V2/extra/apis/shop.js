import instance from './instance'

/* 获取商户详情 */
export const getShopDetail = data => {
  return instance('api/home/shop/get', data, false )
}
