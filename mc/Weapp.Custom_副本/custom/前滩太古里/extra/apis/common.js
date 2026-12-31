import instance from './instance'

const uris = {
  getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
  getUserAndMallCard: 'api/user/user/GetUserAndMallCard',
  getHomePage: 'a/liteapp/api/lapp/gethomepage',
  getArticleContentUri: 'api/content/article/getdetail?_type=3',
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
  return instance(uris.getMallExtentionConfig, data, true)
}
export const getUserAndMallCard = function (data) {
  return instance(uris.getUserAndMallCard, data, false, {
    apiName: 'getUserAndMallCard',
    isSavePromise: true,
  })
}
/**
 * @describe: 获取首页数据
 * @user: holmes
 * @date: 2021/11/30
 * @params:
 * @return:
 */

export const getHomePage = function (data) {
  return instance(uris.getHomePage, data)
}

export const getArticleContent = function getArticleContent (data) {
  return instance(uris.getArticleContentUri, data)
}
/**
 * @describe:
 * @user: holmes 自定义素材
 * @date: 2022/11/14
 * @return
 * @param { Object } data
 */

export const getModulesByName = (data = {}) =>
  instance(uris.getModulsByName, data, true, { mallIdKey: 'MallID', isSavePromise: true, apiName: `getModulesByName_${data.templateName}_${data.configNo}` })