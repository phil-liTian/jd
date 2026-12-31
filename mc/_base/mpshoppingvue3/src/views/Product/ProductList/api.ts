import request from '@/utils/request'
import type {
  ProductSearchForm,
  ProductDomain,
  UpdateOnSaleStatusRequest,
  UpdateOnSaleStatusBatchRequest,
  ProductChangeStatusRequest,
  UpdateStoreCountRequest,
  AdjustPriceRequest,
  SaveTaxRequest,
  UpdateRankRequest,
  SpecInfoRequest,
  GetShopsRequest,
  ChannelListRequest
} from './etypes'

const API_BASE = '/api/shopping'

/**
 * POST /api/shopping/MallProduct/Search
 * 获取商品列表
 */
export const getProductList = (data: ProductSearchForm) => {
  return request<ProductDomain>({
    url: `${API_BASE}/MallProduct/Search`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/MallProduct/SearchForDY
 * 获取抖音商品列表
 */
export const getProductListForDY = (data: ProductSearchForm) => {
  return request<ProductDomain>({
    url: `${API_BASE}/MallProduct/SearchForDY`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/PCL/Search
 * 获取公共商品库列表
 */
export const getPCLProductList = (data: ProductSearchForm) => {
  return request<ProductDomain>({
    url: `${API_BASE}/PCL/Search`,
    method: 'post',
    data
  })
}

/**
 * GET /api/shopping/product/GetEntity/?id={id}&mallid={mallId}
 * 获取商品实体（用于修改状态/上下架前先取完整实体）
 */
export const getProductEntity = (id: number, mallId: number) => {
  return request({
    url: `${API_BASE}/product/GetEntity/`,
    method: 'get',
    params: { id, mallid: mallId }
  })
}

/**
 * POST /api/shopping/product/UpdateOnSaleStatus
 * 更新商品实体（修改状态/上下架 第二步：提交完整实体）
 */
export const updateProductEntity = (data: any) => {
  return request({
    url: `${API_BASE}/product/UpdateOnSaleStatus`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/product/UpdateOnSaleStatus
 * 商品上下架（已废弃直接调用，保留兼容）
 * @deprecated 请使用 getProductEntity + updateProductEntity 两步调用
 */
export const changeOnSaleStatus = (data: UpdateOnSaleStatusRequest) => {
  return request({
    url: `${API_BASE}/product/UpdateOnSaleStatus`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Product/UpdateOnSaleStatusForPCL
 * 公共商品库上下架
 */
export const changeOnSaleStatusForPCL = (data: UpdateOnSaleStatusRequest) => {
  return request({
    url: `${API_BASE}/Product/UpdateOnSaleStatusForPCL`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Product/ProductChangeOnSaleStatusBatch
 * 批量上下架 body: { MallID, ProductIDs, BatchOnSaleStatus }
 */
export const changeOnSaleStatusBatch = (data: UpdateOnSaleStatusBatchRequest) => {
  return request({
    url: `${API_BASE}/product/UpdateOnSaleStatusBatch`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Product/UpdateOnSaleStatusBatchForPCL
 * 公共库批量上下架
 */
export const changeOnSaleStatusBatchForPCL = (data: UpdateOnSaleStatusBatchRequest) => {
  return request({
    url: `${API_BASE}/Product/UpdateOnSaleStatusBatchForPCL/${data.shopID}`,
    method: 'post',
    data
  })
}

/**
 * POST /Product/ProductChangeStatus
 * 商品状态修改（已废弃直接调用，保留兼容）
 * @deprecated 请使用 getProductEntity + updateProductEntity 两步调用
 */
export const changeProductStatus = (data: ProductChangeStatusRequest) => {
  return request({
    url: `${API_BASE}/product/UpdateOnSaleStatus`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/product/ApplyOnSale/{id}?mallId={mallId}
 * 申请上架
 */
export const applyOnSale = (id: number, mallId: number) => {
  return request({
    url: `${API_BASE}/product/ApplyOnSale/${id}`,
    method: 'post',
    params: { mallId }
  })
}

/**
 * POST /api/shopping/Product/UpdateStoreCount/{specID}
 * 修改商品库存 表单参数: id, storeCount, mallId
 */
export const updateStoreCount = (data: UpdateStoreCountRequest) => {
  
  return request({
    url: `${API_BASE}/Product/UpdateStoreCount/${data.specID}?id=${data.specID}&mallId=${data.mallID}&storeCount=${data.storeCount}`,
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Product/UpdateStoreCountForPCL/{specID}
 * 修改公共商品库存
 */
export const updateStoreCountForPCL = (specID: number, data: UpdateStoreCountRequest) => {
  return request({
    url: `${API_BASE}/Product/UpdateStoreCountForPCL/${specID}`,
    method: 'post',
    data
  })
}

/**
 * GET /api/shopping/MallProduct/ShowSpecInfo
 * 获取规格信息(调整售价)
 */
export const getSpecInfo = (data: SpecInfoRequest) => {
  return request({
    url: `${API_BASE}/product/GetPubSpecInfoByProductID`,
    method: 'get',
    params: data
  })
}

/**
 * POST /api/shopping/product/AdjustPriceForShop
 * 调整售价
 */
export const adjustPrice = (data: AdjustPriceRequest) => {
  return request({
    url: `${API_BASE}/product/AdjustPriceForShop`,
    method: 'post',
    data,
    headers: {
      'Content-Type': 'application/json'
    }
  })
}

/**
 * POST /api/shopping/Product/ProductExport
 * 导出商品Excel
 */
export const exportProductList = (data: ProductSearchForm) => {
  return request({
    url: `${API_BASE}/Product/ProductExport`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Product/PCLProductExport
 * 导出公共商品Excel
 */
export const exportPCLProductList = (data: ProductSearchForm) => {
  return request({
    url: `${API_BASE}/Product/PCLProductExport`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/ShopProduct/SaveTax
 * 保存税率配置
 */
export const saveTax = (data: SaveTaxRequest) => {
  return request({
    url: `${API_BASE}/ShopProduct/SaveTax`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Product/ShopImportExcel
 * 导入税率Excel
 */
export const importTaxExcel = (formData: FormData, mallId: number) => {
  return request({
    url: `${API_BASE}/Product/ShopImportTaxData`,
    method: 'post',
    params: { mallId },
    data: formData,
    headers: {
      'Content-Type': 'multipart/form-data'
    }
  })
}

/**
 * POST /api/shopping/ShopProduct/UpdateProductRank
 * 修改商品排序
 */
export const updateRank = (data: UpdateRankRequest) => {
  return request({
    url: `${API_BASE}/ShopProduct/UpdateProductRank`,
    method: 'post',
    data
  })
}

/**
 * GET /api/shopping/Product/GetShops
 * 获取商户列表
 */
export const getShops = (mallId: number, includeGroup = false) => {
  return request({
    url: `${API_BASE}/Product/GetShops`,
    method: 'get',
    params: { mallId, includeGroup }
  })
}

/**
 * POST /api/shopping/ProductChannel/GetList
 * 获取渠道列表
 */
export const getChannelList = (data: ChannelListRequest) => {
  return request({
    url: `${API_BASE}/ProductChannel/GetList`,
    method: 'post',
    data
  })
}

/**
 * GET /api/shopping/ShopConfig/GetShopShowConfigByShopID
 * 获取商户显示配置
 */
export const getShopShowConfig = (mallId: number, shopId: number) => {
  return request({
    url: `${API_BASE}/ShopConfig/GetShopShowConfigByShopID`,
    method: 'get',
    params: { mallId, shopId }
  })
}