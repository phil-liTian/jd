
import instance from './instance'
export const queryUserAuthStatus = data => instance('api/businesscircle/OfflineAccount/QueryUserAuthStatus', data, true )