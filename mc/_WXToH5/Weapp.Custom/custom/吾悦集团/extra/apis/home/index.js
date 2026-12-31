import instance from '../instance'

const uris = {
  getHomeConfig: 'api/customv2/jywy/GetHomeConfig',
}

/**
 * @describe: 获取首页组件配置
 * @user: holmes
 * @date: 2021/11/8
 * @params:
 * @return:
 */

export const getHomeConfig = function (data) {
  return instance(uris.getHomeConfig, data, false, {
    isSavePromise: true,
    apiName: 'GetCustomHomeConfig',
    mallIdKey: 'mallID',
  })
}
