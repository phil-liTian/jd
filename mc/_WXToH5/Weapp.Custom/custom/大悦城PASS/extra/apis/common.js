import instance from './instance'
const uris = {
  getMallExtentionConfig: 'api/paas-custom/MallExtentionConfig/GetMallExtentionConfig',
  getUserAndMallCard: 'api/custom/Common/GetUserAndMallCard',
  getUserAndMallCard2: 'api/user/user/GetUserAndMallCard',
  getFocusPhotos: 'api/paas-custom/YDYun/GetFocusPhotos',
  getModulsByName: 'api/paas-custom/CustomPage/getModulsByName',
}
/**
 * @describe: 通过后台配置的key获取配置 http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit?mallID=10653
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */
export const getMallExtentionConfig = (data, config = {}) => {
  return instance(uris.getMallExtentionConfig, data, true, config)
}
/**
 * @describe: 获取user信息
 * @user: holmes
 * @date: 2021/12/7
 * @params:
 * @return:
 */
export const getUserAndMallCard = (data, config = {}) => instance(uris.getUserAndMallCard, data, false, Object.assign({ apiName: 'getUserAndMallCard', isSavePromise: true, noShowLoading: (data === null || data === void 0 ? void 0 : data.noShowLoading) || (config === null || config === void 0 ? void 0 : config.noShowLoading) }, config))
export const getUserAndMallCard2 = (data, config = {}) => instance(uris.getUserAndMallCard2, data, false, Object.assign({ apiName: 'getUserAndMallCard2', noShowLoading: (data === null || data === void 0 ? void 0 : data.noShowLoading) || (config === null || config === void 0 ? void 0 : config.noShowLoading), isSavePromise: true }, config))
/**
 * @describe: 获取定制功能轮播图管理
 * @user: holmes
 * @date: 2022/6/8
 * @params:
 * @return:
 */
export const getFocusPhotos = function (data) {
  return instance(uris.getFocusPhotos, data, true, { mallIdKey: 'MallID' })
}
/**
 * @describe:
 * @user: holmes 自定义素材
 * @date: 2022/11/14
 * @return:
 * @param { Object } data
 */
export const getModulesByName = (data, config = {}) => instance(uris.getModulsByName, data, true, Object.assign({ mallIdKey: 'MallID', isSavePromise: true, apiName: `getModulesByName_${data.templateName}_${data.configNo}` }, config))
