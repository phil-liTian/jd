export interface PlatformBrokerageConfigSearch {
  MallID?: number
  MallName?: string
  ShopName?: string
  ProductChannelID?: number
  PageIndex: number
  PageSize: number
}

export interface PlatformBrokerageConfigModel {
  ID: number
  MallID?: number
  ShopID?: number
  MchID: string
  MchName: string
  AccountTypeDesc: string
  AccountType: number
  BrokerageScale?: number
  CreatedOn?: string
  OpenBudgetControl?: boolean
  [key: string]: any
}

export interface UpdatePSConfigModel {
  ID?: number
  MallID?: number
  GroupID?: number
  ShopID?: number
  MchID: string
  MchName: string
  AccountType: number
  BrokerageScale?: number
  MchID?: string
  MchName?: string
  ShopIDList?: any[]
  AccountType?: number
  OpenBudgetControl?: boolean
}

export interface ChangeStatusForGroupRequest {
  MallID?: number
  GroupID?: number
  ChannelID?: number
  Enable: boolean
}

export interface SharePayAccount {
  MchID: string
  Name: string
  AccountTypeDesc: string
  AccountType: number
}
