import request from '@/utils/request'

// 查询产品列表-下拉列表
export function getProductBirList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/product/getBirList',
    data,
  })
}

// 分页查询维保列表
export function getMaintPageList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/maint/getPageListV2',
    data,
  })
}

// 维保状态变更
export function changeMaintStatus(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/maint/changeMaintenanceStatus',
    data,
  })
}

// 维保导出校验
export function getExportMaintListCountV2(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/maint/getExportMaintListCountV2',
    data,
  })
}

export function ForceEnable(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/maint/forceEnable',
    data,
  })
}

// 查询项目已签约产品
export function getSignList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/maint/signList',
    data,
  })
}

// 查询项目未签约产品
export function getUnSignList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/maint/unSignList',
    data,
  })
}

// 查询项目试用、赠送列表
export function getFreeList(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/maint/freeList',
    data,
  })
}

// 查询项目已签约产品使用明细
export function getSignDetail(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/maint/signDetail',
    data,
  })
}

// 查询项目试用、赠送产品使用明细
export function getFreeDetail(data: any): Promise<unknown> {
  return request({
    url: '/api/pms/maint/freeDetail',
    data,
  })
}
