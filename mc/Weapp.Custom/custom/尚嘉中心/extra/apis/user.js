import instance from './instance'

const uris = {
  getUserPlateNo: 'api/customv3/ShangJia/GetUserPlateNo',
  bindPlateNo: 'api/customv3/ShangJia/BindPlateNo',
  postUser: 'api/user/user/PostUser',
}

/**
 * @describe: 获取用户绑定车牌
 * @user: holmes
 * @date: 2022/11/24
 * @return:
 * @param { string } data 字符串
 */

export const getUserPlateNo = function getUserPlateNo(data) {
  return instance(uris.getUserPlateNo, data, false, {
    mallIdKey: 'MallID',
  })
}
export const bindPlateNo = function bindPlateNo(data) {
  return instance(uris.bindPlateNo, data, true, {
    mallIdKey: 'MallID',
  })
}

/**
 * @describe: 报错用户信息
 * @user: holmes
 * @date: 2022/11/24
 * @return:
 * @param { string } data 字符串
 */
export const postUser = function postUser(data) {
  return instance(uris.postUser, data, true)
}
