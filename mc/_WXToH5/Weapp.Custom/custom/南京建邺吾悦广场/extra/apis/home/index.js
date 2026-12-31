import instance from '../instance'

const uris = {
  getHomeConfig: 'api/customv2/jywy/GetHomeConfig',
  getArticleList: 'api/content/article/GetList',
}

/**
 * @describe: 获取首页组件配置
 * @user: holmes
 * @date: 2021/11/8
 * @params:
 * @return:
 */

export const getHomeConfig = function(data) {
  return instance(uris.getHomeConfig, data, false, {
    isSavePromise: true,
    apiName: 'GetCustomHomeConfig',
    mallIdKey: 'mallID',
  })
}

/**
 * @describe: 瀑布流
 * @user: holmes
 * @date: 2021/11/9
 * @params:
 * @return:
 */

export const getArticleList = function(data, paramStr = '') {
  return instance(uris.getArticleList + paramStr, data, false)
}
