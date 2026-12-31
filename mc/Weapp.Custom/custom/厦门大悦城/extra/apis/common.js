import instance from './instance'

const uris = {
  getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
  getFocusPhotos: 'api/custom/YDYun/GetFocusPhotos',
  getHomePageConfig: 'api/shopping/CustomActivity/GetHomePageConfig',
}

/**
 * @describe: 通过后台配置的key获取配置 http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit?mallID=10653
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */

export const getMallExtentionConfig = function (data) {
  return instance(uris.getMallExtentionConfig, data, false ,{
    mallIdKey: 'MallId',
  })
}
/**
 * @describe: 获取录播配置
 * @user: holmes
 * @date: 2022/4/13
 * @params:
 * @return:
 */

export const getFocusPhotos = function (data) {
  return instance(uris.getFocusPhotos, data)
}
/**
 * @describe: 首页配置
 * @user: holmes
 * @date: 2022/4/18
 * @params:
 * @return:
 */

export const getHomePageConfig = function (data) {
  return instance(uris.getHomePageConfig, data)
}
