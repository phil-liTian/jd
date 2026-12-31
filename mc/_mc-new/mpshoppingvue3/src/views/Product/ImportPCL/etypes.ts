// 公共商品搜索表单
export interface PCLProductSearchForm {
  Keyword?: string
  ChannelID?: number
  MallID?: number
  ShopID?: number
  PageIndex: number
  PageSize: number
}

// 公共商品列表项
export interface PCLProductItem {
  ID: number
  Code: string
  Name: string
  Photo?: string
  ChannelName?: string
  Price: number
  Points: number
  MarketPrice: number
  CreateTime: string
}

// 公共商品列表响应
export interface PCLProductListResponse {
  Products?: PCLProductItem[]
  ProductCount?: number
}