import request from '@/utils/request'

const api = '/api/shopping/'

/**
 * 获取商品详情
 * CMSAPIUrlConfig.ShopProduct_GetProductOneDomain = "ShopProduct/GetProductOneDomain/{0}?mallId={1}"
 */
export function getProductOneAPI(data: {
  productID: number
  mallID: number
  shopID?: number
}): Promise<unknown> {
  let url = api + `ShopProduct/GetProductOneDomain/${data.productID}?mallId=${data.mallID}`
  if (data.shopID) {
    url += `&shopID=${data.shopID}`
  }
  return request({
    url,
    method: 'get',
  })
}

/**
 * 获取商品分类选择
 * Controller: CustomerCategoryController.CustomerCategorys -> CMSAPIUrlConfig.CustomerCategory_Search = "CustomerCategory/Search"
 */
export function getCustomerControlAPI(mallID: number): Promise<unknown> {
  return request({
    url: api + `CustomerCategory/Search`,
    method: 'post',
    data: { MallID: mallID, PageSize: 10000, PageIndex: 1 },
  })
}

/**
 * 获取自提点配置
 * CMSAPIUrlConfig.StorePickUpConfig_List = "StorePickUpConfig/GetList"
 */
export function getShopPickUpAPI(data: { mallID: number; shopID: number }): Promise<unknown> {
  return request({
    url: api + 'StorePickUpConfig/GetList',
    method: 'get',
    params: data,
  })
}

/**
 * 获取餐饮分类
 * CMSAPIUrlConfig.Category_GetCategorySelect = "Category/GetCategorySelect"
 */
export function getCategorySelectAPI(data: {
  mallId: number
  shopId?: number
}): Promise<unknown> {
  return request({
    url: api + 'Category/GetCategorySelect',
    method: 'post',
    data,
  })
}

/**
 * 获取运费模板列表
 * CMSAPIUrlConfig.DeliverTemplate_Search = "DeliverTemplate/Search"
 */
export function getDeliverTemplateListAPI(data: {
  ShopId: number
  Status: number
  PageIndex: number
  PageSize: number
  MallID: number
  TierType?: number
}): Promise<unknown> {
  return request({
    url: api + 'DeliverTemplate/Search',
    method: 'post',
    data,
  })
}

/**
 * 获取商品服务标签列表
 * CMSAPIUrlConfig.Label_GetServiceLabels = "Label/GetServiceLabels"
 */
export function getLabelListAPI(mallID: number): Promise<unknown> {
  return request({
    url: api + `Label/GetServiceLabels?mallId=${mallID}`,
    method: 'get',
  })
}

/**
 * 获取商户配置信息
 * CMSAPIUrlConfig.ShopConfig_GetShopShowConfigByShopID = "ShopConfig/GetShopShowConfigByShopID"
 */
export function getShopShowConfigAPI(data: {
  mallID: number
  shopID: number
}): Promise<unknown> {
  return request({
    url: api + 'ShopConfig/GetShopShowConfigByShopID',
    method: 'get',
    params: data,
  })
}

/**
 * 选择券弹窗数据
 * Controller中使用CouponIframe组件，不需要单独API
 */
export function selectCouponIframeAPI(data: {
  mallID: number
  shopID?: number
  platformsToShow?: number
}): Promise<unknown> {
  let url = api + `CouponIframe/GetList?mallID=${data.mallID}`
  if (data.shopID) {
    url += `&shopID=${data.shopID}`
  }
  if (data.platformsToShow) {
    url += `&platformsToShow=${data.platformsToShow}`
  }
  return request({
    url,
    method: 'get',
  })
}

/**
 * 获取昂捷商品信息
 * CMSAPIUrlConfig.ShopProduct_GetRIMSProductInfo = "ShopProduct/RIMSProductInfo"
 */
export function getRIMSProductInfoAPI(data: {
  mallId: number
  code: string
}): Promise<unknown> {
  return request({
    url: api + 'ShopProduct/RIMSProductInfo',
    method: 'post',
    data,
  })
}

/**
 * 获取商户自提点配置（集团）
 * CMSAPIUrlConfig.Group_StorePickUpConfig_List = "StorePickUpConfig/GetListForGroup"
 */
export function getShopPickUpForGroupAPI(mgroupID: number): Promise<unknown> {
  return request({
    url: api + `StorePickUpConfig/GetListForGroup?groupId=${mgroupID}`,
    method: 'get',
  })
}

/**
 * 获取渠道列表
 * CMSAPIUrlConfig.PCL_ChannelList = "ProductChannel/GetListForPCL"
 */
export function getChannelListAPI(data: { MallID?: number; GroupID?: number; PageSize?: number }): Promise<unknown> {
  return request({
    url: api + 'ProductChannel/GetListForPCL',
    method: 'post',
    data,
  })
}

/**
 * 获取商场配置
 * CMSAPIUrlConfig.MallConfig_Get = "MallConfig/Get?mallID={0}"
 */
export function getMallConfigAPI(mallID: number): Promise<unknown> {
  return request({
    url: api + `MallConfig/Get?mallID=${mallID}`,
    method: 'get',
  })
}

/**
 * 获取抖音配置
 * CMSAPIUrlConfig.TiktokApplet_GetMallConfig = "TiktokAppletConfig/GetMallConfig?mallId={0}"
 */
export function getDouYinConfigAPI(mallID: number): Promise<unknown> {
  return request({
    url: api + `TiktokAppletConfig/GetMallConfig?mallId=${mallID}`,
    method: 'get',
  })
}

/**
 * 获取商品详情（PCL）
 * CMSAPIUrlConfig.PCL_ShopProduct_GetProductOneDomain = "ShopProduct/GetProductOneDomainForPCL/{0}?mallId={1}"
 */
export function getProductOneForPCLAPI(productID: number, mallID: number): Promise<unknown> {
  return request({
    url: api + `ShopProduct/GetProductOneDomainForPCL/${productID}?mallId=${mallID}`,
    method: 'get',
  })
}

/**
 * 获取商品详情（集团）
 * CMSAPIUrlConfig.Group_ShopProduct_GetProductOneDomain = "ShopProduct/GetProductOneDomainForGroup/{0}?groupId={1}"
 */
export function getProductOneForGroupAPI(productID: number, groupID: number): Promise<unknown> {
  return request({
    url: api + `ShopProduct/GetProductOneDomainForGroup/${productID}?groupId=${groupID}`,
    method: 'get',
  })
}

/**
 * 获取商品详情（抖音）
 * CMSAPIUrlConfig.DY_ShopProduct_GetProductOneDomain = "ShopProduct/GetProductOneDomainForDY/{0}?mallId={1}"
 */
export function getProductOneForDYAPI(productID: number, mallID: number): Promise<unknown> {
  return request({
    url: api + `ShopProduct/GetProductOneDomainForDY/${productID}?mallId=${mallID}`,
    method: 'get',
  })
}