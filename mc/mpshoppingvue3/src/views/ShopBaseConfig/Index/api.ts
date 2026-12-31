import request from '@/utils/request'
import type { ShopBaseConfig, CMSUser } from './etypes'

/**
 * POST /api/shopping/ShopBaseConfig/Get
 * 获取商户基础配置详情
 */
export function ShopBaseConfigGetAPI(params: { MallID: number; ShopID: number; GroupID?: number }): Promise<any> {
  return request({
    url: '/api/shopping/ShopBaseConfig/Get',
    method: 'post',
    data: params
  })
}

/**
 * POST /api/shopping/ShopBaseConfig/AddOrUpdateShopConfig
 * 保存商户基础配置
 */
export function ShopBaseConfigAddUpdateAPI(data: ShopBaseConfig): Promise<any> {
  return request({
    url: '/api/shopping/ShopBaseConfig/AddOrUpdateShopConfig',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/ShopBaseConfig/GetForPCL
 * 获取公共商品库商户基础配置详情
 */
export function ShopBaseConfigGetPCLAPI(params: { MallID: number; ShopID: number; GroupID?: number }): Promise<any> {
  return request({
    url: '/api/shopping/ShopBaseConfig/GetForPCL',
    method: 'post',
    data: params
  })
}

/**
 * POST /api/shopping/ShopBaseConfig/AddOrUpdateShopConfigForPCL
 * 保存公共商品库商户基础配置
 */
export function ShopBaseConfigAddUpdatePCLAPI(data: ShopBaseConfig): Promise<any> {
  return request({
    url: '/api/shopping/ShopBaseConfig/AddOrUpdateShopConfigForPCL',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/ShopBaseConfig/GetForGroup
 * 获取集团商户基础配置详情
 */
export function ShopBaseConfigGetGroupAPI(params: { MallID: number; ShopID: number; GroupID?: number }): Promise<any> {
  return request({
    url: '/api/shopping/ShopBaseConfig/GetForGroup',
    method: 'post',
    data: params
  })
}

/**
 * POST /api/shopping/ShopBaseConfig/AddOrUpdateShopConfigForGroup
 * 保存集团商户基础配置
 */
export function ShopBaseConfigAddUpdateGroupAPI(data: ShopBaseConfig): Promise<any> {
  return request({
    url: '/api/shopping/ShopBaseConfig/AddOrUpdateShopConfigForGroup',
    method: 'post',
    data
  })
}

/**
 * GET /api/shopping/MallShop/GetShopAccount
 * 获取 CMS 用户列表
 */
export function ShopBaseConfigGetCMSUsersAPI(params: { mallID: number; shopID: number }): Promise<any> {
  return request({
    url: '/api/shopping/MallShop/GetShopAccount',
    method: 'get',
    params
  })
}

/**
 * GET /api/shopping/ShopConfig/GetShopShowConfigByShopID
 * 获取商户显示配置（含 IsMallShop 字段）
 */
export function GetShopShowConfigByShopIDAPI(params: { mallID: number; shopID: number }): Promise<any> {
  return request({
    url: '/api/shopping/ShopConfig/GetShopShowConfigByShopID',
    method: 'get',
    params
  })
}