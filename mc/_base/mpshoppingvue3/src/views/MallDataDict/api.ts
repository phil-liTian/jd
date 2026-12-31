import request from '@/utils/request'

/**
 * 获取商场数据字典列表
 * POST /api/shopping/MallDataDict/GetList
 * @param data - 查询参数
 * @returns Promise
 */
export function getMallDataDictListAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/MallDataDict/GetList',
    method: 'post',
    data,
  })
}

/**
 * 保存商场数据字典
 * POST /api/shopping/MallDataDict/SaveData
 * @param data - 保存参数
 * @returns Promise
 */
export function saveMallDataDictAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/MallDataDict/SaveData',
    method: 'post',
    data,
  })
}

/**
 * 更新商场数据字典状态
 * POST /api/shopping/MallDataDict/UpdateDate
 * @param data - 更新参数
 * @returns Promise
 */
export function updateMallDataDictAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/MallDataDict/UpdateDate',
    method: 'post',
    data,
  })
}