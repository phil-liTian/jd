import instance from './instance'

const uris = {
  getSignListV2: 'Activity/GetDZSignOrderList',
}
/**
 * @describe: 获取头部组件配置
 * @user: holmes
 * @date: 2022/3/28
 * @params:
 * @return:
 */

export const getSignListV2 = function (data) {
  return instance(uris.getSignListV2, data, true, 'MallID', { baseUrl: getApp().globalData.ApiRootUrl_Hui })
}
