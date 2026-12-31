import instance from './instance'

const uris = {
  getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
  getUserAndMallCard: 'api/custom/Common/GetUserAndMallCard',
  getUserAndMallCardNorm: 'api/user/user/GetUserAndMallCard',
  getGroupMalls: 'api/custom/XCWY/GroupMalls',
}

/**
 * @describe: 通过后台配置的key获取配置 http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit?mallID=10653
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */

export const getMallExtentionConfig = function (data) {
  return instance(uris.getMallExtentionConfig, data)
}

/**
 * @describe: 获取user信息
 * @user: holmes
 * @date: 2021/12/7
 * @params:
 * @return:
 */
export const getUserAndMallCard = function (data) {
  return instance(uris.getUserAndMallCard, data)
}
export const getUserAndMallCardNorm = function (data) {
  return instance(uris.getUserAndMallCardNorm, data)
}
export const getGroupMalls = (data) => instance(uris.getGroupMalls, data)
