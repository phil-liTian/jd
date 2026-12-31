import instance from './instance'

const uris = {
  getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
  getUserAndMallCard: 'api/user/user/GetUserAndMallCard',
}

/**
 * @describe: 通过后台配置的key获取配置 http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit?mallID=10653
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */

export const getMallExtentionConfig = function(data) {
  return instance(uris.getMallExtentionConfig, data)
}
export const getUserAndMallCard = function(data) {
  return instance(uris.getUserAndMallCard, data, false, {
    apiName: 'getUserAndMallCard',
  })
}
