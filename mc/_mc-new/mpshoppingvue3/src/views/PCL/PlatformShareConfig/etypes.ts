/**
 * 平台分账商场配置
 */
export interface PlatformShareConfig {
  /** 配置ID */
  ID: number
  /** 商场ID */
  MallID: number
  /** 商场名称 */
  MallName: string
  /** 渠道ID */
  ProductChannelID: number
  /** 渠道名称 */
  ProductChannelName: string
  /** 收款商户ID列表 */
  ShopIDList: number[]
  /** 收款商户名称列表 */
  ShopNameList: string[]
  /** 平台分账比例 */
  BrokerageScale: number
  /** 账户类型：2=单商户收款 */
  AccountType: number
  /** 商户ID（兼容旧字段） */
  MchID?: number
  /** 是否开启预算控制 */
  OpenBudgetControl?: boolean
  /** 状态 */
  Status: number
}

/**
 * 平台分账商场配置搜索条件
 */
export interface PlatformShareConfigSearch {
  /** 页码 */
  PageIndex: number
  /** 页大小 */
  PageSize: number
  /** 商场名称 */
  Search_MallName?: string
  /** 商场ID */
  Search_MallID?: string
  /** 商户名称 */
  Search_ShopName?: string
  /** 渠道ID */
  Search_ChannelID?: string
}

/**
 * 商场信息
 */
export interface MallInfo {
  /** 商场ID */
  MallID: number
  /** 商场名称 */
  MallName: string
}

/**
 * 商户信息
 */
export interface ShopInfo {
  /** 商户ID */
  ShopID: number
  /** 商户名称 */
  ShopName: string
  /** 商场ID */
  MallID: number
}

/**
 * 渠道信息
 */
export interface ChannelInfo {
  /** 渠道ID */
  ID: number
  /** 渠道名称 */
  Name: string
  /** 来源类型 */
  SourceType: number
}