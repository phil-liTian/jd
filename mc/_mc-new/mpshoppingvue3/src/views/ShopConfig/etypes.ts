// 营销活动配置
export interface ShopMarketingConfig {
  mallID?: number
  shopID?: number
  isOpenCLDiscount?: boolean
  cardLevelDRConfigList?: CardLevelDiscountConfig[]
}

// 会员等级折扣配置
export interface CardLevelDiscountConfig {
  membershipType?: number // 会员类型：MallCard/VipCard
  cardLevelID?: string
  discountRate?: number
}

// 商场卡等级
export interface MallCardLevel {
  id: number
  title: string
}

// 会员卡配置
export interface MemberCardConfig {
  name: string
  cardLevelList?: VipCardLevel[]
}

// 会员卡等级
export interface VipCardLevel {
  id: number
  cardLevelName: string
}

// 卡片等级模型
export interface CardLevelModel {
  mallCardLevelList?: MallCardLevel[]
  memberCardConfig?: MemberCardConfig
}

// 分账比例配置
export interface RebateConfig {
  id?: number
  shopID?: number
  mallID?: number
  shopAccountList?: AccountInfo[]
  rebateAccountList?: RebateAccountInfo[]
}

// 账号信息
export interface AccountInfo {
  accountID: string
  accountName: string
  rate?: number
}

// 分佣账号信息
export interface RebateAccountInfo {
  accountID: string
  accountName: string
  rate: number
}

// 分享收款账号
export interface SharePayAccount {
  mchId: string
  name: string
  accountTypeDesc: string
}

// 商户列表搜索参数
export interface ShopListSearchParams {
  shopName?: string
  floor?: string
  mallID?: number
  pageIndex?: number
  pageSize?: number
}

// 商户信息
export interface ShopInfo {
  id: number
  shopName: string
  floor?: string
  status?: number
  isSelf?: boolean
  consumeBonus?: boolean
  auditRefund?: boolean
  putawayAudit?: boolean
}

// 商户板块配置
export interface ShopPlateConfig {
  mallID?: number
  isShowShopList?: boolean
  showShopTitle?: string
  isOpenRebate?: boolean
  mallMainAccount?: string
  jdSendPostFeeAccount?: string
  platformAccount?: string
  supportMallBrokerage?: boolean
  mallBrokerageAccount?: string
  mallBrokerageScale?: number
}

// 批量设置参数
export interface BatchSettingsParams {
  shopIds: number[]
  status?: number
  consumeBonus?: number
  auditRefund?: number
  isSelf?: number
  putawayAudit?: number
}

// 商户分账比例列表项
export interface ShopRebateAccountList {
  accountID: string
  accountName: string
  rate: number
}

// 商户列表项
export interface ShopListItem {
  ID?: number
  SSLID?: number
  ShopName?: string
  ShopSLID?: string
  Floor?: string
  SortNum?: number
  Status?: number
  IsConsume?: number
  CanApproveReturn?: number
  ShowOnShopListSortNum?: number
  IsMallShop?: boolean
  ContractNo?: string
  WxMiniProgramURL?: string
  IsProductChangeOnSale?: boolean
  MallBrokerageScale?: number
  OpenQwKf?: boolean
  QwKfID?: string
  OpenWxExpress?: boolean
  WxExpressType?: number
  DeliveryIdList?: string[]
  ShopID?: number
  IsShowOnShopList?: boolean
}

// 商户板块配置详细
export interface ShopPlateConfigDetail {
  MallID?: number
  IsShowShopList?: boolean
  ShowShopTitle?: string
  IsOpenRebate?: boolean
  MallMainAccount?: string
  JDSendPostFeeAccount?: string
  PlatformAccount?: string
  SupportMallBrokerage?: boolean
  MallBrokerageAccount?: string
  MallBrokerageScale?: number
  SharePayAccountList?: SharePayAccount[]
}

// 商户列表搜索参数（扩展）
export interface ShopListSearchExtend extends ShopListSearchParams {
  ShopName?: string
  Status?: number
  IsConsume?: number
  CanApproveReturn?: number
  Floor?: string
}
