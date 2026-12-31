import request from '@/utils/request'
/**
 * 获取消费满赠追溯接口
 * @param data
 * @returns
 */
export function getPurchaseTraceabilityListAPI(data: any) {
  return request({
    url: '/api/ims/track/getConsumeSendResourceRecord',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
export function getECommerceResourceRecordAPI(data: any) {
  return request({
    url: '/api/ims/track/GetECommerceResourceRecord',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
/**
 * 导出消费满赠追溯接口
 * @param data
 * @returns
 */
export function exportPurchaseTraceabilityListAPI(data: any) {
  return request({
    url: '/api/ims/track/export',
    method: 'post',
    data,
  })
}
/**
 * 导出电商营销追溯接口
 * @param data
 * @returns
 */
export function exportECommerceResourceRecordAPI(data: any) {
  return request({
    url: '/api/ims/track/exportECommerceResourceRecord',
    method: 'post',
    data,
  })
}
/**
 * 全局配置中，获取查询营销计划列表
 * @param data
 * @returns
 */
export function getGlobalLimitManagementPlanListAPI(data: any) {
  return request({
    url: '/api/ims/v3/globalLimitManagement/getPlanList',
    method: 'post',
    data,
  })
}
/**
 * 获取全局推送限制列表
 * @param data
 * @returns
 */
export function getGlobalLimitManagementListAPI(data: any) {
  return request({
    url: '/api/ims/v3/globalLimitManagement/getList',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
/**
 * 保存全局推送限制接口
 * @param data
 * @returns
 */
export function saveGlobalLimitManagementAPI(data: any) {
  return request({
    url: '/api/ims/v3/globalLimitManagement/save',
    method: 'post',
    data,
  })
}
/**
 * 根据手机号/用户ID查询用户消息
 * @param data
 * @returns
 */
export function getUserInforBaseonMobileOrUIDAPI(data: any) {
  return request({
    url: '/api/ims/v3/help/getUserByKeyWords',
    method: 'post',
    data,
  })
}
/**
 * 根据营销计划ID查询营销信息
 * @param data
 * @returns
 */
export function getMarketingInforBaseonMarketingIDAPI(data: any) {
  return request({
    url: '/api/ims/v3/help/searchMarketingPlan',
    method: 'post',
    data,
  })
}
/**
 * 获取券库存预警信息
 * @param data
 * @returns
 */
export function getCouponStoreInventoryAlertAPI(params: any) {
  return request({
    url: '/api/ims/v3/management/getEarlyWarningMethod',
    method: 'get',
    params,
    extraData: { showLoading: false },
  })
}
/**
 * 保存券库存预警信息
 * @param data
 * @returns
 */
export function saveCouponStoreInventoryAlertAPI(data: any) {
  return request({
    url: '/api/ims/v3/management/saveEarlyWarningMethod',
    method: 'post',
    data,
  })
}
/**
 * 优先获取券库存预警ID
 * @param data
 * @returns
 */
export function getNextCouponWarningID() {
  return request({
    url: '/api/ims/v3/management/getNextCouponWarningID',
    method: 'get',
  })
}
/**
 * 满赠追溯时候获取券列表
 * @param data
 * @returns
 */
export function getCouponList(data: any) {
  return request({
    url: '/api/ims/track/getCoupons',
    method: 'post',
    data,
  })
}

/**
 * 营销资源补发
 * @param data
 * @returns
 */
export function marketingResourceReissue(data: any) {
  return request({
    url: '/api/ims/v3/help/marketingResourceReissue',
    method: 'post',
    data,
  })
}
/**
 * 操作日志 查看计划详情
 * @param data
 * @returns
 */
export function getMarketingPlanLogUpdateDetailed(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getMarketingPlanLogUpdateDetailed',
    data,
  })
}
/**
 * 全局推送限制操作日志
 * @param data
 * @returns
 */
export function globalLimitLogListSearch(data: any) {
  return request({
    url: '/api/ims/v3/globalLimitManagement/getLogs ',
    data,
    extraData: { showLoading: false },
  })
}
/**
 * 获取团购满赠追溯接口
 * @param data
 * @returns
 */
export function getGroupBuyResourceRecordAPI(data: any) {
  return request({
    url: '/api/ims/track/getGroupBuyResourceRecord',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
/**
 * 导出满赠追溯接口
 * @param data
 * @returns
 */
export function exportGroupBuyResourceRecordAPI(data: any) {
  return request({
    url: '/api/ims/track/exportGroupBuyResourceRecord',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
