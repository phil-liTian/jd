import instance from './instance'

/* 获取优惠列表 */
export const getPromotionList = data =>
  instance('Promotion/GetProIndexList?_type=3', data, false, {
    mallIdKey: 'MallId',
    baseUrl: getApp().globalData.ApiRootUrl_Hui,
  })
