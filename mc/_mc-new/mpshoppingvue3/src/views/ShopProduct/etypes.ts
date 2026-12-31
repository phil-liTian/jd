export interface ProductSearch {
  PageIndex: number
  PageSize: number
  Name?: string
  Code?: string
  Status?: number | null
  CategoryID?: number | null
  ChannelID?: number | null
}

export interface ProductModel {
  ID: number
  Name: string
  Code: string
  Price: number
  CostPrice: number
  Status: number
  CategoryID: number
  ChannelID?: number
  [key: string]: any
}

export interface ProductListResponse {
  Products?: ProductModel[]
  Count?: number
  [key: string]: any
}
