import request from '@/utils/request'

/**
 * 获取首页滚动屏详情
 * CMSAPIUrlConfig.FocusPhotos_Search = "FocusPhotos/Search"
 */
export function getFocusPhotosSearchAPI(data: { MallID: number; FocusPhotosType: number }) {
  return request({
    url: '/api/shopping/FocusPhotos/Search',
    method: 'post',
    data,
  })
}

/**
 * 根据ID获取滚动屏详情
 * CMSAPIUrlConfig.FocusPhotos_ID_Get = "focusphotos/GetByID/?id={0}"
 */
export function getFocusPhotosByIdAPI(id: number, mallId: number) {
  return request({
    url: `/api/shopping/focusphotos/GetByID/${id}`,
    method: 'get',
    params: { mallId },
  })
}

/**
 * 新增滚动屏
 * CMSAPIUrlConfig.FocusPhotos_Add_Post = "focusphotos/FocusAdd"
 */
export function addFocusPhotosAPI(data: any) {
  return request({
    url: '/api/shopping/focusphotos/FocusAdd',
    method: 'post',
    data,
  })
}

/**
 * 更新滚动屏
 * CMSAPIUrlConfig.FocusPhotos_Update_Post = "focusphotos/FocusUpdate"
 */
export function updateFocusPhotosAPI(data: any) {
  return request({
    url: '/api/shopping/focusphotos/FocusUpdate',
    method: 'post',
    data,
  })
}

/**
 * 获取商品列表（用于活动选择弹窗）
 * CMSAPIUrlConfig.ProductGetList_Get = "product/GetList/?mallID={0}&shopID={1}&keyword={2}&pt={3}&ifPagging={4}&pageIndex={5}&pageSize={6}"
 */
export function getProductListAPI(params: {
  mallID: number
  shopID: number
  keyword: string
  pt: number
  ifPagging: boolean
  pageIndex: number
  pageSize: number
}) {
  const { mallID, shopID, keyword, pt, ifPagging, pageIndex, pageSize } = params
  return request({
    url: `/api/shopping/product/GetList`,
    method: 'get',
    params,
  })
}

/**
 * 获取客户分类列表
 */
export function getCustomerCategoryListAPI(data: { MallID: number }) {
  return request({
    url: '/api/shopping/CustomerCategory/SearchList',
    method: 'post',
    data,
  })
}