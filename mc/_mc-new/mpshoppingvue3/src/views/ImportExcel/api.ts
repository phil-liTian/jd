import request from '@/utils/request'

/**
 * 获取发货导入列表
 * POST /api/shopping/ImportExcel/DeliveryView
 * @param data - 查询参数
 * @returns 列表响应数据
 */
export function ImportExcelDeliveryViewAPI(data: unknown): Promise<unknown> {
  return request({
    url: '/api/shopping/ImportExcel/DeliveryView',
    method: 'post',
    data
  })
}

/**
 * 导入发货Excel文件
 * POST /api/shopping/ImportExcel/ImportExcel
 * @param formData - 包含文件的FormData
 * @param params - URL参数
 * @returns 上传响应
 */
export function ImportExcelImportExcelAPI(formData: FormData, params?: { mallId?: number; posId?: number; mgroupId?: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/ImportExcel/ImportExcel',
    method: 'post',
    data: formData,
    params,
    headers: {
      'Content-Type': 'multipart/form-data'
    }
  })
}

/**
 * PCL模式获取发货导入列表
 * POST /api/shopping/ImportExcel/DeliveryViewPCL
 * @param data - 查询参数
 * @returns 列表响应数据
 */
export function ImportExcelDeliveryViewPCLAPI(data: unknown): Promise<unknown> {
  return request({
    url: '/api/shopping/ImportExcel/DeliveryViewPCL',
    method: 'post',
    data
  })
}

/**
 * 导入商品Excel文件
 * POST /api/shopping/ImportExcel/ProductImportExcel
 * @param formData - 包含文件的FormData
 * @param params - URL参数
 * @returns 上传响应
 */
export function ImportExcelProductImportExcelAPI(formData: FormData, params?: { mallId?: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/ImportExcel/ProductImportExcel',
    method: 'post',
    data: formData,
    params,
    headers: {
      'Content-Type': 'multipart/form-data'
    }
  })
}

/**
 * 更新商品规格和价格Excel文件
 * POST /api/shopping/ImportExcel/ProductImportExcelUpdate
 * @param formData - 包含文件的FormData
 * @param params - URL参数
 * @returns 上传响应
 */
export function ImportExcelProductImportExcelUpdateAPI(formData: FormData, params?: { mallId?: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/ImportExcel/ProductImportExcelUpdate',
    method: 'post',
    data: formData,
    params,
    headers: {
      'Content-Type': 'multipart/form-data'
    }
  })
}

/**
 * PCL模式导入发货Excel文件
 * POST /api/shopping/ImportExcel/ImportExcelPCL
 * @param formData - 包含文件的FormData
 * @param params - URL参数
 * @returns 上传响应
 */
export function ImportExcelImportExcelPCLAPI(formData: FormData, params?: { mallId?: number; posId?: number; mgroupId?: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/ImportExcel/ImportExcelPCL',
    method: 'post',
    data: formData,
    params,
    headers: {
      'Content-Type': 'multipart/form-data'
    }
  })
}