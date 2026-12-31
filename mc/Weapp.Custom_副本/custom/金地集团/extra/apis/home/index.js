import instance from '../instance'

const uris = {
  queryClearBonus: 'api/customv2/TaikooHui/QueryClearBonus',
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
