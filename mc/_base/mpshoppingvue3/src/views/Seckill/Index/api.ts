import request from '@/utils/request'
import type { SearchForm, Seckill, SeckillItem, SeckillSetting, DPT, Pagination } from './etypes'

/**
 * POST /api/shopping/Seckill/GetList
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
export function SeckillGetDetailAPI(id: number): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/GetDetail',
    method: 'get',
    params: { id }
  })
}

/**
 * POST /api/shopping/Seckill/Save
 * 保存秒杀活动
 */
export function SeckillSaveAPI(data: Seckill): Promise<any> {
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
export function SeckillDeleteAPI(data: { mallId: number; id: number }): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/Delete',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Seckill/ChangeRank
 * 更新排序权重
 */
export function SeckillUpdateRankAPI(data: { mallId: number; id: number; rank: number }): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/ChangeRank',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Seckill/SaveSetting
 * 保存秒杀配置
 */
export function SeckillSaveSeckillSettingAPI(data: SeckillSetting): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/SaveSetting',
    method: 'post',
    data
  })
}

/**
 * GET /api/shopping/Seckill/GetSetting
 * 获取秒杀配置
 */
export function SeckillGetSeckillSettingAPI(data:any): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/GetSetting',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Seckill/Approve
 * 审核商户秒杀活动通过
 */
export function SeckillAuditApproveAPI(data: { mallId: number; seckillId: number; shopId: number }): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/Approve',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Seckill/Reject
 * 审核商户秒杀活动驳回
 */
export function SeckillAuditRejectAPI(data: { mallId: number; seckillId: number; shopId: number; rejectReason: string }): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/Reject',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Seckill/Online
 * 上线秒杀活动
 */
export function SeckillOnlineAPI(data: { mallId: number; id: number }): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/Online',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Seckill/Offline
 * 下线秒杀活动
 */
export function SeckillOfflineAPI(data: { mallId: number; id: number }): Promise<any> {
  return request({
    url: '/api/shopping/Seckill/Offline',
    method: 'post',
    data
  })
}