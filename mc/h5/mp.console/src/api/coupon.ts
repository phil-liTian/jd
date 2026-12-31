import request from '@/utils/request_coupon'

/**
 * 获取字典数据
 */
export function getDictData(data: unknown): Promise<unknown> {
  return request({
    url: '/basicconfig/getenumdata',
    data,
  })
}

/**
 * 获取券数据下拉（选券控件中使用此接口）
 */
export function getCouponDataSelect(data: unknown): Promise<unknown> {
  return request({
    url: '/service/autoCompleteSuggestForCVR',
    data,
  })
}

/**
 * 获取券模板列表 - 可选择的券模板（选择券组件使用）
 */
export function getSelectCouponTmpList(data: unknown): Promise<unknown> {
  return request({
    url: '/cvRuleTemp/selCVRule/selView',
    data,
  })
}

/**
 * 获取集团下商场列表
 */
export function getMallListByGroupId(data: unknown): Promise<unknown> {
  return request({
    url: '/service/getMallListVerify',
    data,
  })
}

/**
 * 获取商场下商户列表
 */
export function getShopListByMallId(data: unknown): Promise<unknown> {
  return request({
    url: '/service/getShopList',
    data,
  })
}
