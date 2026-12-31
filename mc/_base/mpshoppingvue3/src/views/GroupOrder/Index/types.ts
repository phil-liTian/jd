export interface GroupOrderModel {
  ID: number
  GroupOrderNo: string
  CreateTime: string
  UpdateTime: string
  ProductName: string
  LeaderName: string
  LeaderMobile: string
  Size: number
  RemainCount: number
  IsParentDiscount: boolean
  LimitType: GroupLimitType
  GAType: GAType
  CompleteType: CompleteType
  GroupOrderStatus: GroupOrderStatus
  GAName: string
  ShopID: number
  MallID: number
  MallName?: string
  ShopName?: string
}

export enum GroupLimitType {
  None = 0,
  PerPerson = 1,
  Total = 2
}

export enum GAType {
  General = 1,
  Ladder = 2
}

export enum CompleteType {
  AutoComplete = 1,
  FullComplete = 2,
  AutoRefund = 3
}

export enum GroupOrderStatus {
  NotStarted = 1,
  InProgress = 2,
  Success = 3,
  Failed = 4,
  SystemClosed = 5
}

export interface Shop {
  ID: number
  Name: string
  MallID: number
  MallName: string
  ShopID: number
  ShopName: string
}

export interface SearchForm {
  ProductName?: string
  GroupActivityName?: string
  CreateTimeStart?: string
  CreateTimeEnd?: string
  CompleteTimeStart?: string
  CompleteTimeEnd?: string
  CreateTimeRange?: string[]
  CompleteTimeRange?: string[]
  LeaderName?: string
  LeaderMobile?: string
  IsParentDiscount?: number
  GroupOrderNo?: string
  GAType?: number
  GroupOrderStatus?: number
  CompleteType?: number
  ShopID?: number
  MallID?: number
}

export interface PaginationParams {
  PageIndex: number
  PageSize: number
  MallID?: number
  ShopID?: number
}

export interface PageResponse {
  GroupOrders: GroupOrderModel[]
  Shops: Shop[]
  Page: string
}