// 商品来源枚举
export enum ProductSource {
  SelfCreated = 0,    // 自建
  PublicProduct = 1   // 公共商品库
}

// 状态枚举
export enum Status {
  Normal = 1,    // 正常
  Disabled = 0   // 禁用
}

// 分类项
export interface CustomerCategory {
  ID: number
  MallID: number
  ParentID: number
  Name: string
  Picture: string
  Description: string
  Sort: number
  Status: Status
  IsParent: boolean
  IsChosen: boolean
  ChosenRank: number
  LinkedID: number
  GroupID: number
  ProductSource: ProductSource
  CreateTime: string
  LastOpTime: string
  LastOpMan: string
}

// 分类查询参数
export interface CustomerCategorySearchParams {
  MallID: number
  ParentID?: number
  Name?: string
  IsParent?: boolean
  IsChosen?: boolean
  Status?: Status
  ProductSource?: ProductSource
  PageIndex: number
  PageSize: number
}

// 分类列表响应
export interface CustomerCategoryListResponse {
  Code: number
  Data: {
    CustomerCategorys: CustomerCategory[]
    Count: number
  }
  Message: string
}

// 添加精选分类参数
export interface AddChosenParams {
  MallID: number
  ProductSource: ProductSource
  ID: number
  IsChosen: boolean
  ChosenRank: number
}

// 更新精选分类参数
export interface UpdateChosenParams {
  MallID: number
  ProductSource?: ProductSource
  ID: number
  IsChosen: boolean
  ChosenRank: number
}

// 一级分类项
export interface ParentCategoryItem {
  ID: number
  Name: string
  Picture?: string
}