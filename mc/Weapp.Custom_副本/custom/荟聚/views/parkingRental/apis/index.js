import instance from '../../../extra/apis/instance'
import {customV3BaseUrl,customV3Options} from '../../../extra/apis/apiConfig'

/**
 * @describe: https://yapi.mallcoo.cn/project/411/interface/api/cat_10877
 * @user: holmes
 * @date: 2024/12/27
 * @params:
 * @return:
 */
export const getConfig = data => instance(`${customV3BaseUrl}/HJCar/GetCarConfig`, data, false, {
  ...customV3Options,
})
export const createOrder = data => instance(`${customV3BaseUrl}/HJCar/CreateOrderV2`, data, true, {
  ...customV3Options,
})

export const reCreateOrder = data => instance(`${customV3BaseUrl}/HJCar/ReCreateOrder`, data, false, {
  ...customV3Options,
})

export const getOrderList = data => instance(`${customV3BaseUrl}/HJCar/GetOrderList`, data, false, {
  ...customV3Options,
})
export const cancelOrder = data => instance(`${customV3BaseUrl}/HJCar/CancelOrder`, data, false, {
  ...customV3Options,
})

export const refundOrder = data => instance(`${customV3BaseUrl}/HJCar/RefundOrder`, data, false, {
  ...customV3Options,
})
export const getOrderDetail = data => instance(`${customV3BaseUrl}/HJCar/GetOrderDetail`, data, false, {
  ...customV3Options,
})
export const orderRenewalFee = data => instance(`${customV3BaseUrl}/HJCar/OrderRenewalFee`, data, false, {
  ...customV3Options,
})
export const invoicing = data => instance(`${customV3BaseUrl}/HJCar/invoicing`, data, false, {
  ...customV3Options,
})

/**
 * @describe: 查询套餐配置
 * @user: liupeng
 * @date: 2025/3/21
 * @params: {
 *   Header: {
 *     RpcID: string,
 *     Token: string,
 *     TraceID: string,
 *     Version: string
 *   },
 *   MallID: number, // 商场ID
 *   ruleID: string // 套餐ID
 * }
 * @return: {
 *   bizCode: number,
 *   data: {
 *     amount: string, // 套餐金额
 *     day: number, // 单次购买时长（天）
 *     des: string, // 套餐须知
 *     ruleID: string, // 第三方规则ID
 *     title: string // 套餐名称
 *   },
 *   msg: string
 * }
 */
export const getMenuInfoConfig = data => instance(`${customV3BaseUrl}/HJCar/GetMenuInfoConfig`, data, true, {
  ...customV3Options,
})

export const checkMonthCarAuth = data => instance(`${customV3BaseUrl}/HJCar/CheckMonthCarAuth`, data, false, {
  ...customV3Options,
})

export const saveMonthCarAuth = data => instance(`${customV3BaseUrl}/HJCar/SaveMonthCarAuth`, data, false, {
  ...customV3Options,
  isSavePromise: true,
  apiName: 'HJCar_SaveMonthCarAuth',
  cache: 300,
})
