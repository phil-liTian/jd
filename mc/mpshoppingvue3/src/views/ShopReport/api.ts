import request from '@/utils/request'

// 订单状态报表（图表 + 数据列表共用）
export function getOrderStatusReportAPI(data: any) {
  return request({
    url: '/api/shopping/Report/ShopOrderStatusReport',
    method: 'post',
    data,
  })
}

// 商品销售报表（图表 + 数据列表共用）
export function getOrderProductReportAPI(data: any) {
  return request({
    url: '/api/shopping/Report/ShopProductReport',
    method: 'post',
    data,
  })
}

// 数据列表接口复用图表接口，因为后端 API 相同
export const getOrderStatusDatasAPI = getOrderStatusReportAPI
export const getOrderProductDatasAPI = getOrderProductReportAPI