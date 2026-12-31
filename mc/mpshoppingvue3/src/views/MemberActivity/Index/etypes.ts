// 会员权益管理相关类型定义

// 搜索表单
export interface SearchForm {
  name: string
  activityType: number
  beginTime: string
  endTime: string
  isOnLine: string
  pageIndex: number
  pageSize: number
}

// 表格数据
export interface TableData {
  total: number
  data: ActivityItem[]
}

// 活动列表项
export interface ActivityItem {
  ID: number
  Name: string
  BeginTime: string
  EndTime: string
  IsOnline: boolean
  RuleType: number
  RuleDtos: RuleDto[]
  OpenBudget: boolean
  RemainBudget: number
  TotalBudget: number
}

// 规则DTO
export interface RuleDto {
  ConditionList: ConditionItem[]
  ConditionPrice: number
  PromotionType: number
  Promotion: number
  PromotionLimit: number
  RuleList?: RuleItem[]
}

// 条件项
export interface ConditionItem {
  Name: string
  ConditionPrice?: number
  PromotionType?: number
  Promotion?: number
  PromotionLimit?: number
}

// 规则项（用于会员权益优惠）
export interface RuleItem {
  ConditionList: ConditionItem[]
  ConditionPrice: number
  PromotionType: number
  Promotion: number
  PromotionLimit: number
}

// 获取列表请求
export interface GetListRequest {
  MallId: number
  Name?: string
  BeginTime?: string
  EndTime?: string
  IsOnLine?: boolean
  PageIndex: number
  PageSize: number
  ActivityType: number
}

// 获取列表响应
export interface GetListResponse {
  Code: number
  Message: string
  Data: ActivityItem[]
  Count: number
}

// 上线/下线请求
export interface OnlineRequest {
  MallId: number
  ActivityId: number
  IsOnline: boolean
}

// 删除请求
export interface DeleteRequest {
  MallId: number
  ActivityId: number
}

// 导出请求
export interface ExportRequest {
  MallId: number
  Name?: string
  BeginTime?: string
  EndTime?: string
  IsOnLine?: boolean
  PageIndex: number
  PageSize: number
  ActivityType: number
}

// API响应
export interface ApiResponse {
  Code: number
  Message: string
  Data?: any
}