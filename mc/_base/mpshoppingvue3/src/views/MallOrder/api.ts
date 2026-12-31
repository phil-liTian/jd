import request from '@/utils/request'

/**
 * POST /api/shopping/MallOrder/OrderDaybookExport
 * 导出流水单（从 MallOrderController.OrderDaybookExport 方法调用 CMSAPIUrlConfig.Order_DayBookExport）
 * @param data - 导出参数 { mallid, OrderMonth }
 * @returns Promise
 */
export function MallOrderOrderDaybookExportAPI(data: {
  mallid: number
  OrderMonth: string
}): Promise<unknown> {
  return request({
    url: `/api/shopping/Order/OrderDaybookExport?mallId=${data.mallid}`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Order/OrderSearch
 * 订单列表查询（从 MallOrderController.Orders 方法调用）
 * @param data - 查询参数
 * @returns Promise
 */
export function OrderSearchAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/OrderSearch',
    method: 'post',
    data
  })
}
/**
 * POST /api/shopping/Order/Export
 * 导出订单
 */
export function OrderExportAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/OrderExport',
    method: 'post',
    data,
    responseType: 'blob',
  })
}
/**
 * POST /api/shopping/Order/AccountStatementExport
 * 导出Excel对账单
 */
export function OrderExportAccountAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/AccountStatementExport',
    method: 'post',
    data,
    responseType: 'blob',
  })
}
