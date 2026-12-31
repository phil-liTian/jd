/**
 * 渠道来源类型枚举
 */
export enum ProductSource3TP {
  None = 0,
  MallCoo = 1, // 猫酷平台
  JD = 2, // 京东江湖
  JDCPT = 3, // 京东开普勒
  Fulu = 10, // 福禄
  XKCUN = 5, // 享库存
  JDVOP = 6, // JDVOP
  JDInternational = 7, // 京东国际（海库）
  JDWorldwide = 8, // 京东全球购
  ChengQuan = 12, // 虚拟商品(橙券)
  JDJingXuan = 13 // 虚拟商品(京东菁选)
}

/**
 * 渠道模型
 */
export interface ProductChannelModel {
  ID: number
  Name: string
  DeliverTemplateID: number
  DeliverTemplateName?: string
  SourceType: ProductSource3TP
  Comment?: string
  CreateTime: string
  IsCrossBorderTran?: boolean
  PlatformCustomsRecordNo?: string
  PlatformCustomsRecordName?: string
  UpdateTime?: string
}

/**
 * 渠道搜索参数
 */
export interface ProductChannelSearch {
  Name?: string
  CreatedOn_Start?: string
  CreatedOn_End?: string
  PageIndex: number
  PageSize?: number
  Id?: number
  GroupID?: number
}

/**
 * 渠道域模型
 */
export interface ProductChannelDomain {
  ProductChannels: ProductChannelModel[]
  ProductChannelCount: number
}

/**
 * 运费模板模型
 */
export interface DeliverTemplateByTierTypeModel {
  ID: number
  Name: string
  TransportFormTypeList: number[]
}

/**
 * 资金池余额模型
 */
export interface SettlementBalanceModel {
  MallID: number
  MallName: string
  Balance: number
}