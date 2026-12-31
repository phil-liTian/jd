import request from '@/utils/request'

const api = '/api/shopping/'

// 获取商品列表
// CMSAPIUrlConfig.MallProduct_Search = "MallProduct/Search"
export function getProductsAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'MallProduct/Search',
    method: 'post',
    data,
  })
}

// 获取待审核商品列表
// CMSAPIUrlConfig.MallProductApprove_Search = "MallProduct/SearchForApprove"
export function getProductsForApproveAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'MallProduct/SearchForApprove',
    method: 'post',
    data,
  })
}

// 获取抖音商品列表
// CMSAPIUrlConfig.DY_MallProduct_Search = "MallProduct/SearchForDY"
export function getProductsForDYAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'MallProduct/SearchForDY',
    method: 'post',
    data,
  })
}

// 获取商户列表
// CMSAPIUrlConfig.MallProduct_GetShops = "MallProduct/GetShops/{0}?excludeDel={1}&includeGroup={2}"
export function getShopsAPI(mallID: number, excludeDel: boolean = true, includeGroup: boolean = true): Promise<unknown> {
  return request({
    url: api + `MallProduct/GetShops/${mallID}?excludeDel=${excludeDel}&includeGroup=${includeGroup}`,
    method: 'get',
  })
}

// 获取商品渠道列表
// CMSAPIUrlConfig.PCL_ChannelList = "ProductChannel/GetListForPCL"
export function getChannelListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'ProductChannel/GetListForPCL',
    method: 'post',
    data,
  })
}

// 获取批量改价记录
// CMSAPIUrlConfig.Record_GetPriceScaleByMallID = "Record/GetPriceScaleByMallID?mallID={0}&channelID={1}"
export function getPriceScaleAPI(data: {
  mallID: number
  channelID: number
  scaleType: number
}): Promise<unknown> {
  return request({
    url: api + `Record/GetPriceScaleByMallID?mallID=${data.mallID}&channelID=${data.channelID}&scaleType=${data.scaleType}`,
    method: 'post',
    data: {},
  })
}

// 批量改积分抵扣比率/销售价
// CMSAPIUrlConfig.Product_BatchChangePrice = "product/BatchChangePrice"
export function batchChangePriceAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'product/BatchChangePrice',
    method: 'post',
    data,
  })
}



// 获取规格价格信息（调整售价弹窗）
// CMSAPIUrlConfig.Product_GetPubSpecInfoByProductID = "product/GetPubSpecInfoByProductID"
export function getSpecInfoByProductIDAPI(data: {
  mallID: number
  productID: number
  shopID?: number
  isMall: boolean
}): Promise<unknown> {
  return request({
    url: api + `product/GetPubSpecInfoByProductID?mallID=${data.mallID}&productID=${data.productID}`,
    method: 'get',
  })
}

// 调整售价
// CMSAPIUrlConfig.Product_AdjustPrice = "product/AdjustPrice"
export function adjustPriceAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'product/AdjustPrice',
    method: 'post',
    data,
  })
}

// 获取会员权限信息
// CMSAPIUrlConfig.Product_GetVipRights = "product/GetVipRights"
export function getVipRightsAPI(data: { MallID: number; ProductIDs: string }): Promise<unknown> {
  return request({
    url: api + `product/GetVipRights?productID=${data.ProductIDs}&mallID=${data.MallID}`,
    method: 'post',
    data,
  })
}

// 获取会员等级列表（商场会员 + 付费会员）
export function getCardLevelAPI(mallId: number): Promise<unknown> {
  return request({
    url: api + `mallconfig/GetCardLevel?mallId=${mallId}`,
    method: 'post',
  })
}

// 更新会员权限
// CMSAPIUrlConfig.Product_UpdateVipRights = "product/UpdateVipRights"
export function saveVipRightsAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'product/UpdateVipRights',
    method: 'post',
    data,
  })
}

// 获取商品分类映射（用于判断商品展示/隐藏状态）
// CMSAPIUrlConfig.Product_GetCategoryMapListByProductIDs = "product/GetCategoryMapListByProductIDs"
export function getCategoryMapListAPI(data: { MallID: number; ProductIDList: number[] }): Promise<unknown> {
  return request({
    url: api + 'product/GetCategoryMapListByProductIDs',
    method: 'post',
    data,
  })
}

// 商品显示/隐藏
// CMSAPIUrlConfig.Product_ProductDisplay = "product/ProductDisplay"
export function productDisplayAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'product/ProductDisplay',
    method: 'post',
    data,
  })
}

// 审核通过
// CMSAPIUrlConfig.MallProduct_ApproveOnSale = "MallProduct/ApproveOnSale/{0}?mallId={1}"
export function approveOnSaleAPI(id: number, mallId: number): Promise<unknown> {
  return request({
    url: api + `MallProduct/ApproveOnSale/${id}?mallId=${mallId}`,
    method: 'post',
    data: {},
  })
}

// 审核驳回
// CMSAPIUrlConfig.MallProduct_RejctOnSaleNew = "MallProduct/RejctOnSaleNew"
export function rejectOnSaleAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'MallProduct/RejctOnSaleNew',
    method: 'post',
    data,
  })
}

// 单个商品驳回
export function rejectProductAPI(data: { ProductID: number; RejectReson: string; MallID: number }): Promise<unknown> {
  return request({
    url: api + 'MallProduct/RejctOnSaleNew',
    method: 'post',
    data,
  })
}

// 批量驳回
export function batchRejectAPI(data: { ProductIDs: number[]; RejectReson: string; MallID: number; IsPass: boolean }): Promise<unknown> {
  return request({
    url: api + 'MallProduct/ProductExamineBatch',
    method: 'post',
    data,
  })
}

// 批量审核
// CMSAPIUrlConfig.MallProduct_ProductExamineBatch = "MallProduct/ProductExamineBatch"
export function productExamineAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'MallProduct/ProductExamineBatch',
    method: 'post',
    data,
  })
}

// 修改商品排序
// CMSAPIUrlConfig.MallProduct_ChangeMallRank = "MallProduct/ChangeMallRank"
export function changeMallRankAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'MallProduct/ChangeMallRank',
    method: 'post',
    data,
  })
}

// 获取驳回原因列表
export function getRejectListAPI(data: {
  MallID: number
  DictType: number
}): Promise<unknown> {
  return request({
    url: api + 'MallDataDict/GetSelectData',
    method: 'post',
    data,
  })
}

// 导出商品
// CMSAPIUrlConfig.MallProduct_Export = "MallProduct/Export"
export function exportProductAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'product/ProductExport',
    method: 'post',
    data,
  })
}

// 同步渠道商品
// CMSAPIUrlConfig.Sync3tpProduct = "MallProduct/Sync3tpProduct"
export function sync3tpProductAPI(data: { mallId: number }): Promise<unknown> {
  return request({
    url: api + 'MallProduct/Sync3tpProduct',
    method: 'post',
    data,
  })
}

// 获取第三方商品列表（昂捷）- RMIS
// CMSAPIUrlConfig.RMIS_FindRMISProductList = "MallProduct/FindRMISProductList?mallId={0}&pageNo={1}&pageSize={2}"
export function getRMISProductListAPI(mallId: number, pageNo: number, pageSize: number, name?: string, sku?: string): Promise<unknown> {
  let url = api + `MallProduct/FindRMISProductList?mallId=${mallId}&pageNo=${pageNo}&pageSize=${pageSize}`
  if (name) url += `&name=${name}`
  if (sku) url += `&sku=${sku}`
  return request({
    url,
    method: 'post',
    data: {},
  })
}

// 获取第三方商品列表（统一接口）- 用于页面展示
export function get3tpProductsAPI(data: any): Promise<unknown> {
  return request({
    url: api + `MallProduct/FindRMISProductList?mallId=${data.mallID}&pageNo=${data.PageIndex}&pageSize=${data.PageSize}`,
    method: 'post',
    data,
  })
}

// 获取第三方商品列表（昂捷）- 别名
export function getThirdSkuListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'MallProduct/FindRMISProductList',
    method: 'post',
    data,
  })
}

// 获取福禄商品列表
// CMSAPIUrlConfig.Fulu_FindProductList = "MallProduct/FindFuluProductList"
export function getFuluProductListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'MallProduct/FindFuluProductList',
    method: 'post',
    data,
  })
}

// 导入第三方商品
// CMSAPIUrlConfig.Third_ImportProducts = "MallProduct/Import3tpProducts"
export function import3tpProductAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'MallProduct/Import3tpProducts',
    method: 'post',
    data,
  })
}

// 获取商品分类树
// CMSAPIUrlConfig.CustomerCategory_Search = "CustomerCategory/Search"
export function getCategoryTreeAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'CustomerCategory/SearchList',
    method: 'post',
    data,
  })
}

// 获取商品分类选择
export function getCustomerControlAPI(mallID: number): Promise<unknown> {
  return request({
    url: api + `CustomerCategory/CustomerControl?mallID=${mallID}`,
    method: 'get',
  })
}

// 获取抖音小程序配置
// CMSAPIUrlConfig.TiktokApplet_GetOne = "TiktokAppletConfig/GetOne?mallId={0}"
export function getTiktokAppletConfigAPI(mallId: number): Promise<unknown> {
  return request({
    url: api + `TiktokAppletConfig/GetOne?mallId=${mallId}`,
    method: 'get',
  })
}

// 保存抖音配置
export function saveTiktokAppletConfigAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'TiktokAppletConfig/SaveConfig',
    method: 'post',
    data,
  })
}

// 保存抖音配置（别名）
export function saveDouYinConfigAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'TiktokAppletConfig/SaveConfig',
    method: 'post',
    data,
  })
}