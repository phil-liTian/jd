import instance from '../../../extra/apis/instance'

const baseUrl = 'api/customv2/ParkingReserve'
/**
 * @describe: 预约配置
 * @user: holmes
 * @date: 2023/12/7
 * @params:
 * @return:
 */
export const getConfig = data => instance(`${baseUrl}/ParkingReserveConfig`, data, false, {
  noShowLoading: true,
})
/**
 * @describe: 当前订单列表
 * @user: holmes
 * @date: 2023/12/7
 * @params:
 * @return:
 */
export const getCurrentReserveOrder = data => instance(`${baseUrl}/CurrentReserveOrders`, data, true)
/**
 * @describe: 取消预约
 * @user: holmes
 * @date: 2023/12/7
 * @params:
 * @return:
 */
export const cancelOrder = data => instance(`${baseUrl}/CancelOrder`, data)
/**
 * @describe: 订单列表
 * @user: holmes
 * @date: 2023/12/7
 * @params:
 * @return:
 */
export const reserveOrderList = data => instance(`${baseUrl}/ReserveOrderList`, data)
/**
 * @describe: 预约详情
 * @user: holmes
 * @date: 2023/12/7
 * @params:
 * @return:
 */
export const reserveOrderDetail = data => instance(`${baseUrl}/ReserveOrderDetail`, data)
/**
 * @describe: 预约
 * @user: holmes
 * @date: 2023/12/8
 * @params:
 * @return:
 */
export const confirmReserve = data => instance(`${baseUrl}/ConfirmReserve`, data,true)
/**
 * @describe: 取消原因
 * @user: holmes
 * @date: 2023/12/11
 * @params:
 * @return:
 */
export const cancelReasons = data => instance(`${baseUrl}/CancelReasons`, data)
