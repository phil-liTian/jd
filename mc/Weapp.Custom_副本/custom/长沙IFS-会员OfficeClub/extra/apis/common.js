// https://m-t.mallcoo.cn/
import instance from './instance'

const uris = {
  getArticleContentUri: 'api/content/article/getdetail?_type=3',
  getArticleListUri: 'api/content/article/GetList?_type=3',
  getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
  getUserAndMallcardSettingUri: 'api/user/user/GetUserAndMallcardSetting',
  getUserAndMallcardUri: 'api/user/user/GetUserAndMallcard',
  wxMinLoginOut: 'a/liteapp/api//User/wxMinLoginOut',
}

export const getArticleContent = function(data) {
  return instance(uris.getArticleContentUri, data, true)
}
export const getArticleList = function(data) {
  return instance(uris.getArticleListUri, data, true)
}

/**
 * @describe: 通过后台配置的key获取配置 http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit?mallID=10653
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */

export const getMallExtentionConfig = function(data) {
  return instance(uris.getMallExtentionConfig, data, false, 'MallID')
}

export const getUserAndMallcardSetting = function getUserAndMallcardSetting(data) {
  return instance(uris.getUserAndMallcardSettingUri, data, false, 'MallID')
}
export const getUserAndMallCard = function(data) {
  return instance(uris.getUserAndMallcardUri, data, false, 'MallID')
}

export const wxMinLoginOut = function(data) {
  return instance(uris.wxMinLoginOut, data)
}
