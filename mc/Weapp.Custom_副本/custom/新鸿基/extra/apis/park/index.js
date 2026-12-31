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
export const getParkingReserveConfig = function (){
  return instance(uris.getParkingReserveConfig, {}, true)
}

/**
 * @description 预约
 * @param data 
 * @returns 
 */
export const confirmReserve = function (data){
  return instance(uris.confirmReserve, data, true )
}

/**
 * @description 获取订单详情
 * @param data 
 * @returns 
 */
export const getReserveOrderDetail = function (data){
  return instance(uris.getReserveOrderDetail, data)
}

/**
 * @description 获取当前订单
 * @returns
 * @param isShowLoading
 */
export const getCurrentReserveOrder = function (isShowLoading = true){
  return instance(uris.getCurrentReserveOrder, {}, true, {
    noShowLoading: !isShowLoading,
  })
}

/**
 * @description 获取订单列表
 * @param data 
 * @returns 
 */
export const getReserveOrderList = function (data){
  return instance(uris.getReserveOrderList, data, false, {
    noShowLoading:true,
  })
}

/**
 * @description 获取取消原因
 * @param data 
 * @returns 
 */
export const getCancelResons = function (){
  return instance(uris.getCancelResons, {})
}

/**
 * @description 取消预约
 * @param data 
 * @returns 
 */
export const cancelOrder = function (data){
  return instance(uris.cancelOrder, data)
}

/**
 * @description 开锁
 * @param data 
 * @returns 
 */
export const unLock = function (data){
  return instance(uris.unLock, data, true)
}


export const getBindCarInfo = data => instance('api/park/BindCar/GetBindCarInfo_min', data)
export const bindCarV3 = data => instance('api/park/BindCar/BindCarV3', data)
/**
 * @describe: https://yapi.mallcoo.cn/project/371/interface/api/54406
 * @user: holmes
 * @date: 2024/11/25
 * @params:
 * @return:
 */
export const getPlaceCount = data => instance('api/customv2/ParkingReserve/GetPlaceCount', data)
