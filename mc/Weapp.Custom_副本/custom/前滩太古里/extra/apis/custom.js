import instance from './instance'

const uris = {
  getBonusGuideConfig: 'api/custom/tgl/GetBonusConfig',
  getTagsInfoByTGL: 'api/customv3/TaikooLi/GetTagsInfoByTGL',
}
/**
 * @describe: 积分扫码拍照规则
 * @user: holmes
 * @date: 2022/1/5
 * @params:
 * @return:
 */

export const getBonusGuideConfig = function (data) {
  return instance(uris.getBonusGuideConfig, data)
}
/**
 * @describe: 活动优惠积分换礼优惠核心标签
 * @user: holmes
 * @date: 2023/10/16
 * @params:
 * @return:
 */
export const getTagsInfoByTGL = function (data) {
  return instance(uris.getTagsInfoByTGL, data, false, {
    mallIdKey: 'MallID',
  })
}


