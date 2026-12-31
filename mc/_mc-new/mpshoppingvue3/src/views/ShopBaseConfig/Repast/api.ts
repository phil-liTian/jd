import request from '@/utils/request'
import type { RepastConfig, ShopPickUpConfig, StorePickUpConfig } from '../etypes'

/**
 * GET /api/shopping/ShopBaseConfig/GetRepastDetail
 * 获取餐饮配置详情
 */
export function ShopBaseConfigGetRepastDetailAPI(data:any): Promise<any> {
  return request({
    url: '/api/shopping/ShopBaseConfig/Get',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/ShopBaseConfig/SaveRepastConfig
 * 保存餐饮配置
 */
export function ShopBaseConfigSaveRepastAPI(data: RepastConfig): Promise<any> {
  return request({
    url: '/api/shopping/ShopBaseConfig/SaveRepastConfig',
    method: 'post',
    data
  })
}

/**
 * GET /api/shopping/StorePickUpConfig/GetList
 * 获取自提点列表
 */
export function ShopBaseConfigGetPickUpListAPI(data:any): Promise<any> {
  return request({
    url: '/api/shopping/StorePickUpConfig/GetList',
    method: 'get',
    params: data
  })
}