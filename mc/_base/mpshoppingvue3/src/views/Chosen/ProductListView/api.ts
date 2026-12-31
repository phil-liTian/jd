import request from '@/utils/request'

/**
 * 商品精选相关API
 * 根据ChosenController.cs中的ProductListView方法
 * 使用 CMSAPIUrlConfig.Product_ChosenSearch 接口
 */

/**
 * 获取商品列表（用于精选商品选择）
 * POST /api/shopping/Product/ChosenSearch
 * 对应Controller: ChosenController.ProductListView
 * 入参: ProductChosenSearch
 * 出参: ProductDomain
 */
export function GetProductListAPI(data: any) {
  return request({
    url: '/api/shopping/Product/ChosenSearch',
    method: 'post',
    data
  })
}

/**
 * 获取商品详情
 * POST /api/shopping/Product/GetInfoByID
 * 对应Controller: ChosenController.GetProductInfoByID
 */
export function GetProductDetailAPI(data: { productID: number; mallID: number }) {
  return request({
    url: `/api/shopping/Product/GetInfoByID?productID=${data.productID}&mallID=${data.mallID}`,
    method: 'get'
  })
}

/**
 * 获取商户列表
 * GET /api/shopping/MallProduct/GetShops
 * 对应Controller: ChosenController.ProductChosenCategoryList
 */
export function GetShopListAPI(mallID: number, isShowOnShopList: boolean = true, isEnable: boolean = true) {
  return request({
    url: `/api/shopping/MallProduct/GetShops?mallID=${mallID}&isShowOnShopList=${isShowOnShopList}&isEnable=${isEnable}`,
    method: 'get'
  })
}

/**
 * 获取商品渠道列表（公共商品库渠道）
 * POST /api/shopping/PCL/ChannelList
 * 对应Controller: ChosenController.ProductChosenCategoryList
 */
export function GetChannelListAPI(data: any) {
  return request({
    url: '/api/shopping/PCL/ChannelList',
    method: 'post',
    data
  })
}