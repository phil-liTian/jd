import request from '@/utils/request'
import type { SearchForm, FormData, ShopAddress, Region } from './etypes'

/**
 * GET /api/shopping/ShopAddress/Search
 * 获取商户地址列表
 */
export function ShopAddressGetListAPI(data: SearchForm): Promise<any> {
  return request({
    url: '/api/shopping/ShopAddress/Search',
    method: 'post',
    data
  })
}

/**
 * GET /api/shopping/ShopAddress/GetDetail
 * 获取商户地址详情
 */
export function ShopAddressGetDetailAPI(data:any): Promise<any> {
  return request({
    url: `/api/shopping/ShopAddress/Get`,
    method: 'get',
    params: data
  })
}

/**
 * POST /api/shopping/ShopAddress/Edit
 * 保存商户地址（新增或编辑）
 */
export function ShopAddressEditAPI(data: FormData): Promise<any> {
  return request({
    url: '/api/shopping/ShopAddress/Save',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/ShopAddress/Delete
 * 删除商户地址
 */
export function ShopAddressDeleteAPI(id: number): Promise<any> {
  return request({
    url: '/api/shopping/ShopAddress/Delete',
    method: 'post',
    data: { id }
  })
}



// /**
//  * GET /api/shopping/Region/GetCities
//  * 获取城市列表
//  */
// export function RegionGetCitiesAPI(provinceId: number): Promise<any> {
//   return request({
//     url: '/api/shopping/Region/GetCities',
//     method: 'get',
//     params: { provinceId }
//   })
// }

// /**
//  * GET /api/shopping/Region/GetDistricts
//  * 获取区县列表
//  */
// export function RegionGetDistrictsAPI(cityId: number): Promise<any> {
//   return request({
//     url: '/api/shopping/Region/GetDistricts',
//     method: 'get',
//     params: { cityId }
//   })
// }

// /**
//  * GET /api/shopping/Region/GetTowns
//  * 获取乡镇列表
//  */
// export function RegionGetTownsAPI(districtId: number): Promise<any> {
//   return request({
//     url: '/api/shopping/Region/GetTowns',
//     method: 'get',
//     params: { districtId }
//   })
// }