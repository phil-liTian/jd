// 商户基础配置类型定义

export interface CMSUser {
  ID: number
  Name: string
  NickName?: string
  Mobile?: string
}

export interface MallConfig {
  IsSupportInvoice?: boolean
  TakeOutProduct?: boolean
}

export interface ShopBaseConfig {
  ID?: number
  MallID: number
  ShopID?: number
  GroupID?: number
  // 自提备货
  IsOpenStockUp?: boolean
  IsOpenRefund?: boolean
  // 猫管家消息
  IsOpenMgMessage?: boolean
  MgMessageType?: number
  UserIds?: number[]
  // 解冻时效
  ThawType?: number
  ThawDelayDays?: number
  // PCL/集团相关
  ShopName?: string
  Mobile?: string
  // 发票
  SupportInvoice?: boolean
  SupportVATInvoice?: boolean
  InvoiceAfterOrder?: boolean
  SupportCouponInvoice?: boolean
  // 自动退款
  AutoRefund?: boolean
  // 商户客服
  OpenShopService?: boolean
  ServiceTel?: string
  ServiceTitle?: string
  ServicePhoto?: string
  // 店铺打烊
  IsRegularOpen?: boolean
  RegularType?: number
  RegularBegin?: string
  RegularEnd?: string
  // 商品信息二次确认
  IsProductInfoConfirm?: boolean
}