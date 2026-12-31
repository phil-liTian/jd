import request from '@/utils/request'

// 商品精选分类相关API
const API_BASE = '/api/shopping'

/**
 * 获取分类列表
 * CMSAPIUrlConfig.ProductChosenCategory_Get = "productchosencategory/GetCategoryTree/?mallid={0}"
 */
export function GetCategoryListAPI(mallID: number) {
  return request({
    url: `${API_BASE}/productchosencategory/GetCategoryTree/`,
    method: 'get',
    params: { mallid: mallID }
  })
}

/**
 * PCL - 获取分类列表
 * CMSAPIUrlConfig.PCL_ProductChosenCategory_Get = "productchosencategory/GetCategoryTreeForPCL/?mallid={0}"
 */
export function GetCategoryListPCLAPI(mallID: number) {
  return request({
    url: `${API_BASE}/productchosencategory/GetCategoryTreeForPCL/`,
    method: 'get',
    params: { mallid: mallID }
  })
}

/**
 * 获取商品列表
 * CMSAPIUrlConfig.ProductChosen_Get = "productchosen/GetChildren/?mallid={0}"
 */
export function GetProductListAPI(mallID: number) {
  return request({
    url: `${API_BASE}/productchosen/GetChildren/`,
    method: 'get',
    params: { mallid: mallID }
  })
}

/**
 * PCL - 获取商品列表
 * CMSAPIUrlConfig.PCL_ProductChosen_Get = "productchosen/GetChildrenForPCL/?mallid={0}"
 */
export function GetProductListPCLAPI(mallID: number) {
  return request({
    url: `${API_BASE}/productchosen/GetChildrenForPCL/`,
    method: 'get',
    params: { mallid: mallID }
  })
}

/**
 * 获取分类详情
 * CMSAPIUrlConfig.ProductChosenCategory_Get_ID = "productchosencategory/Get/?id={0}"
 * Controller: string.Format(CMSAPIUrlConfig.ProductChosenCategory_Get_ID, id) + "&mallId=" + MallID
 */
export function GetCategoryAPI(data: { id: number; mallId: number }) {
  return request({
    url: `${API_BASE}/productchosencategory/Get/`,
    method: 'get',
    params: data
  })
}

/**
 * PCL - 获取分类详情
 * CMSAPIUrlConfig.PCL_ProductChosenCategory_Get_ID = "productchosencategory/GetForPCL/?id={0}"
 */
export function GetCategoryPCLAPI(id: number) {
  return request({
    url: `${API_BASE}/productchosencategory/GetForPCL/`,
    method: 'get',
    params: { id }
  })
}

/**
 * 新增分类
 * CMSAPIUrlConfig.ProductChosenCategory_Post = "productchosencategory/CategoryAdd"
 * Controller在新增时调用此API
 */
export function AddCategoryAPI(data: any) {
  return request({
    url: `${API_BASE}/productchosencategory/CategoryAdd`,
    method: 'post',
    data
  })
}

/**
 * PCL - 新增分类
 * CMSAPIUrlConfig.PCL_ProductChosenCategory_Post = "productchosencategory/CategoryAddForPCL"
 */
export function AddCategoryPCLAPI(data: any) {
  return request({
    url: `${API_BASE}/productchosencategory/CategoryAddForPCL`,
    method: 'post',
    data
  })
}

/**
 * 更新分类
 * CMSAPIUrlConfig.ProductChosenCategory_Update = "productchosencategory/CategoryUpdate"
 * Controller在编辑时调用此API
 */
export function UpdateCategoryAPI(data: any) {
  return request({
    url: `${API_BASE}/productchosencategory/CategoryUpdate`,
    method: 'post',
    data
  })
}

/**
 * PCL - 更新分类
 * CMSAPIUrlConfig.PCL_ProductChosenCategory_Update = "productchosencategory/CategoryUpdateForPCL"
 */
export function UpdateCategoryPCLAPI(data: any) {
  return request({
    url: `${API_BASE}/productchosencategory/CategoryUpdateForPCL`,
    method: 'post',
    data
  })
}

/**
 * 删除分类
 * CMSAPIUrlConfig.ProductChosenCategory_Del = "productchosencategory/CategoryDel"
 * Controller调用: CMSAPIClient._client.Post<Result<bool>>(CMSAPIUrlConfig.ProductChosenCategory_Del, new Dictionary<string, string>(), dic)
 * dic包含: id, mallId
 */
export function DeleteCategoryAPI(data: { id: number; mallId: number }) {
  return request({
    url: `${API_BASE}/productchosencategory/CategoryDel`,
    method: 'post',
    params: data
  })
}

/**
 * PCL - 删除分类
 * CMSAPIUrlConfig.PCL_ProductChosenCategory_Del = "productchosencategory/CategoryDelForPCL"
 */
export function DeleteCategoryPCLAPI(id: number) {
  return request({
    url: `${API_BASE}/productchosencategory/CategoryDelForPCL`,
    method: 'post',
    params: { id }
  })
}

/**
 * 分类排序（上移/下移）
 * CMSAPIUrlConfig.ProductChosenCategory_ChangeSort = "productchosencategory/ChangeCategorySort"
 * 入参: ChangeItemSortModel { SourceID, TargetID, MallID }
 */
export function ChangeCategorySortAPI(data: { SourceID: number; TargetID: number; MallID: number }) {
  return request({
    url: `${API_BASE}/productchosencategory/ChangeCategorySort`,
    method: 'post',
    data
  })
}

/**
 * PCL - 分类排序
 * CMSAPIUrlConfig.PCL_ProductChosenCategory_ChangeSort = "productchosencategory/ChangeCategorySortForPCL"
 */
export function ChangeCategorySortPCLAPI(data: { SourceID: number; TargetID: number; MallID: number }) {
  return request({
    url: `${API_BASE}/productchosencategory/ChangeCategorySortForPCL`,
    method: 'post',
    data
  })
}

/**
 * 获取商品详情
 * CMSAPIUrlConfig.ProductChosen_Get_ID = "productchosen/GetEntity/?id={0}"
 * Controller调用: string.Format(CMSAPIUrlConfig.ProductChosen_Get_ID, id) + "&mallId=" + MallID
 */
export function GetProductAPI(data: { id: number; mallId: number }) {
  return request({
    url: `${API_BASE}/productchosen/GetEntity/`,
    method: 'get',
    params: data
  })
}

/**
 * PCL - 获取商品详情
 * CMSAPIUrlConfig.PCL_ProductChosen_Get_ID = "productchosen/GetEntityForPCL/?id={0}"
 */
export function GetProductPCLAPI(id: number) {
  return request({
    url: `${API_BASE}/productchosen/GetEntityForPCL/`,
    method: 'get',
    params: { id }
  })
}

/**
 * 新增商品
 * CMSAPIUrlConfig.ProductChosen_Post = "productchosen/AddEntity"
 * Controller批量新增时调用ProductChosen_AddBatch
 */
export function AddProductAPI(data: any) {
  return request({
    url: `${API_BASE}/productchosen/AddEntity`,
    method: 'post',
    data
  })
}

/**
 * 更新商品
 * CMSAPIUrlConfig.ProductChosen_Update = "productchosen/UpdateEntity"
 */
export function UpdateProductAPI(data: any) {
  return request({
    url: `${API_BASE}/productchosen/UpdateEntity`,
    method: 'post',
    data
  })
}

/**
 * PCL - 更新商品
 * CMSAPIUrlConfig.PCL_ProductChosen_Update = "productchosen/UpdateEntityForPCL"
 */
export function UpdateProductPCLAPI(data: any) {
  return request({
    url: `${API_BASE}/productchosen/UpdateEntityForPCL`,
    method: 'post',
    data
  })
}

/**
 * 删除商品
 * CMSAPIUrlConfig.ProductChosen_Del_ID = "productchosen/DelEntity"
 * Controller调用: CMSAPIClient._client.Post<Result<bool>>(CMSAPIUrlConfig.ProductChosen_Del_ID, new Dictionary<string, string>(), dic)
 */
export function DeleteItemAPI(data: { id: number; mallID: number }) {
  return request({
    url: `${API_BASE}/productchosen/DelEntity`,
    method: 'post',
    params: data
  })
}

/**
 * PCL - 删除商品
 * CMSAPIUrlConfig.PCL_ProductChosen_Del_ID = "productchosen/DelEntityForPCL"
 */
export function DeleteItemPCLAPI(id: number) {
  return request({
    url: `${API_BASE}/productchosen/DelEntityForPCL`,
    method: 'post',
    params: { id }
  })
}

/**
 * 批量删除商品
 * CMSAPIUrlConfig.ProductChosen_Del_Batch = "productchosen/DelBacth"
 * 入参: ChoseDeleteBatchRequest { MallID, ItemIds }
 */
export function DeleteBatchAPI(data: { MallID: number; ItemIds: number[] }) {
  return request({
    url: `${API_BASE}/productchosen/DelBacth`,
    method: 'post',
    data
  })
}

/**
 * PCL - 批量删除商品
 * CMSAPIUrlConfig.PCL_ProductChosen_Del_Batch = "productchosen/DelBacthForPCL"
 */
export function DeleteBatchPCLAPI(data: { MallID: number; ItemIds: number[] }) {
  return request({
    url: `${API_BASE}/productchosen/DelBacthForPCL`,
    method: 'post',
    data
  })
}

/**
 * 批量新增精选商品
 * CMSAPIUrlConfig.ProductChosen_AddBatch = "productchosen/AddBatch"
 */
export function AddBatchProductAPI(data: any[]) {
  return request({
    url: `${API_BASE}/productchosen/AddBatch`,
    method: 'post',
    data
  })
}

/**
 * PCL - 批量新增精选商品
 * CMSAPIUrlConfig.PCL_ProductChosen_AddBatch = "productchosen/AddBatchForPCL"
 */
export function AddBatchProductPCLAPI(data: any[]) {
  return request({
    url: `${API_BASE}/productchosen/AddBatchForPCL`,
    method: 'post',
    data
  })
}

/**
 * 商品排序
 * CMSAPIUrlConfig.ProductChosen_ChangeItemSort = "productchosen/ChangeItemSort"
 * 入参: ChangeItemSortModel { SourceID, TargetID, MallID }
 */
export function ChangeItemSortAPI(data: { SourceID: number; TargetID: number; MallID: number }) {
  return request({
    url: `${API_BASE}/productchosen/ChangeItemSort`,
    method: 'post',
    data
  })
}

/**
 * 搜索商品列表（用于选择商品）
 * CMSAPIUrlConfig.Product_ChosenSearch = "product/ChosenSearch"
 * Controller调用: CMSAPIClient._client.Post<ProductChosenSearch, Result<ProductDomain>>(CMSAPIUrlConfig.Product_ChosenSearch, search)
 */
export function SearchProductAPI(data: any) {
  return request({
    url: `${API_BASE}/product/ChosenSearch`,
    method: 'post',
    data
  })
}

/**
 * PCL - 搜索商品列表
 * CMSAPIUrlConfig.PCL_Product_ChosenSearch = "product/ChosenSearchForPCL"
 */
export function SearchProductPCLAPI(data: any) {
  return request({
    url: `${API_BASE}/product/ChosenSearchForPCL`,
    method: 'post',
    data
  })
}

/**
 * 获取商户列表
 * CMSAPIUrlConfig.MallProduct_GetShops = "MallProduct/GetShops/{0}?excludeDel={1}&includeGroup={2}"
 * Controller调用: string.Format(CMSAPIUrlConfig.MallProduct_GetShops, this.MallID, true, true)
 */
export function GetShopListAPI(mallID: number) {
  return request({
    url: `${API_BASE}/MallProduct/GetShops/${mallID}`,
    method: 'get',
    params: { excludeDel: true, includeGroup: true }
  })
}

/**
 * PCL - 获取商户列表
 * CMSAPIUrlConfig.PCL_MallProduct_GetShops = "MallProduct/GetShopsForPCL/{0}?excludeDel={1}"
 */
export function GetShopListPCLAPI(mallID: number) {
  return request({
    url: `${API_BASE}/MallProduct/GetShopsForPCL/${mallID}`,
    method: 'get',
    params: { excludeDel: true }
  })
}

/**
 * 获取商品库列表（公共商品库渠道）
 * CMSAPIUrlConfig.PCL_ChannelList = "PCL/ChannelList"
 * Controller调用: CMSAPIClient._client.Post<ProductChannelSearch, Result<ProductChannelDomain>>(CMSAPIUrlConfig.PCL_ChannelList, new ProductChannelSearch() { MallID = this.MallID, IncludeGroup = true, PageSize = 999 })
 */
export function GetChannelListAPI(data: { MallID: number; IncludeGroup?: boolean; PageSize?: number }) {
  return request({
    url: `${API_BASE}/ProductChannel/GetList`,
    method: 'post',
    data
  })
}

/**
 * PCL - 获取商品库列表
 * CMSAPIUrlConfig.PCL_PCL_ChannelList = "PCL/PCLChannelList"
 */
export function GetChannelListPCLAPI(data: { PageSize?: number }) {
  return request({
    url: `${API_BASE}/ProductChannel/GetListForPCL`,
    method: 'post',
    data
  })
}