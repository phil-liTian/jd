import instance from '../instance'

const uris = {
  getBlackCardInfo: 'api/custom/xtd/GetBlackCardInfo',
  getCheckBlackCard: 'api/custom/xtd/CheckBlackCard',
}

/**
 * @describe: 查询黑卡配置信息
 * @user: holmes
 * @date: 2022年4月18日
 * @params:
 * @return:
 */

export const getBlackCardInfo = function(data) {
  return instance(uris.getBlackCardInfo, data)
}

/**
 * @describe: 查询黑卡升级日期
 * @user: holmes
 * @date: 2022年4月19日
 * @params:
 * @return:
 */

export const getCheckBlackCard = function() {
  return instance(uris.getCheckBlackCard)
}