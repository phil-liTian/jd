import instance from './instance'

const BASE_URL = 'api/customv3/Xtd3Service'

/**
 * 查询服务分类列表（带服务项）
 * 后端接口: Xtd3Service/GetCategoryList
 * 返回值 res.d.data: Array<{
 *   id, categoryName, image, isTop, topImage,
 *   items: Array<{ id, itemName, thumbnailImage, description }>
 * }>
 */
export const getCategoryList = (data = {}) =>
  instance(`${BASE_URL}/GetCategoryList`, data, false, {
    mallIdKey: 'MallID',
    noShowLoading: true,
    apiName: 'xtd3ServiceCategoryList',
  })

/**
 * 查询服务项详情
 * 后端接口: Xtd3Service/GetItemDetail
 * 入参: { itemId: number }
 * 返回值 res.d.data: { id, categoryId, categoryName, itemName, thumbnailImage, description, content }
 */
export const getItemDetail = data =>
  instance(`${BASE_URL}/GetItemDetail`, data, false, {
    mallIdKey: 'MallID',
    apiName: 'xtd3ServiceItemDetail',
  })
