import instance from './instance'

const uris = {
  getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
  getUserAndMallCardUri: 'api/user/user/GetUserAndMallCard',
  getMall: 'api/home/Mall/Get',
}

/**
 * @describe: 通过后台配置的key获取配置 http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit?mallID=10653
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */

export const getMallExtentionConfig = function getMallExtentionConfig (data) {
  return instance(uris.getMallExtentionConfig, data, false, 'MallID')
}

export const getUserAndMallCard = function getUserAndMallCard (data) {
  return instance(uris.getUserAndMallCardUri, data, false, 'MallID')
}
export const getUserAndMallCard2 = function getUserAndMallCard (data) {
  return instance('api/custom/common/GetUserAndMallCard', data, false, 'MallID')
}
export const getMall = function getMall (data) {
  return instance(uris.getMall, data, false, 'ID')
}

export const getModulesByName = (data, config = {}) =>
  instance('api/customv3/CustomPage/getModulsByName', data, true, {
    mallIdKey: 'MallID',
    isSavePromise: true,
    apiName: `getModulesByName_${data.templateName}_${data.configNo}`,
    ...config,
  })

