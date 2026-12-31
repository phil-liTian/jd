import request from '@/utils/request'
import type { ImportDeliveryRecordsSearch, ImportDeliveryTask } from './etypes'
import type { Result } from '@/utils/types'

/**
 * 获取导入快递记录列表
 */
export function getImportDeliveryRecords(
  data: ImportDeliveryRecordsSearch
): Promise<Result<{ Data: ImportDeliveryTask[]; Count: number }>> {
  return request({
    url: '/api/shopping/ImportExcel/GetImportDeliveryRecords',
    method: 'post',
    data,
  })
}
/**
 * 获取导入快递记录列表pcl
 */
export function getPCLImportDeliveryRecordsAPI(
  data: ImportDeliveryRecordsSearch
): Promise<Result<{ Data: ImportDeliveryTask[]; Count: number }>> {
  return request({
    url: '/api/shopping/ImportExcel/GetImportDeliveryRecordsForPCL',
    method: 'post',
    data,
  })
}

/**
 * 导入Excel文件 - 商场层
 */
export function importExcelForMall(
  mallId: number,
  posId: number,
  file: File
): Promise<Result> {
  const formData = new FormData()
  formData.append('cusFile', file)
  return request({
    url: `/api/shopping/ImportExcel/ImportExcelData?mallId=${mallId}&posId=${posId}`,
    method: 'post',
    data: formData,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  })
}

/**
 * 导入Excel文件 - PCL层
 */
export function importExcelForPCL(
  mallId: number,
  posId: number,
  file: File
): Promise<Result> {
  const formData = new FormData()
  formData.append('cusFile', file)
  return request({
    url: `/api/shopping/ImportExcel/ImportExcelDataForPCL?mallId=${mallId}&posId=${posId}`,
    method: 'post',
    data: formData,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  })
}

/**
 * 导入Excel文件 - 集团层
 */
export function importExcelForGroup(
  mallId: number,
  posId: number,
  groupId: number,
  file: File
): Promise<Result> {
  const formData = new FormData()
  formData.append('cusFile', file)
  return request({
    url: `/api/shopping/ImportExcel/ImportExcelDataForGroup?mallId=${mallId}&posId=${posId}&groupId=${groupId}`,
    method: 'post',
    data: formData,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  })
}