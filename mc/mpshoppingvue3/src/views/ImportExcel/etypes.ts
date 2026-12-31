/**
 * 发货导入任务模型
 */
export interface ImportDeliveryTask {
  ID: number
  OrderNo: string
  ExpressCompany: string
  ExpressNum: string
  CreateTime: string
  DeliveryStatus: DeliveryStatusEnum
  Message: string
  Creator: string
}

/**
 * 商品导入表单
 */
export interface ProductImportForm {
  mallId: string
  importType: number
}

/**
 * 发货状态枚举
 */
export enum DeliveryStatusEnum {
  All = 0,
  Delivering = 1,
  Success = 2,
  Fail = 3
}

/**
 * 搜索表单
 */
export interface SearchForm {
  OrderNo?: string
  StartTime?: string
  EndTime?: string
  DeliveryStatus?: number
}

/**
 * 分页参数
 */
export interface PaginationParams {
  PageIndex: number
  PageSize: number
  mallId?: number
  shopId?: number
  groupId?: number
}

/**
 * 列表响应
 */
export interface PageResponse {
  tasks: ImportDeliveryTask[]
  page: string
}