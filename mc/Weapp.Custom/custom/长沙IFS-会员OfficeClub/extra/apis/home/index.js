import instance from '../instance'

const uris = {
  getRegistorStatusUri: 'api/customv2/IFS/ApplyUserInfoResult',
  getPageDataUri: 'a/liteapp/api/lapp/gethomepage',
  getFocusPhotosUri: 'api/custom/YDYun/GetFocusPhotos',
}

/**
 * @describe: 查询当前用户是否注册office club 会员
 * @user: holmes
 * @date: 2021/10/13
 * @params:
 * @return:
 */

export const getRegistorStatus = function(data) {
  return instance(uris.getRegistorStatusUri, data, true)
}
export const getPageData = function(data) {
  return instance(uris.getPageDataUri, data)
}
export const getFocusPhotoApi = function(data) {
  return instance(uris.getFocusPhotosUri, data, false, 'MallID')
}
