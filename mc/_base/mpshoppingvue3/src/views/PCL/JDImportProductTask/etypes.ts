/**
 * 京东商品组
 */
export interface JDGroup {
  skuGroupCode: string
  name: string
}

/**
 * 导入状态枚举
 */
export enum ImportJDProductStatus {
  None = 0,       // 未创建
  Created = 1,    // 已创建，未开始处理
  Processing = 2, // 处理中
  Failed = 3,     // 导入失败
  Completed = 4   // 导入成功
}

/**
 * 京东商品导入任务
 */
export interface JDImportTask {
  ID: string
  Updator: string
  SkuGroupName: string
  ImportJDProductStatus: ImportJDProductStatus
  Message: string
  CreateTime: string
}

/**
 * 京东商品导入任务搜索参数
 */
export interface JDImportTaskSearch {
  GroupCode?: number
  ImportJDProductStatus?: number
  StartTime?: string
  EndTime?: string
  PageNo: number
  PageSize: number
}

/**
 * 京东商品导入任务响应
 */
export interface JDImportTaskResponse {
  JDProductImportTasks: JDImportTask[]
  Count: number
}