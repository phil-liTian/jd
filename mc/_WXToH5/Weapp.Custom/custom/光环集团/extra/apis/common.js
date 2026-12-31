import instance from './instance'

const uris = {
  getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
  getFocusPhotos: 'api/custom/YDYun/GetFocusPhotos',
  getHomePageConfig: 'api/shopping/CustomActivity/GetHomePageConfig',
  getUserAndMallCard: 'api/custom/Common/GetUserAndMallCard',
  getUserAndMallCard2: 'api/user/user/GetUserAndMallCard',
  getModulsByName: 'api/customv3/CustomPage/getModulsByName',
}

/**
 * @describe: 通过后台配置的key获取配置 http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit?mallID=10653
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */

export const getMallExtentionConfig = function (data) {
  return instance(uris.getMallExtentionConfig, data)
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


/**
 * @describe:
 * @user: holmes 自定义素材
 * @date: 2022/11/14
 * @return:
 * @param { Object } data
 */
export const getModulesByName = (data) => instance(uris.getModulsByName, data, true, { mallIdKey: 'MallID', isSavePromise: true, apiName: `getModulesByName_${data.templateName}_${data.configNo}_${getApp().globalData.mallId}` })


/**
 * @describe: 获取user信息
 * @user: holmes
 * @date: 2021/12/7
 * @params:
 * @return:
 */
export const getUserAndMallCard = (data) => instance(uris.getUserAndMallCard, data, false, {
  apiName: 'getUserAndMallCard',
  isSavePromise: true,
  noShowLoading: data === null || data === void 0 ? void 0 : data.noShowLoading,
})
export const getUserAndMallCard2 = (data) => instance(uris.getUserAndMallCard2, data, false, {
  apiName: 'getUserAndMallCard2',
  isSavePromise: true,
})
