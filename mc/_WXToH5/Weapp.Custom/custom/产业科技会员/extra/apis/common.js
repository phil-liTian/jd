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

export const getMallExtentionConfig = function getMallExtentionConfig(data) {
  return instance(uris.getMallExtentionConfig, data)
}

export const getUserAndMallCard = function getUserAndMallCard(data) {
  return instance(uris.getUserAndMallCardUri, data, false, 'MallID')
}
export const getMall = function getMall(data) {
  return instance(uris.getMall, data, false, 'ID')
}
