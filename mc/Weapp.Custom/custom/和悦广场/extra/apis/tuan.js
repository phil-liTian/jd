import instance from './instance'

/* 获取优惠列表 */
export const getTuanCategoryList = data =>
  instance('Tuan/List?_type=3', data, false, {
    mallIdKey: 'MallId',
    baseUrl: getApp().globalData.ApiRootUrl_Tuan,
  })
/* 查询团购 */
export const getTuanListByKeyWord = data =>
  instance('api/custom/Internal/GetTuanListByKeyWord', data, false, {
    mallIdKey: 'MallId',
  })
