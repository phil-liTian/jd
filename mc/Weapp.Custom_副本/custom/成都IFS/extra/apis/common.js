import instance from './instance'

const uris = {
  getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
  getUserAndMallCard: 'api/custom/Common/GetUserAndMallCard',
  getModulsByName: 'api/customv3/CustomPage/getModulsByName',
}

/**
 * @describe: 通过后台配置的key获取配置 http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit?mallID=10653
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */

export const getMallExtentionConfig = function (data, config) {
  return instance(uris.getMallExtentionConfig, data, true, {}, config)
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
/**
 * @describe:
 * @user: holmes 自定义素材
 * @date: 2022/11/14
 * @return:
 * @param { Object } data
 */
export const getModulesByName =  (data) => instance(uris.getModulsByName, data, true, { mallIdKey: 'MallID' })
