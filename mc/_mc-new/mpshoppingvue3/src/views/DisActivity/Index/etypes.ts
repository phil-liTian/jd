// 分销活动类型
export enum DisActivityType {
  None = 0,
  MallOrShop = 1, // 商家端分销
  Client = 2, // 用户端分销
}

// 分销员绑定类别
export enum DistributionBindingType {
  None = 0,
  Forever = 1, // 永久绑定
  NoBinding = 2, // 不绑定
}

// 佣金计算方式
export enum CommissionType {
  None = 0,
  ByRate = 1, // 按比例
  ByAmount = 2, // 按金额
}

// 分销活动列表项
export interface DActivityModel {
  ID: number
  Name: string
  DisActivityType: DisActivityType
  STime: string
  ETime: string
  ItemsCount: number
  DistributersCount: number
  DisOrderCount: number
  IsOnLine: boolean
}

// 分销配置
export interface DistributionConfig {
  ID: number
  MallID: number
  BindingType: DistributionBindingType
  SelfBuyingBrokerage: boolean
}

// 分销列表请求参数
export interface DActivityListRequest {
  MallID: number
  Name?: string
  StartTime?: string
  EndTime?: string
  LineStatus?: number
  PageIndex: number
  PageSize: number
}

// 分销配置编辑请求
export interface DisConfigEditRequest {
  ID: number
  MallID: number
  BindingType: DistributionBindingType
  SelfBuyingBrokerage: boolean
}

// 基础请求参数
export interface DisBaseRequest {
  MallID: number
  ID: number
}