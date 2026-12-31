import instance from './instance'

export const getList = data => instance('api/home/shop/GetList', data)
export const getShopDetail = data => instance('api/home/shop/get', data)
