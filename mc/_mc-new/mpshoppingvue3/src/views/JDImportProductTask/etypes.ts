/**
 * JD商品组响应
 */
export interface JDGroupResponse {
  skuGroupCode: string
  name: string
}

/**
 * JD商品导入任务搜索参数
 */
export interface JDProductImportTaskSearch {
  PageNo: number
  PageSize: number
  GroupCode?: string
  ImportJDProductStatus?: number
  StartTime?: string
  EndTime?: string
}

/**
 * JD商品导入任务领域模型
 */
export interface JDProductImportTaskDomain {
  Count?: number
  FailedSkuList?: FailedSkuItem[]
  TaskID?: string
  [key: string]: any
}

/**
 * 失败的SKU项
 */
export interface FailedSkuItem {
  SkuID: string
  FailReason: string
}

/**
 * 重试导入响应
 */
export interface ImportRetryResponse {
  [key: string]: any
}
