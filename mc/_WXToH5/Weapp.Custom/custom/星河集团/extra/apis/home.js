import instance from './instance'

const uris = {
  getXTDComponents: 'api/custom/xtd/GetXTDComponents',
  getMallConfig: 'api/home/mall/get',
  getHomeComponentConfigByMallID: 'api/customv3/WY/GetHomeComponentConfigByMallID',
  getHomeComponentConfigByType: 'api/customv3/WY/GetHomeComponentConfigByType',
  getShopDetail: 'api/home/shop/get',
  getMallLocation: 'api/custom/Mall/GetMallLocation',
}
/**
 * @describe: 获取头部组件配置
 * @user: holmes
 * @date: 2022/3/28
 * @params:
 * @return:
 */

export const getXTDComponents = function (data) {
  return instance(uris.getXTDComponents, data, true, {
    mallIdKey: 'MallID',
  })
}


/**
 * @describe: 商场配置
 * @user: holmes
 * @date: 2022/4/27
 * @params:
 * @return:
 */

export const getMallConfig = function getMallConfig(data) {
  return instance(uris.getMallConfig, data, false, { mallIdKey: 'ID' })
}
/**
 * @describe: 吾悦首页组件配置列表
 * @user: holmes
 * @date: 2022/5/11
 * @params:
 * @return:
 */
export const getHomeComponentConfigByMallID = data => instance(uris.getHomeComponentConfigByMallID, data, false, { mallIdKey: 'MallID' })

export const getHomeComponentConfigByType = data => instance(uris.getHomeComponentConfigByType, data, false, { mallIdKey: 'MallID' })

/**
 * @describe:
 * @user: holmes
 * @date: 2022/6/16
 * @params:
 * @return:
 */
export const getShopDetail = data => instance(uris.getShopDetail, data)
/**
 * @describe: 获取商场位置
 * @user: holmes
 * @date: 2022/6/28
 * @params:
 * @return:
 */
export const getMallLocation = data => instance(uris.getMallLocation, data)