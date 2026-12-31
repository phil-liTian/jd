import { ApiRes } from 'custom/南京建邺吾悦广场/@types/apiRes'
import instance from '../instance'

const uris = {
  getParkingReserveConfig: 'api/customv2/ParkingReserve/ParkingReserveConfig',
  confirmReserve: 'api/customv2/ParkingReserve/ConfirmReserve',
  getReserveOrderDetail: 'api/customv2/ParkingReserve/ReserveOrderDetail',
  getCurrentReserveOrder: 'api/customv2/ParkingReserve/CurrentReserveOrder',
  getReserveOrderList: 'api/customv2/ParkingReserve/ReserveOrderList',
  cancelOrder: 'api/customv2/ParkingReserve/CancelOrder',
  unLock: 'api/customv2/ParkingReserve/UnLock',
  getCancelResons: 'api/customv2/ParkingReserve/CancelReasons',
}

/**
 * @description 获取车场配置
 * @returns 
 */
export const getParkingReserveConfig = function():Promise<ApiRes<unknown>> {
  return instance(uris.getParkingReserveConfig, {}, true)
}

/**
 * @description 预约
 * @param data 
 * @returns 
 */
export const confirmReserve = function(data):Promise<ApiRes<unknown>> {
  return instance(uris.confirmReserve, data, false, {}, false)
}

/**
 * @description 获取订单详情
 * @param data 
 * @returns 
 */
export const getReserveOrderDetail = function(data):Promise<ApiRes<unknown>> {
  return instance(uris.getReserveOrderDetail, data)
}

/**
 * @description 获取当前订单
 * @param data 
 * @returns 
 */
export const getCurrentReserveOrder = function(isShowLoading=true):Promise<ApiRes<unknown>> {
  return instance(uris.getCurrentReserveOrder, {}, true, {}, isShowLoading)
}

/**
 * @description 获取订单列表
 * @param data 
 * @returns 
 */
export const getReserveOrderList = function(data):Promise<ApiRes<unknown>> {
  return instance(uris.getReserveOrderList, data)
}

/**
 * @description 获取取消原因
 * @param data 
 * @returns 
 */
export const getCancelResons = function():Promise<ApiRes<unknown>> {
  return instance(uris.getCancelResons, {})
}

/**
 * @description 取消预约
 * @param data 
 * @returns 
 */
export const cancelOrder = function(data):Promise<ApiRes<unknown>> {
  return instance(uris.cancelOrder, data)
}

/**
 * @description 开锁
 * @param data 
 * @returns 
 */
export const unLock = function(data):Promise<ApiRes<unknown>> {
  return instance(uris.unLock, data, true)
}
