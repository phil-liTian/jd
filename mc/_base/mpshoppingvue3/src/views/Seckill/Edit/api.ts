import request from '@/utils/request'
import type { SearchForm, Seckill, SeckillItem, SeckillSetting, DPT, Pagination } from './etypes'

/**
 * GET /api/shopping/Seckill/GetList
 * 获取秒杀活动列表
 */
export function SeckillGetListAPI(data: SearchForm): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/GetList',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Seckill/Export
 * 导出秒杀活动 Excel
 */
export function SeckillExportAPI(data: SearchForm): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/Export',
    method: 'post',
    data
  })
}

/**
 * GET /api/shopping/Seckill/GetDetail
 * 获取秒杀活动详情
 */
export function SeckillGetDetailAPI(data: { MallID: number; ID: number; ShopID?: number }): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/GetDetail',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Seckill/Save
 * 保存秒杀活动
 */
export function SeckillSaveAPI(data: any): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/Save',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Seckill/Delete
 * 删除秒杀活动
 */
export function SeckillDeleteAPI(id: number): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/Delete',
    method: 'post',
    data: { id }
  })
}

/**
 * POST /api/shopping/Seckill/UpdateRank
 * 更新排序权重
 */
export function SeckillUpdateRankAPI(id: number, rank: number): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/UpdateRank',
    method: 'post',
    data: { id, rank }
  })
}

/**
 * POST /api/shopping/Seckill/UpdateSeckillPrice
 * 更新秒杀价
 */
export function SeckillUpdateSeckillPriceAPI(specID: number, seckillPrice: number): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/UpdateSeckillPrice',
    method: 'post',
    data: { specID, seckillPrice }
  })
}

/**
 * POST /api/shopping/Seckill/UpdateSeckillStock
 * 更新秒杀库存
 */
export function SeckillUpdateSeckillStockAPI(specID: number, seckillStock: number): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/UpdateSeckillStock',
    method: 'post',
    data: { specID, seckillStock }
  })
}

/**
 * POST /api/shopping/Seckill/DeleteItem
 * 删除秒杀商品
 */
export function SeckillDeleteItemAPI(specID: number): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/DeleteItem',
    method: 'post',
    data: { specID }
  })
}

/**
 * POST /api/shopping/Seckill/UpdateSeckillPriceAndPoints
 * 更新秒杀价和积分
 */
export function SeckillUpdateSeckillPriceAndPointsAPI(data: { specID: number; price: number; points: number }): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/UpdateSeckillPriceAndPoints',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Seckill/GetSeckillSelectProduct
 * 获取秒杀选择商品列表
 */
export function SeckillGetSelectProductAPI(data: {
  MallID: number
  ShopID?: number
  Keyword?: string
  STime?: string
  ETime?: string
  PageIndex?: number
  PageSize?: number
}): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/GetSeckillSelectProduct',
    method: 'post',
    data
  })
}

/**
 * GET /api/shopping/Seckill/GetSeckillSetting
 * 获取秒杀配置
 */
export function SeckillGetSeckillSettingAPI(): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/GetSeckillSetting',
    method: 'get'
  })
}

/**
 * POST /api/shopping/Seckill/SaveSeckillSetting
 * 保存秒杀配置
 */
export function SeckillSaveSeckillSettingAPI(data: SeckillSetting): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/SaveSeckillSetting',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Seckill/Audit
 * 审核商户秒杀活动
 */
export function SeckillAuditAPI(id: number, status: number, rejectReason?: string): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/Audit',
    method: 'post',
    data: { id, status, rejectReason }
  })
}

/**
 * POST /api/shopping/Seckill/Online
 * 上线秒杀活动
 */
export function SeckillOnlineAPI(id: number): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/Online',
    method: 'post',
    data: { id }
  })
}

/**
 * POST /api/shopping/Seckill/Offline
 * 下线秒杀活动
 */
export function SeckillOfflineAPI(id: number): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/Offline',
    method: 'post',
    data: { id }
  })
}