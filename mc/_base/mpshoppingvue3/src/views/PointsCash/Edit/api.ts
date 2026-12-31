import request from '@/utils/request'

const api = '/api/shopping/PointsCash/'

// 获取活动详情
export function getInfo(data: any): Promise<unknown> {
  return request({
    url: api + 'GetInfo',
    params: data,
  })
}

// 保存活动
export function saveActivity(data: any): Promise<unknown> {
  return request({
    url: api + 'Save',
    data,
  })
}

// 调整预算
export function adjustBudget(data: any): Promise<unknown> {
  return request({
    url: api + 'AdjustBudget',
    data,
  })
}

// 获取商场卡等级
export function getMallCardLevel(mallId: number | string): Promise<unknown> {
  return request({
    url: `/api/shopping/mallconfig/GetCardLevel?mallId=${mallId}`,
  })
}

// 获取商场下商户列表
export function getShopList(data: any): Promise<unknown> {
  return request({
    url: '/api/home/shop/getSimList',
    data,
  })
}