import request from '@/utils/request'
/**
 * 操作日志接口
 * @param data
 * @returns
 */
export function getOperationLogsListAPI(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getMarketingPlanLogList',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
/**
 * 事件日志接口
 * @param data
 * @returns
 */
export function getgetMarketingEventLogListAPI(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getMarketingEventLogList',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
