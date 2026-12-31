import instance from './instance'

const uris = {
  getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
  getUserAndMallCard: 'api/user/user/GetUserAndMallCard',
  getArticleContentUri: 'api/content/article/getdetail?_type=3',
}

/**
 * @describe: 通过后台配置的key获取配置 http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit?mallID=10653
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */

export const getMallExtentionConfig = function(data) {
  console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', data.ConfigKey)
  return instance(uris.getMallExtentionConfig, data, false, {
    isSavePromise: true,
    apiName: data.ConfigKey,
  })
}
export const getUserAndMallCard = function(data) {
  return instance(uris.getUserAndMallCard, data, false, {
    apiName: 'getUserAndMallCard',
    isSavePromise: true,
  })
}
export const getArticleContent = function(data) {
  return instance(uris.getArticleContentUri, data, false)
}
