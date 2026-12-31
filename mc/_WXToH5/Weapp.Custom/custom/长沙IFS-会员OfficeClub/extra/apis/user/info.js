import instance from '../instance'

const uris = {
  getLikeListUri: 'api/customv2/IFS/GetShoppingInterests',
  getCompanyListUri: 'api/customv2/IFS/CompanyList',
  AddressList: 'api/customv2/IFS/AddressList',
  FloorsList: 'api/customv2/IFS/Floors',
  applyUserInfoUri: 'api/customv2/IFS/ApplyUserInfo',
  updateUser: 'api/user/user/UpdateUser',
}

/**
 * @describe: 获取喜好列表
 * @user: holmes
 * @date: 2021/10/13
 * @params:
 * @return:
 */

export const getLikeList = function(data) {
  return instance(uris.getLikeListUri, data, false, 'MallId')
}
/**
 * @describe: 获取公司列表
 * @user: holmes
 * @date: 2021/10/15
 * @params:
 * @return:
 */

export const getCompanyList = function(data) {
  return instance(uris.getCompanyListUri, data, false, 'MallId')
}
export const getAddressList = function(data) {
  return instance(uris.AddressList, data, false, 'MallId')
}
export const getFloorList = function(data) {
  return instance(uris.FloorsList, data, false, 'MallId')
}
/**
 * @describe: 提交信息
 * @user: holmes
 * @date: 2021/10/15
 * @params:
 * @return:
 */

export const applyUserInfo = function(data) {
  return instance(uris.applyUserInfoUri, data, true, 'MallId')
}
/**
 * @describe: 更新头像
 * @user: holmes
 * @date: 2021/10/25
 * @params:
 * @return:
 */

export const updateUser = function(data) {
  return instance(uris.updateUser, data, true, 'MallId')
}
