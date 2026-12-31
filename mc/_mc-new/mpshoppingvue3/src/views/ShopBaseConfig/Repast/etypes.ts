// 餐饮配置类型定义

export interface RepastConfig {
  shopID?: number
  showTakeOutProduct?: boolean
  shopPickUpConfigs?: ShopPickUpConfig[]
}

export interface ShopPickUpConfig {
  TimeType?: number
  PickUpConfigIDList?: number[]
  Time?: number
  OverDueType?: number
}

export interface StorePickUpConfig {
  ID: number
  PText?: string
  CText?: string
  AText?: string
  Address?: string
}