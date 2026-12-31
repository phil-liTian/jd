import request from '@/utils/request'

export function getShopSummaryReportAPI(data: any) {
  return request({
    url: '/api/shopping/Report/ShopSummaryReport',
    method: 'post',
    data,
  })
}

export function getOrderDatasAPI(data: any) {
  return request({
    url: '/api/shopping/Report/OrderDatas',
    method: 'post',
    data,
  })
}
