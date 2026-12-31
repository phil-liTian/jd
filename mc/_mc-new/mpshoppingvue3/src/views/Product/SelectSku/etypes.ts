// SKU搜索表单
export interface SkuSearchForm {
  Keyword?: string
  ShopID?: number
  MallID?: number
  PageIndex: number
  PageSize: number
}

// SKU列表项
export interface SkuItem {
  ID: number
  ProductID: number
  ProductCode: string
  ProductName: string
  ProductPhoto?: string
  ShopName?: string
  PropertyValueNames: string
  PropertyValueIds: string
  StoreCount: number
  Price: number
  IsSelected?: boolean
}

// SKU列表响应
export interface SkuListResponse {
  Skus?: SkuItem[]
  SkuCount?: number
}