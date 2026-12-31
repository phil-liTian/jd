import instance from '../instance'
const uris = {
  getPromotionList: 'api/hui/Promotion/GetList?_type=3',
  getRecommend: 'api/content/Recommend/GetRecommend',
  getCategoryListAll: 'api/hui/Promotion/GetCategoryListAll',
}

/**
 * @description 获取限时优惠列表
 * @param {*} data
 * @returns
 */
export const getPromotionList = function(data) {
  return instance(uris.getPromotionList, data, true, { mallIdKey: 'MallId' })
}
/**
 * @description 获取tab优惠列表
 * @param {*} data type 1:活动列表 2:优惠列表
 * @returns
 */
export const getCategoryListAll = function(type) {
  return instance(`${uris.getCategoryListAll}?mallID=${getApp().globalData.mallId}&type=${type}`, {}, true)
}
/**
 * @description 获取推荐位信息
 * @param {*} data
 * @returns
 */
export const getRecommend = function(data) {
  return instance(uris.getRecommend, data, true)
}
