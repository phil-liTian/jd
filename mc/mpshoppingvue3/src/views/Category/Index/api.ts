import request from '@/utils/request'

const API_BASE = '/api/shopping/Category'

/**
 * POST /api/shopping/Category/GetList
 * 获取分类列表
 * @param data 请求参数
 * @returns 分类列表数据
 */
export function GetListAPI(data: any) {
  return request({
    url: `${API_BASE}/GetList`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Category/SaveData
 * 保存分类数据
 * @param data 分类数据
 * @returns 操作结果
 */
export function SaveDataAPI(data: any) {
  return request({
    url: `${API_BASE}/SaveData`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Category/Online
 * 启用分类
 * @param data { id: number, mallID: number, shopId: number }
 * @returns 操作结果
 */
export function OnlineAPI(data: any) {
  return request({
    url: `${API_BASE}/Online`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Category/Offline
 * 禁用分类
 * @param data { id: number, mallID: number, shopId: number }
 * @returns 操作结果
 */
export function OfflineAPI(data: any) {
  return request({
    url: `${API_BASE}/Offline`,
    method: 'post',
    data
  })
}