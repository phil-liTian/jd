import instance from './instance'

const uris = {
  getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
  getUserAndMallCardCustom: 'api/custom/Common/GetUserAndMallCard',
  getUserAndMallCard: 'api/user/user/GetUserAndMallCard',
  getFocusPhotos: 'api/custom/YDYun/GetFocusPhotos',
  getModulsByName: 'api/customv3/CustomPage/getModulsByName',
}

/**
 * @describe: 通过后台配置的key获取配置 http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit?mallID=10653
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */

export const getMallExtentionConfig = function(data) {
  return instance(uris.getMallExtentionConfig, data)
}

/**
 * @describe: 获取user信息
 * @user: holmes
 * @date: 2021/12/7
 * @params:
 * @return:
 */
export const getUserAndMallCard = function(data) {
  return instance(uris.getUserAndMallCard, data, true)
}
export const getUserAndMallCardCustom = function(data) {
  return instance(uris.getUserAndMallCardCustom, data, true)
}
/**
 * @describe: 获取定制功能轮播图管理
 * @user: holmes
 * @date: 2022/6/8
 * @params:
 * @return:
 */
export const getFocusPhotos = function(data) {
  return instance(uris.getFocusPhotos, data, true, { mallIdKey: 'MallID' })
}
/**
 * @describe:
 * @user: holmes 自定义素材
 * @date: 2022/11/14
 * @return:
 * @param { Object } data
 */
export const getModulesByName = function(data) {
  return instance(uris.getModulsByName, data, true, { mallIdKey: 'MallID' })
}
