import instance from '../instance'

const uris = {
  getVIPParkingAreaUri: 'api/custom/XTD/GetVIPParkingArea',
  reservationParkingPlace: 'api/custom/XTD/ReservationParkingPlace',
  getReservationOrder: 'api/custom/XTD/GetReservationOrder',
  cancelReservationParkingPlace: 'api/custom/XTD/CancelReservationParkingPlace',
}

/**
 * @describe: 查询预约车位
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */

export const getVIPParkingArea = function(data) {
  return instance(uris.getVIPParkingAreaUri, data)
}
/**
 * @describe: 预约
 * @user: holmes
 * @date: 2021/10/20
 * @params:
 * @return:
 */

export const reservationParkingPlace = function(data) {
  return instance(uris.reservationParkingPlace, data, false, 'Mallid')
}
/**
 * @describe: 预约记录
 * @user: holmes
 * @date: 2021/10/20
 * @params:
 * @return:
 */
export const getReservationOrder = function(data) {
  return instance(uris.getReservationOrder, data)
}

/**
 * @describe: 取消预约
 * @user: holmes
 * @date: 2021/10/20
 * @params:
 * @return:
 */

export const cancelReservationParkingPlace = function(data) {
  return instance(uris.cancelReservationParkingPlace, data)
}
