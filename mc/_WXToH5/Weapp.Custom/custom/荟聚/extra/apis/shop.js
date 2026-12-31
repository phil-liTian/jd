import instance from './instance'
export const getShopDetail = data => instance('api/home/shop/get', data)
export const getBlockAndFloor = data => instance('api/home/shop/GetBlockAndFloor', data)
export const getList = data => instance('api/home/shop/GetList', data)
