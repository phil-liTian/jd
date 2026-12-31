import instance from '../instance'
const uri = {
  getList: 'Promotion/GetList',
}
/**
 * @describe:
 * @user: holmes
 * @date: 2022/5/11
 * @params: 获取活动列表
 * @return:
 */
export const getList = data => instance(uri.getList, data, false, { mallIdKey: 'MallID', baseUrl: getApp().globalData.ApiRootUrl_Hui })
