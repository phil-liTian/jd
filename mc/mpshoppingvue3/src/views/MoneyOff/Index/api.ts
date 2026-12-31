import request from '@/utils/request'
import type { SearchParams, ListResponse, DeleteParams, OnlineParams, BaseResponse } from './etypes';

/**
 * POST /api/shopping/MoneyOff/GetList
 * 获取满减/满折列表
 * 对应Controller: MoneyOffController.ListView
 * CMSAPIUrlConfig.MoneyOffGetList = "MoneyOff/GetList"
 * @param params 搜索参数
 * @returns 满减活动列表响应
 */
export const MoneyOffListViewAPI = (params: SearchParams): Promise<unknown> => {
  return request({
    url: '/api/shopping/MoneyOff/GetList',
    method: 'post',
    data: params
  })
};

/**
 * POST /api/shopping/MoneyOff/Delete
 * 删除满减活动
 * 对应Controller: MoneyOffController.DoDelete
 * CMSAPIUrlConfig.MoneyOffDelete = "MoneyOff/Delete"
 * @param params 删除参数
 * @returns 操作结果响应
 */
export const MoneyOffDoDeleteAPI = (params: DeleteParams): Promise<unknown> => {
  return request({
    url: '/api/shopping/MoneyOff/Delete',
    method: 'post',
    data: params
  })
};

/**
 * POST /api/shopping/MoneyOff/Online
 * 上线满减活动
 * 对应Controller: MoneyOffController.DoOnline
 * CMSAPIUrlConfig.MoneyOffOnline = "MoneyOff/Online"
 * @param params 上线参数
 * @returns 操作结果响应
 */
export const MoneyOffDoOnlineAPI = (params: OnlineParams): Promise<unknown> => {
  return request({
    url: '/api/shopping/MoneyOff/Online',
    method: 'post',
    data: params
  })
};

/**
 * POST /api/shopping/MoneyOff/Offline
 * 下线满减活动
 * 对应Controller: MoneyOffController.DoOffline
 * CMSAPIUrlConfig.MoneyOffOffline = "MoneyOff/Offline"
 * @param params 下线参数
 * @returns 操作结果响应
 */
export const MoneyOffDoOfflineAPI = (params: OnlineParams): Promise<unknown> => {
  return request({
    url: '/api/shopping/MoneyOff/Offline',
    method: 'post',
    data: params
  })
};

/**
 * POST /api/shopping/MoneyOff/Export
 * 导出满减活动
 * 对应Controller: MoneyOffController.Export
 * CMSAPIUrlConfig.MoneyOff_Export = "MoneyOff/Export"
 * @param params 导出参数
 * @returns 操作结果响应
 */
export const MoneyOffExportAPI = (params: SearchParams): Promise<unknown> => {
  return request({
    url: `/api/shopping/MoneyOff/Export?mallID=${params.mallId}`,
    method: 'post',
    data: params
  })
};