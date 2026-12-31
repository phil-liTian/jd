import instance from './instance'
import { customV3BaseUrl,customV3Options }  from './apiConfig'

const uris = {
  getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
  getUserAndMallCard: 'api/custom/Common/GetUserAndMallCard',
  getUserAndMallCard2: 'api/user/user/GetUserAndMallCard',
  getFocusPhotos: 'api/custom/YDYun/GetFocusPhotos',
  getModulsByName: `${customV3BaseUrl}/CustomPage/getModulsByName`,
  getMall: 'api/home/Mall/Get',
}

/**
 * @describe: 通过后台配置的key获取配置 http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit?mallID=10653
 * @user: holmes
 * @date: 2021/9/18
 * @params: {Object} data - 请求参数
 * @params: {string} data.ConfigKey - 配置键
 * @params: {Object} config - 配置选项
 * @params: {boolean} config.noShowLoading - 是否不显示加载状态
 * @return: {Promise} Promise<ApiRes<{ConfigValue: string}>>
 */
const getMallExtentionConfig = (data, config = {}) => {
  return instance(uris.getMallExtentionConfig, data, true, config)
}

/**
 * @describe: 获取user信息
 * @user: holmes
 * @date: 2021/12/7
 * @params: {Object} data - 请求参数
 * @params: {boolean} data.noShowLoading - 是否不显示加载状态
 * @params: {Object} config - 配置选项
 * @params: {boolean} config.noShowLoading - 是否不显示加载状态
 * @return: {Promise} Promise<ApiRes<UserAndMallCard>>
 */
const getUserAndMallCard = (data, config = {}) =>
  instance(uris.getUserAndMallCard, data, false, {
    apiName: 'getUserAndMallCard',
    isSavePromise: true,
    noShowLoading: data?.noShowLoading || config?.noShowLoading ,
    ...config,
  })

/**
 * @describe: 获取user信息 (版本2)
 * @user: holmes
 * @date: 2021/12/7
 * @params: {Object} data - 请求参数
 * @params: {boolean} data.noShowLoading - 是否不显示加载状态
 * @params: {Object} config - 配置选项
 * @params: {boolean} config.noShowLoading - 是否不显示加载状态
 * @return: {Promise} Promise<ApiRes<UserAndMallCard>>
 */
const getUserAndMallCard2 = (data, config = {}) =>
  instance(uris.getUserAndMallCard2, data, false, {
    apiName: 'getUserAndMallCard2',
    noShowLoading: data?.noShowLoading || config?.noShowLoading ,
    isSavePromise: true,
    ...config,
  })

/**
 * @describe: 获取定制功能轮播图管理
 * @user: holmes
 * @date: 2022/6/8
 * @params: {Object} data - 请求参数
 * @params: {string} data.Code - 功能代码
 * @return: {Promise} Promise<ApiRes<FocusPhotosData>>
 */
const getFocusPhotos = function (data) {
  return instance(uris.getFocusPhotos, data, true, { mallIdKey: 'MallID' })
}

/**
 * @describe: 获取自定义素材
 * @user: holmes
 * @date: 2022/11/14
 * @params: {Object} data - 请求参数
 * @params: {string} data.templateName - 模板名称
 * @params: {string} data.configNo - 配置编号
 * @params: {Object} config - 配置选项
 * @return: {Promise} Promise<ApiRes<ModulsData>>
 */
const getModulesByName = (data, config = {}) => instance(uris.getModulsByName, data, true, {
  mallIdKey: 'MallID',
  isSavePromise: true,
  apiName: `getModulesByName_${data.templateName}_${data.configNo}`,
  ...config,
})

 

const getCustomConfig = (data, config = {}) => instance(`${customV3BaseUrl}/CustomPage/getConfig`, data, true, {
  ...customV3Options,
  isSavePromise: true,
  apiName: `getConfig_${data.key}`,
  ...config,
})

/**
 * @describe: 获取商场信息
 * @params: {Object} data - 请求参数
 * @params: {Object} config - 配置选项
 * @return: {Promise} Promise<ApiRes<MallInfo>>
 */
const getMall = (data, config = {}) =>
  instance(uris.getMall, data, false, { mallIdKey: 'ID', ...config })

module.exports = {
  getMallExtentionConfig,
  getUserAndMallCard,
  getUserAndMallCard2,
  getFocusPhotos,
  getModulesByName,
  getCustomConfig,
  getMall,
}
