import request from '@/utils/request'

const api = '/api/shopping/PointsCash/'

// 获取积分抵现列表
export function getPointsCashList(data: any): Promise<unknown> {
  return request({
    url: api + 'GetList',
    data,
  })
}

// 活动上架
export function onlinePointsCash(data: any): Promise<unknown> {
  return request({
    url: api + 'Online',
    params: data,
  })
}

// 活动下架
export function offlinePointsCash(data: any): Promise<unknown> {
  return request({
    url: api + 'Offline',
    params: data,
  })
}

// 活动删除
export function delPointsCash(data: any): Promise<unknown> {
  return request({
    url: api + 'Del',
    params: data,
  })
}

// 导出
export function exportPointsCash(data: any): Promise<unknown> {
  return request({
    url: api + 'Export',
    data,
  })
}

// 获取商场卡等级
export function getMallCardLevel(mallId: number | string): Promise<unknown> {
  return request({
    url: `/api/shopping/mallconfig/GetCardLevel?mallId=${mallId}`,
  })
}

// 获取活动配置
export function getConfig(data: any): Promise<unknown> {
  return request({
    url: api + `GetConfig?mallId=${data.mallId}`,
    data,
  })
}

// 保存活动配置
export function saveConfig(data: any): Promise<unknown> {
  return request({
    url: api + 'SaveConfig',
    data,
  })
}