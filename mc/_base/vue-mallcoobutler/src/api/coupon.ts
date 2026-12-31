import request from '@/utils/request_shopping'

//获取券
export function getCouponRules(data: any): Promise<unknown> {
  return request({
    url: '/a/coupon/api/RuleInfo/GetRules',
    data,
  })
}

/**
 * 券码核销根据券码获取券数据
 */
export function batchCheckVCodeAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/CouponVerify/BatchCheckVCode`,
    data,
    withCredentials: true,
  })
}
/**
 * 券码核销根据券码获取 立即核销
 */
export function CouponBatchVerifyAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/CouponVerify/BatchVerify`,
    data,
    withCredentials: true,
  })
}
/**
 * 券码核销根据券码获取 撤销核销查询
 */
export function CouponCancelCheckAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/CouponCancel/Check`,
    data,
    withCredentials: true,
  })
}
/**
 *  撤销核销
 */
export function CouponCancelCancelVerifyAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/CouponCancel/CancelVerify`,
    data,
    withCredentials: true,
  })
}
/**
 *  获取菜单列表
 */
export function homeMenuGetMenuAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/Menu/GetMenu`,
    data,
    withCredentials: true,
  })
}
/**
 *  券发放列表
 */
export function getCouponSendRuleListDataAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/CouponSendV2/CouponRuleListDataV2`,
    data,
    withCredentials: true,
  })
}
/**
 *  券冻结
 */
export function getCouponDoFrozenStockAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/CouponSendV2/DoFrozenStock`,
    data,
    withCredentials: true,
  })
}
/**
 *  重新发券
 */
export function getCouponSendV2SendCouponAgainAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/CouponSendV2/SendCouponAgain`,
    data,
    withCredentials: true,
  })
}
/**
 *  重选选券
 */
export function getCouponSendV2DoResetFrozenStockAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/CouponSendV2/DoResetFrozenStock`,
    data,
    withCredentials: true,
  })
}
/**
 *  根据手机号/会员id 获取用户信息
 */
export function getCouponSendV2GetUserDataAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/CouponSendV2/GetUserData`,
    data,
    withCredentials: true,
  })
}

/**
 *  获取券列表
 */
export function getCouponSendV2GetCouponListAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/CouponSendV2/GetCouponList`,
    data,
    withCredentials: true,
  })
}

/**
 *  发券
 */
export function getCouponSendV2SendCouponDataAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/CouponSendV2/SendCouponData`,
    data,
    withCredentials: true,
  })
}
/**
 *  发券统计
 */
export function SendCouponStatisticsgetSendCouponStatisticsListAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/SendCouponStatistics/getSendCouponStatisticsList`,
    data,
    withCredentials: true,
  })
}
/**
 *  发券统计数量
 */
export function statisticsGetCountSendStatisticsListAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/SendCouponStatistics/getCountSendStatisticsList`,
    data,
    withCredentials: true,
  })
}
/**
 *  发券统计详情
 */
export function statisticsgetDetailSendStatisticsListAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/SendCouponStatistics/getDetailSendStatisticsList`,
    data,
    withCredentials: true,
  })
}
/**
 *  券核销统计 核销明细列表
 */
export function verifyStatisticsGetVerifyDetalListAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/VerifyStatistics/GetVerifyDetalList`,
    data,
    withCredentials: true,
  })
}
/**
 *  券核销统计 券列表
 */
export function verifyStatisticsGetVerifyStatisticsListAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/VerifyStatistics/GetVerifyStatisticsList`,
    data,
    withCredentials: true,
  })
}
/**
 *  券核销统计 撤销记录
 */
export function verifyStatisticsGetVerifyCancelListAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/VerifyStatistics/GetVerifyCancelList`,
    data,
    withCredentials: true,
  })
}
/**
 *  获取券核销详情
 */
export function verifyStatisticsGetVerifyDetailAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/VerifyStatistics/GetVerifyDetail`,
    data,
    withCredentials: true,
  })
}
/**
 *  撤销核销统计列表
 */
export function verifyStatisticsGetVerifyStatisticsAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/VerifyStatistics/GetVerifyStatistics`,
    data,
    withCredentials: true,
  })
}
/**
 *  导出核销记录
 */
export function verifyStatisticsGetVerifyDetailExportAPI(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/API/VerifyStatistics/VerifyDetailExport`,
    data,
    withCredentials: true,
  })
}
