// 商品标签搜索表单
export interface ProductLabelSearchForm {
  Name?: string
  StartTime?: string
  EndTime?: string
  LabelId?: number
  Status?: number
  MallID?: number
  ShopID?: number
  PageIndex: number
  PageSize: number
}

// 商品标签列表项
export interface ProductLabelItem {
  ID: number
  Name: string
  LabelId: number
  LabelName: string
  StartTime: string
  EndTime: string
  Status: number
  CreateTime?: string
}

// 商品标签列表响应
export interface ProductLabelListResponse {
  ProductLabels?: ProductLabelItem[]
  ProductLabelCount?: number
}

// 商品标签详情
export interface ProductLabelDetail {
  ID: number
  Name: string
  LabelId: number
  StartTime: string
  EndTime: string
  Status: number
  Description?: string
  CreateTime?: string
}

// 商品标签保存表单
export interface ProductLabelSaveForm {
  ID?: number
  Name: string
  LabelId: number
  StartTime: string
  EndTime: string
  Status: number
  Description?: string
  MallID?: number
  ShopID?: number
}

// 状态更新请求
export interface ProductLabelUpdateStatusRequest {
  id: number
  status: number
  shopId?: number
  groupId?: number
}

// 状态枚举
export enum ProductLabelStatus {
  Disabled = 0,
  Enabled = 1,
  Deleted = -1,
}