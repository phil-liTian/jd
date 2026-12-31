import instance from './instance'
export const getShopDetail = data => instance('api/home/shop/get', data)
