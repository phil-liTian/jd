// 商品项
export interface ProductItem {
  ID: number
  Code: string
  Name: string
  Price: number
  MarketPrice: number
  Points: number
  CreateTime: string
  ShopID: number
  ShopName?: string
  ProductChannel?: {
    ID: number
    Name: string
  }
  DeliveryChannel?: {
    ChannelType: number
  }
  PhotoUrl: string
  ProductSource: number
  GroupID: number
}

// 商品搜索表单
export interface ProductSearchForm {
  shops?: number
  pclChannnels?: number
  channelType?: string
  keyword?: string
  pageIndex?: number
  pageSize?: number
}