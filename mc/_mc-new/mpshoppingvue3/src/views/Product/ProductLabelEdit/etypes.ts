// 商品标签编辑表单
export interface ProductLabelEditForm {
  ID?: number
  Name: string
  LabelId: number
  StartTime: string
  EndTime: string
  // Status: number
  Description?: string
  MallID?: number
  ShopID?: number
  itemIds?: number[]
  labelPhotoId:number
}

// 商品项
export interface ProductItem {
  ID: number
  Name: string
  Code: string
  Price: number
  StoreCount: number
  Photo: string
}

// 已选商品
export interface SelectedProduct {
  ID: number
  Name: string
  Code: string
  Price: number
  StoreCount: number
  Photo: string
}

// 标签项
export interface LabelItem {
  Value: number
  Text: string
  Photo?: string
}

// 商品搜索参数
export interface ProductSearchParams {
  Keyword?: string
  MallID?: number
  ShopID?: number
  PageIndex: number
  PageSize: number
  ExcludeProductIDs?: number[]
}

// 商品列表响应
export interface ProductListResponse {
  Products?: ProductItem[]
  ProductCount?: number
}