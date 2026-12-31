import instance from '../instance'

const uris = {
  queryClearBonus: 'api/customv2/TaikooHui/QueryClearBonus',
  getAdsMask: 'api/customv2/XYTGH/GetAdsMask',
}

/**
 * @describe: 太古汇： 查询待清零积分
 * @user: holmes
 * @date: 2021/10/26
 * @params:
 * @return:
 */

export const queryClearBonus = function(data) {
  return instance(uris.queryClearBonus, data, false, {
    apiName: 'queryClearBonus',
    isSavePromise: true,
  })
}
/**
 * @describe: 获取mask广告设置
 * @user: holmes
 * @date: 2021/10/26
 * @params:
 * @return:
 */

export const getAdsMask = function(data) {
  return instance(uris.getAdsMask, data, false, {
    apiName: 'getAdsMask',
    isSavePromise: true,
  })
}
