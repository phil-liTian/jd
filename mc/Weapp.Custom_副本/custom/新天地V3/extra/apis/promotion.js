import instance from './instance'

/**
 * 优惠活动列表（含优惠/活动）
 * Promotion/GetList?_type=3
 *
 * @param {Object} data
 * @param {number} [data.Type]           1=活动 2=优惠
 * @param {number} [data.CategoryID]     分类ID，-1=全部
 * @param {number} [data.pageIndex]       页码
 * @param {number} [data.pageSize]        每页条数
 * @param {number} [data.orderField]      排序字段，默认 6
 * @param {number} [data.timeType]        时间类型，默认 0
 * @param {number} [data.dataType]       数据类型，默认 0
 * @param {number} [data.shopID]         店铺ID，默认 null
 *
 * res.d.PromotionModelList [{ ID, Name, Photo, PayBonus, PayAmount, ... }]
 */
export const getPromotionList = data =>
  instance('Promotion/GetList', data, false, {
    mallIdKey: 'MallId',
    noShowLoading: true,
    apiName: `getPromotionList_${data.CategoryID}`,
    baseUrl: getApp().globalData.ApiRootUrl_Hui,
  })

/**
 * 活动列表（同 getPromotionList，Type=1）
 * 使用与优惠相同接口，仅 Type 参数不同
 */
export const getActivityList = data =>
  instance('Promotion/GetList', data, false, {
    mallIdKey: 'MallId',
    noShowLoading: true,
    apiName: `getActivityList_${data.CategoryID}`,
    baseUrl: getApp().globalData.ApiRootUrl_Hui,
  })