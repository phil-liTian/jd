import request from '@/utils/request'
const api = '/api/dyshop/'

//商品列表
export function getdyProductListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'product/getProductList',
    data,
  })
}
//根据 skuid获取详情
export function getdySKUDetailsAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'product/getProduct/byid',
    data,
  })
}

//新增 sku模板
export function adddySKUAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'product/save',
    data,
  })
}
//明细列表 list 以及导出
export function getdyDetailsAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'codeInfo/getList',
    data,
  })
}
//导出抖音商品详情
export function exPortdyDetailsAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'codeInfo/exportCode',
    data,
  })
}
//抖音商家列表
export function getdyShopListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'product/get/dyAccounts',
    data,
  })
}
//更新抖音商家列表
export function updatedyShopListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'product/sync/dyProduct',
    data,
  })
}
//根据选中项目获取抖音门店id 商家id
export function getDyInfoByMallIDAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'product/getDyAccount/ByMall',
    data,
  })
}
