/**
 * 商场配置模型
 */
export interface MallConfigModel {
  ID: number
  MallID: number
  IsProductChangeOnSale?: boolean
  TakeOutProduct?: boolean
  IsStopService?: boolean
  IsUsePCL?: boolean
  IsUseGroup?: boolean
  HidePCL?: boolean
  HideMarkPrice?: boolean
  OpenWxMiniExpress?: boolean
  WxMiniAppID?: string
  OrderNoPrefix?: string
  IsAllowOfflineReturn?: boolean
  OrderReturnPhone?: string
  OrderReturnSmsTemplate?: string
  IsNoticeCustomer?: boolean
  NoticeCustomerSmsTemplate?: string
  RefundText?: string
  SearchDefault?: string
  NoticeText?: string
  ReminderText?: string
  IsSupportInvoice?: boolean
  IsSupportVAT?: boolean
  IsVipOnly?: boolean
  AllMemberLimit?: boolean
  MallCardLevels?: number[]
  VIPCardLevels?: number[]
  ProductBonus: number
  IsSupportPointDeduction?: boolean
  CustServiceStatus?: number
  QiyukfCode?: string
  QiyukfCode2?: string
  CartGuideLink?: string
  MallCode?: string
  MallCustomName?: string
  WxOrderUpload?: boolean
  MallBrokerageMerchant?: string
  MallBrokerageMerchantName?: string
}

/**
 * 会员卡配置模型
 */
export interface MemberCardConfigModel {
  ID: number
  Title: string
}

/**
 * VIP卡等级配置模型
 */
export interface VIPCardLevelModel {
  ID: number
  CardLevelName: string
}

/**
 * VIP卡配置模型
 */
export interface VIPCardConfigModel {
  Name: string
  CardLevelList: VIPCardLevelModel[]
}

/**
 * 积分调整记录模型
 */
export interface AdjustBonusRateTask {
  ID: number
  MallID: number
  ProductBonus: number
  AdjustTime: Date
  Status: number
}

/**
 * 支付账号模型
 */
export interface GetSharePayAccountForDDLModel {
  MchId: number
  Name: string
  AccountType: number
  AccountTypeDesc: string
}

/**
 * 商场配置响应模型
 */
export interface MallConfigResponse {
  mallConfig: MallConfigModel
  OpenQyWx: boolean
  adjustBonusRateRecord: AdjustBonusRateTask | null
}

/**
 * 会员卡等级模型
 */
export interface MallCardLevelModel {
  ID: number
  Title: string
  CardLevel: number
  Code: string
  Photo: string
  IsDefault: boolean
}

/**
 * 会员卡等级配置模型
 */
export interface CardLevelItemModel {
  ID: number
  CardLevelName: string
}

/**
 * 会员卡配置模型
 */
export interface MemberCardConfigModel {
  IsGranted: boolean
  Name: string
  ShowAgreement: boolean
  AgreementName: string
  ShortName: string
  LableUrl: string
  CardLevelList: CardLevelItemModel[]
}

/**
 * 获取会员卡等级响应模型
 */
export interface GetCardLevelResponse {
  MallCardLevelList: MallCardLevelModel[]
  MemberCardConfig: MemberCardConfigModel
}