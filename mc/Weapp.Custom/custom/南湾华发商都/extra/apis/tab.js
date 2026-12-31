import instance from './instance'

export const getActivityList = data =>
  instance('Promotion/GetList?_type=3', data, false, { mallIdKey: 'MallId', baseUrl: getApp().globalData.ApiRootUrl_Hui })

export const getPromotionList = data =>
  instance('Promotion/GetList?_type=3', data, false, { mallIdKey: 'MallId', baseUrl: getApp().globalData.ApiRootUrl_Hui })

export const getTuanCategoryList = data =>
  instance('Tuan/List?_type=3', data, false, { mallIdKey: 'MallId', baseUrl: getApp().globalData.ApiRootUrl_Tuan })

export const getGiftInfoList = data =>
  instance('api/gift/giftmanager/GetGiftInfoList', data, false, { mallIdKey: 'mid' })

export const getProductList = ({ categoryId = -1, typeId = 1, pi = 1, ps = 6, pNameLike = '' } = {}) => {
  const mallId = getApp().globalData.mallId
  const qs = `_mid=${mallId}&categoryId=${categoryId}&typeId=${typeId}&pi=${pi}&ps=${ps}&pNameLike=${encodeURIComponent(pNameLike)}`
  return instance(`api/shopping/Product/GetProductList?${qs}`, {}, false, {})
}
