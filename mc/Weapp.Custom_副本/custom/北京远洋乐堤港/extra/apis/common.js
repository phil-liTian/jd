import instance from './instance'

const uris = {
  getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
  getUserAndMallCard: 'api/user/user/GetUserAndMallCard',
  getCategoryList: 'api/content/Category/GetList?_type=3',
  getArticleList: 'api/content/Article/GetList?_type=3',
  getArticleDetail: 'api/content/Article/GetDetail?_type=3',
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
export const getCategoryList = function getCategoryList(data) {
  return instance(uris.getCategoryList, data)
}
export const getArticleList = function getArticleList(data) {
  return instance(uris.getArticleList, data)
}
export const getArticleDetail = function getArticleDetail(data) {
  return instance(uris.getArticleDetail, data)
}
export const getUserAndMallCard = function getUserAndMallCard(data) {
  return instance(uris.getUserAndMallCard, data, false, {
    apiName: 'getUserAndMallCard',
    isSavePromise: true,
  })
}
