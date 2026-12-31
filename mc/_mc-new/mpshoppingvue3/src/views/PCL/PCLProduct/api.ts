import request from '@/utils/request'
import store from '@/store'

/**
 * 获取商品列表
 */
export function getProductListAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/PCL/Search',
    method: 'post',
    data,
  })
}

/**
 * 导入渠道商品
 */
export function importChannelProductAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/PCL/ImportJDProducts',
    method: 'post',
    data,
  })
}

/**
 * 修改商品上架状态（下架/上架）
 * 旧接口返回 { success, err } 格式
 */
export function changeOnSaleStatusAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/product/UpdateOnSaleStatusForPCL',
    method: 'post',
    data,
  })
}

/**
 * 批量修改商品上架状态
 * 旧接口返回 { AlertMessage } 或空对象
 */
export function changeOnSaleStatusBatchAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/product/UpdateOnSaleStatusBatchForPCL',
    method: 'post',
    data,
  })
}

/**
 * 复制商品
 */
export function copyProductAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/PCL/CopyProduct',
    method: 'post',
    data,
  })
}

/**
 * 导出商品
 */
export function exportProductAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/product/PCLProductExport',
    method: 'post',
    data,
    responseType: 'blob',
  })
}

/**
 * 获取渠道列表
 */
export function getChannelListAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/ProductChannel/GetChannels/${data}`,
    method: 'get',
  })
}

/**
 * 获取JD商品组
 */
export function getJDFindWareGroupsAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/PCL/FindWareGroups`,
    method: 'post',
    data,
  })
}

/**
 * 获取JD SKU列表
 */
export function getJDSkuListAPI(data: any): Promise<unknown> {
  const { groupCode, pageNo, pageSize, sourceType, name, sku } = data
  return request({
    url: `/api/shopping/PCL/FindSkusByGroupCode?groupCode=${groupCode}&pageNo=${pageNo}&pageSize=${pageSize}&sourceType=${sourceType}&name=${name}&sku=${sku}`,
    method: 'post',
    data: {},
  })
}

/**
 * 调整渠道价-显示弹窗
 */
export function showChannelScaleAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/PCL/ShowChannelScale',
    method: 'post',
    data,
  })
}

/**
 * 批量调整渠道价
 */
export function batchChange3TPPriceAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Product/BatchChange3TPPrice',
    method: 'post',
    data,
  })
}

/**
 * 保存商品税率
 * 旧接口参数: { productId, tax, taxCategoryCode, banTax, shopID }
 */
export function saveTaxAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/product/SaveTax',
    method: 'post',
    data,
  })
}

/**
 * 导入商品税率（直接上传 Excel 文件流，对应后端 PCLProduct/ImportExcel）
 * @param data FormData，包含 cusFile 字段
 */
export function importTaxAPI(data: FormData): Promise<unknown> {
  return request({
    url: '/api/shopping/product/ImportTaxData',
    method: 'post',
    data,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  })
}

/**
 * 从商品分组中移除
 */
export function removeFromGroupAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/PCL/RemoveFromGroup',
    method: 'post',
    data,
  })
}

/**
 * 获取商场列表
 */
export function getOpenedMallsAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/GetOpenedMalls',
    method: 'get',
    params: data,
  })
}

/**
 * 获取商场下商户列表
 */
export function getECShopsAPI(mallID: number): Promise<unknown> {
  return request({
    url: `/api/shopping/MallShop/GetECShops?mallID=${mallID}`,
    method: 'get',
  })
}

/**
 * 获取商品分类
 */
export function getCustomerCategoryAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/CustomerCategory/Search',
    method: 'post',
    data,
  })
}

/**
 * 更新规格库存
 * 旧接口: specID, storeCount, mallID
 * 正数表示新增库存，负数表示扣减库存
 */
export function updateStoreCountAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/product/UpdateStoreCountForPCL/${data.id}?id=${data.id}&storeCount=${data.storeCount}&groupId=${data.groupId}&mallID=${data.mallID}`,
    method: 'post',
    data,
  })
}

/**
 * 获取当前商品信息
 * 旧接口返回 { success, err } 格式
 */
export function productGetEntityAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/product/GetEntity',
    method: 'get',
    params:data,
  })
}
/**
 * 修改商品状态（对应后端 ProductUpdateEntity_Update）
 * 传入完整商品对象（已修改 Status 字段）
 * 返回: { success, err }
 */
export function updateProductStatusAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/product/UpdateOnSaleStatus',
    method: 'post',
    data,
  })
}

/**
 * 申请上架
 */
export function applyOnSaleStatusAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/product/ApplyOnSaleStatus',
    method: 'post',
    data,
  })
}

/**
 * 修复规格异常
 */
export function fixProductSpecDataAPI(productId: number): Promise<unknown> {
  return request({
    url: `/api/shopping/PCL/FixProductSpecData/${productId}?mallId=${store.getters.mallId}`,
    method: 'get',
  })
}

/**
 * 获取导入项目商品列表
 */
export function getGroupMallProductAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/PCL/GetGroupMallProduct',
    method: 'post',
    data,
  })
}

/**
 * 导入项目商品
 */
export function groupImportMallProductAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/PCL/GroupImportMallProduct',
    method: 'post',
    data,
  })
}