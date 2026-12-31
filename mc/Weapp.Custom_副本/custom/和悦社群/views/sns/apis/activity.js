import instance from './instance'
/* 获取活动分类 */
export const getActivityCategoryList = data =>
  instance('Promotion/GetListIndex?_type=3', data, false, {
    mallIdKey: 'MallId',
    baseUrl: getApp().globalData.ApiRootUrl_Hui,
  })
/* 获取活动列表 */
export const getActivityList = data =>
  instance('Promotion/GetList?_type=3', data, false, {
    mallIdKey: 'MallId',
    baseUrl: getApp().globalData.ApiRootUrl_Hui,
  })
