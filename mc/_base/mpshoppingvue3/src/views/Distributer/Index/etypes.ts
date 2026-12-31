/**
 * 分销员模型
 */
export interface DistributerModel {
  DistributerNo: string
  Distributer: string
  DistributerType: number
  DistributerSourceName: string
  Mobile: string
  TotalCustomer: number
  TotalDisProducts: number
  TotalDisOrders: number
  TotalIncome: number
}

/**
 * 分销员来源枚举
 */
export enum DistributerTypeEnum {
  All = 0,
  Mall = 1,
  Shop = 2,
  User = 3
}

/**
 * 搜索表单
 */
export interface SearchForm {
  Distributor?: string
  Mobile?: string
  ShopID?: number
  MallID?: number
  PageIndex?: number
  PageSize?: number
  sf?: string
  sd?: string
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
 * 分销员列表响应
 */
export interface DistributerListResponse {
  Distributers: DistributerModel[]
  TotalCount: number
  sf: string
  sd: string
}

/**
 * 商户模型
 */
export interface ShopModel {
  ID: number
  Name: string
}