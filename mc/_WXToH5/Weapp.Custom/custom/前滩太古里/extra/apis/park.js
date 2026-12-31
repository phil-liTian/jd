import instance from './instance'
/* 无牌车入场 */
export const unlicensedCarEnter = data => instance('api/taikooli/UnlicensedCar/Enter', data)
/* 无牌车出场 */
export const unlicensedCarExit = data => instance('api/taikooli/UnlicensedCar/Exit', data, true)
/**
 * @describe: 获取用户是否需要引导开卡
 * @user: holmes
 * @date: 2023/5/17
 * @return:
 */
export const checkNoMemberParking = data => instance('api/taikooli/BI/CheckNoMemberParking', data, false, {
  mallIdKey: 'MallID',
})
export const bindPreCheck = data => instance('api/taikooli/Park/BindPreCheck', data, false, {
  mallIdKey: 'MallID',
})
export const addUserPlateNo = data => instance('api/taikooli/Park/AddUserPlateNo', data, false, {
  mallIdKey: 'MallID',
})
