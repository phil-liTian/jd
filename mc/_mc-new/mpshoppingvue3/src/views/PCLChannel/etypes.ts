export interface ProductChannelSearch {
  PageIndex: number
  PageSize: number
  Name?: string
  CreatedOn_Start?: string
  CreatedOn_End?: string
}

export interface ProductChannelDomain {
  ID: number
  Name: string
  CompanyCode: string
  SourceType?: number
  CreatedOn?: string
  [key: string]: any
  ProductChannels?: ProductChannelItem[]
  Count?: number
}

export interface ProductChannelItem {
  ID: number
  Name: string
  CompanyCode: string
  SourceType?: number
  CreatedOn?: string
  Status?: number
}

export interface ChannelEditRequest {
  ID?: number
  Name: string
  CompanyCode: string
  SourceType?: number
  Comment?: string
  DeliverTemplateID?: string
  IsCrossBorderTran?: boolean
}

export interface BalanceResponse {
  Data?: string
}

export interface SettlementBalanceItem {
  [key: string]: any
}

export interface DeliverTemplate {
  ID: number
  Name: string
}
