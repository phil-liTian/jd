export interface ProductChannelModel {
  ID: number
  Name: string
  CompanyCode: string
  SourceType: number
  CreatedOn: string
}

export interface ProductSearchRequest {
  PageNo: number
  PageSize: number
  GroupID?: number
  ProductSource?: number
  OnSaleStatus?: number
  Name?: string
  Code?: string
  SkuCode?: string
  Status?: number
  ChannelID?: number
}

export interface WareGroupResponse {
  skuGroupCode: string
  name: string
}

export interface FindSkusResponse {
  [key: string]: any
}

export interface ProductListResponse {
  Count?: number
  ProductList?: any[]
}
