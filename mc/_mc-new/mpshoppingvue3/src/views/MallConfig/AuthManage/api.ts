import request from '@/utils/request'

/**
 * 获取商场账号
 */
export function getMallAccount(data: { mallId: number }): Promise<any> {
  return request({
    url: `/api/shopping/MallConfig/GetMallAccount?mallId=${data.mallId}`,
    method: 'post',
    data,
  })
}

/**
 * 获取商场楼层
 */
export function getMallFloor(data: { mallId: number }): Promise<any> {
  return request({
    url: `/api/shopping/MallConfig/GetMallFloor?mallID=${data.mallId}`,
    method: 'post',
    data,
  })
}

/**
 * 获取账号配置列表
 */
export function getAccountList(data: any): Promise<any> {
  return request({
    url: '/api/shopping/MallConfig/GetAccountList',
    method: 'post',
    data,
  })
}

/**
 * 保存账号权限
 */
export function saveAccountAuth(data: any): Promise<any> {
  return request({
    url: '/api/shopping/MallConfig/SaveAccountAuth',
    method: 'post',
    data,
  })
}

/**
 * 启用状态变更
 */
export function normalStatusChange(data: { id: number; mallId: number }): Promise<any> {
  return request({
    url: '/api/shopping/MallConfig/AuthStatusChange',
    method: 'post',
    data: {
      ...data,
      Status: 1,
    },
  })
}

/**
 * 禁用状态变更
 */
export function freezedStatusChange(data: { id: number; mallId: number }): Promise<any> {
  return request({
    url: '/api/shopping/MallConfig/AuthStatusChange',
    method: 'post',
    data: {
      ...data,
      Status: 0,
    },
  })
}

/**
 * 删除状态变更
 */
export function deletedStatusChange(data: { id: number; mallId: number }): Promise<any> {
  return request({
    url: '/api/shopping/MallConfig/AuthStatusChange',
    method: 'post',
    data: {
      ...data,
      Status: -1,
    },
  })
}

/**
 * 账号导出
 */
export function accountAuthExport(data: any): Promise<any> {
  return request({
    url: '/api/shopping/MallConfig/AccountAuthExport',
    method: 'post',
    data,
  })
}

/**
 * 获取商场楼层商铺列表
 * GET /api/shopping/MallConfig/GetMallShopList
 * @param mallID 商场ID
 */
export function getMallShopList(mallID: number): Promise<any> {
  return request({
    url: `/api/shopping/MallConfig/GetMallShopList?mallID=${mallID}`,
    method: 'post',
  })
}