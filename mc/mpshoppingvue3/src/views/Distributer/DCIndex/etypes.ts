/**
 * 分销客户模型
 */
export interface DistributionCustomer {
  ID: number
  UID: number
  UserName: string
  Mobile: string
  DataSource: number
  PayTime: string
  BindingStartTime: string
  BindingEndTime: string
  BindingStatus: number
}

/**
 * 分销客户来源枚举
 */
export enum DisCustomerSourceEnum {
  None = 0,
  Web = 3,
  MiniWeixin = 11
}

/**
 * 分销员与客户绑定状态枚举
 */
export enum DisBindingStatusEnum {
  None = 0,
  NotBinding = 1,
  Binding = 2,
  UnBinding = 3
}

/**
 * 搜索表单
 */
export interface SearchForm {
  DistributerNo?: string
  UID?: number
  Mobile?: string
  SPayTime?: string
  EPayTime?: string
  MallID?: number
  PageIndex?: number
  PageSize?: number
}

/**
 * 分页参数
 */
export interface PaginationParams {
  PageIndex: number
  PageSize: number
  MallID?: number
}

/**
 * 分销员客户列表响应
 */
export interface DisCustomerResponse {
  DisCustomers: DistributionCustomer[]
  TotalCount: number
}