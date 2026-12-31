import request from '@/utils/request'

/**
 * GET 获取拼单列表
 * Endpoint: /api/shopping/GroupOrder/GroupOrders
 * Purpose: 获取拼单列表数据
 */
export function GroupOrderGroupOrdersAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/GroupOrder/GetList',
    method: 'post',
    data
  })
}
export function GroupOrderGetListForPCLAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/GroupOrder/GetListForPCL',
    method: 'post',
    data
  })
}

/**
 * POST 导出拼单数据
 * Endpoint: /api/shopping/GroupOrder/Expor
 * Purpose: 导出拼单数据到 Excel
 */
export function GroupOrderExporAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/GroupOrder/GOrderExport',
    method: 'post',
    data,
    responseType: 'blob'
  })
}

/**
 * POST PCL导出拼单数据
 * Endpoint: /api/shopping/GroupOrder/PCLGOrderExport
 * Purpose: PCL平台导出拼单数据到 Excel
 */
export function GroupOrderPCLGOrderExportAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/GroupOrder/PCLGOrderExport',
    method: 'post',
    data,
  })
}