import request from '@/utils/request'

const API_BASE = '/api/shopping'

// 新增/更新商品
export function addUpdateProductAPI(data: any) {
  return request({
    url: `${API_BASE}/ShopProduct/AddUpdate`,
    method: 'post',
    data,
  })
}

// 新增/更新商品(PCL)
export function addUpdateProductPCLAPI(data: any) {
  return request({
    url: `${API_BASE}/ShopProduct/AddUpdatePCL`,
    method: 'post',
    data,
  })
}

// 新增/更新抖音商品
export function addUpdateDYProductAPI(data: any) {
  return request({
    url: `${API_BASE}/ShopProduct/AddUpdateForDY`,
    method: 'post',
    data,
  })
}

// 新增/更新集团商品
export function addUpdateGroupProductAPI(data: any) {
  return request({
    url: `${API_BASE}/PCL/ShopProduct/AddUpdateGroup`,
    method: 'post',
    data,
  })
}

// 商品数据校验
export function preCheckProductAPI(data: any) {
  return request({
    url: `${API_BASE}/ShopProduct/PreCheck`,
    method: 'post',
    data,
  })
}

// 获取渠道列表
export function getChannelListAPI(params: any) {
  return request({
    url: `${API_BASE}/ProductChannel/GetList`,
    method: 'post',
    params,
    data: params,
  })
}
// 获取渠道列表pcl
export function getChannelListForPCLAPI(params: any) {
  return request({
    url: `${API_BASE}/ProductChannel/GetListForPCL`,
    method: 'post',
    params,
  })
}

// 获取商品分类
export function getCategoryListAPI(params: any) {
  return request({
    url: `${API_BASE}/CustomerCategory/SearchList`,
    method: 'post',
    params,
    data: params,
  })
}

// 获取标签列表
export function getLabelListAPI(params: any) {
  return request({
    url: `${API_BASE}/Label/GetServiceLabels`,
    method: 'get',
    params,
  })
}

// 获取集团标签列表
export function getLabelListForGroupAPI(params: any) {
  return request({
    url: `${API_BASE}/Label/GetServiceLabelsForGroup`,
    method: 'get',
    params,
  })
}

// 获取自提点列表
export function getPickUpListAPI(params: any) {
  return request({
    url: `${API_BASE}/StorePickUpConfig/GetList`,
    method: 'get',
    params,
  })
}
// 获取物流模板
export function getDeliverTemplateListAPI(params: any) {
  return request({
    url: `${API_BASE}/DeliverTemplate/Search`,
    method: 'post',
    params,
    data: params,
  })
}
// 获取抖音配置
export function getTiktokAppletConfigGetMallConfigAPI(params: any) {
  return request({
    url: `${API_BASE}/TiktokAppletConfig/GetMallConfig`,
    method: 'get',
    params,
  })
}

// 获取商品详情
export function getProductDetailAPI(params:any) {
  const url =   `/api/shopping/ShopProduct/GetProductOneDomain`
  return request({
    url,
    method: 'get',
    params,
  })
}
// 获取商品详情

export function getProductDetailForPCLAPI(params:any) {
  const url =   `/api/shopping/ShopProduct/GetProductOneDomainForPCL`
  return request({
    url,
    method: 'get',
    params,
  })
}
// 获取商品详情

export function getProductDetailForDouYinAPI(params:any) {
  const url =   `/api/shopping/ShopProduct/GetProductOneDomainForDY`
  return request({
    url,
    method: 'get',
    params,
  })
}

export function getCategorySelectAPI(data: { MallID: number; ShopID: number }) {
  return request({
    url: `${API_BASE}/Category/GetCategorySelect`,
    method: 'post',
    data,
  })
}

// 获取商户配置
export function getShopConfigGetShopShowConfigByShopIDAPI(params:any) {
  const url =   `/api/shopping/ShopConfig/GetShopShowConfigByShopID`
  return request({
    url,
    method: 'get',
    params,
  })
}

// 获取商户基础配置（含 IsProductInfoConfirm）
export function getShopBaseConfigAPI(params: any) {
  return request({
    url: `${API_BASE}/ShopBaseConfig/Get`,
    method: 'post',
    data: params,
  })
}

// 获取公共商品库商户基础配置（含 IsProductInfoConfirm）
export function getShopBaseConfigForPCLAPI(params: any) {
  return request({
    url: `${API_BASE}/ShopBaseConfig/GetForPCL`,
    method: 'post',
    data: params,
  })
}

// 获取集团商户基础配置（含 IsProductInfoConfirm）
export function getShopBaseConfigForGroupAPI(params: any) {
  return request({
    url: `${API_BASE}/ShopBaseConfig/GetForGroup`,
    method: 'post',
    data: params,
  })
}

// 获取山高权益包列表
export function getShanGaoEquityPackagesAPI(params: { mallID: number }) {
  return request({
    url: `${API_BASE}/ShopProduct/GetShanGaoEquityPackages`,
    method: 'get',
    params,
  })
}

// 获取山高权益包详情
export function getShanGaoEquityPackageDetailAPI(params: { equityPackageId: string; mallID: number }) {
  return request({
    url: `${API_BASE}/ShopProduct/GetShanGaoEquityPackageDetail`,
    method: 'get',
    params,
  })
}
