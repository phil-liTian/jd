import request from '@/utils/request'

const API_BASE = '/api/shopping/Product'

/**
 * POST /api/shopping/Product/ShopProductList
 * 获取商品列表
 * @param data - 查询参数
 */
export function ProductShopProductListAPI(data: any) {
  return request({
    url: `${API_BASE}/ShopProductList`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Product/ShopExport
 * 导出商品Excel
 * @param data - 导出参数
 */
export function ProductShopExportAPI(data: any) {
  return request({
    url: `${API_BASE}/ShopExport`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Product/GetProductDetail/{id}
 * 获取商品详情
 * @param id - 商品ID
 * @param mallID - 商场ID
 */
export function ProductGetProductDetailAPI(id: number, mallID: number) {
  return request({
    url: `${API_BASE}/GetProductDetail/${id}?mallID=${mallID}`,
    method: 'post'
  })
}

/**
 * POST /api/shopping/Product/Delete/{id}
 * 删除商品
 * @param id - 商品ID
 * @param mallID - 商场ID
 */
export function ProductDeleteAPI(id: number, mallID: number) {
  return request({
    url: `${API_BASE}/Delete/${id}?mallID=${mallID}`,
    method: 'post'
  })
}

/**
 * POST /api/shopping/Product/UpdateStatus
 * 更新商品状态
 * @param data - 包含id、status、mallID的数据
 */
export function ProductUpdateStatusAPI(data: any) {
  return request({
    url: `${API_BASE}/UpdateStatus`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Product/SaveTax
 * 保存税率配置
 * @param data - 税率配置数据
 */
export function ProductSaveTaxAPI(data: any) {
  return request({
    url: `${API_BASE}/SaveTax`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Product/ImportTax
 * 导入商品税率
 * @param formData - 包含Excel文件的FormData
 */
export function ProductImportTaxAPI(formData: FormData) {
  return request({
    url: `${API_BASE}/ImportTax`,
    method: 'post',
    data: formData,
    headers: {
      'Content-Type': 'multipart/form-data'
    }
  })
}

/**
 * POST /api/shopping/Product/GetDouYinStatusList
 * 获取抖音商品状态列表
 */
export function ProductGetDouYinStatusListAPI() {
  return request({
    url: `${API_BASE}/GetDouYinStatusList`,
    method: 'post'
  })
}

/**
 * POST /api/shopping/Product/GetStatusList
 * 获取普通商品上架状态列表
 */
export function ProductGetStatusListAPI() {
  return request({
    url: `${API_BASE}/GetStatusList`,
    method: 'post'
  })
}

/**
 * POST /api/shopping/Product/GetCategoryList
 * 获取商品分类列表
 * @param data - 查询参数
 */
export function ProductGetCategoryListAPI(data: any) {
  return request({
    url: `${API_BASE}/GetCategoryList`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Product/GetShopList
 * 获取门店列表
 */
export function ProductGetShopListAPI() {
  return request({
    url: `${API_BASE}/GetShopList`,
    method: 'post'
  })
}

/**
 * POST /api/shopping/Product/GetCustomerCategoryList
 * 获取客户端分类列表
 * @param data - 包含mallID的数据
 */
export function ProductCustomerCategoryListAPI(data: any) {
  return request({
    url: `${API_BASE}/GetCustomerCategoryList`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Product/GetDeliverTemplateList
 * 获取运费模版列表
 * @param data - 包含mallID的数据
 */
export function DeliverTemplateListAPI(data: any) {
  return request({
    url: `${API_BASE}/GetDeliverTemplateList`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Product/Detail
 * 获取商品详情
 * @param data - 包含id、mallID的数据
 */
export function ProductDetailAPI(data: any) {
  return request({
    url: `${API_BASE}/Detail`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Product/ShopProductDoEdit
 * 保存/编辑商品
 * @param data - 商品编辑数据
 */
export function ProductShopProductDoEditAPI(data: any) {
  return request({
    url: `${API_BASE}/ShopProductDoEdit`,
    method: 'post',
    data
  })
}

/**
 * GET /api/shopping/Label/GetLabelsForSelect
 * 获取标签下拉选项
 * @param mallId - 商场ID
 */
export function LabelGetLabelsForSelectAPI(mallId: number) {
  return request({
    url: `/api/shopping/Label/GetLabelsForSelect?mallId=${mallId}`,
    method: 'get'
  })
}

/**
 * POST /api/shopping/Product/GetLabelActivity
 * 获取标签活动列表
 * @param data - 查询参数
 */
export function ProductGetLabelActivityAPI(data: any) {
  return request({
    url: `${API_BASE}/GetLabelActivity`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Product/UpdLabelActivityStatus
 * 更新标签活动状态
 * @param data - 包含id、status、shopId的数据
 */
export function ProductUpdLabelActivityStatusAPI(data: any) {
  return request({
    url: `${API_BASE}/UpdLabelActivityStatus`,
    method: 'post',
    data
  })
}

/**
 * GET /api/shopping/Label/GetLabelPhotos
 * 获取标签图片列表
 * @param mallId - 商场ID
 * @param labelId - 标签ID
 */
export function LabelGetLabelPhotosAPI(mallId: number, labelId: number) {
  return request({
    url: `/api/shopping/Label/GetLabelPhotos?mallId=${mallId}&labelId=${labelId}`,
    method: 'get'
  })
}

/**
 * POST /api/shopping/Product/GetProductForSelectData
 * 获取商品选择列表
 * @param data - 查询参数
 */
export function ProductGetProductForSelectDataAPI(data: any) {
  return request({
    url: `${API_BASE}/GetProductForSelectData`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Product/GetProductLabelActivity
 * 获取标签活动详情
 * @param data - 包含id、shopId的数据
 */
export function ProductGetProductLabelActivityAPI(data: any) {
  return request({
    url: `${API_BASE}/GetProductLabelActivity`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Product/SaveProductLabelActivity
 * 保存标签活动
 * @param data - 标签活动数据
 */
export function ProductSaveProductLabelActivityAPI(data: any) {
  return request({
    url: `${API_BASE}/SaveProductLabelActivity`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Product/GetImportList
 * 获取导入商品列表
 * @param data - 查询参数
 */
export function ProductGetImportListAPI(data: any) {
  return request({
    url: `${API_BASE}/GetImportList`,
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/Product/SelectSkuList
 * 获取SKU选择列表
 * @param data - 查询参数
 */
export function ProductSelectSkuListAPI(data: any) {
  return request({
    url: `${API_BASE}/SelectSkuList`,
    method: 'post',
    data
  })
}