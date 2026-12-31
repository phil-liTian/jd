export interface SearchForm {
  MallID: number
  Keyword: string
  ShopID: string
  ProductChannelId: string
  PageIndex: number
  PageSize: number
}

export interface ProductModuleItem {
  ProductID: number
  ProductCode: string
  ProductName: string
  ShopName: string
  ChannelName: string
  MarkPrice: number
  Price: number
  Points: number
  StoreCount: number
  StatusName: string
}

export interface ShopOption {
  ID: number
  ShopName: string
}

export interface ChannelOption {
  ID: number
  Name: string
}