import instance from './instance'

const uris = {
  getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
  getUserAndMallCard: 'api/user/user/GetUserAndMallCard',
  getFocusPhotos: 'api/custom/YDYun/GetFocusPhotos',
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
  return instance(uris.getUserAndMallCard, data, false, {
    apiName: 'getUserAndMallCard',
    isSavePromise: true,
  })
}
/**
 * @description 获取轮播图片
 * @param data
 * @returns
 */
export const getFocusPhotos = data => instance(uris.getFocusPhotos, data, true, { mallIdKey: 'MallID' })
