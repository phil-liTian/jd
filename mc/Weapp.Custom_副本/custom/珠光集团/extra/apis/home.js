import instance from './instance'

const uris = {
  getMallConfig: 'api/home/mall/get',
  getShopDetail: 'api/home/shop/get',
  getMallLocation: 'api/custom/Mall/GetMallLocation',
}

/**
 * @describe: 商场配置
 * @user: holmes
 * @date: 2022/4/27
 * @params:
 * @return:
 */

export const getMallConfig = function getMallConfig (data) {
  return instance(uris.getMallConfig, data, false, { mallIdKey: 'ID' })
}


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
