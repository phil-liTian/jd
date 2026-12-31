// 精选分类项
export interface ChosenCategoryItem {
  ID?: number
  CustomerCategoryID: number
  Name: string
  Photo: string
  Rank: number
  Description?: string
  ParentID?: number
  LinkedID?: number
  GroupID?: number
  index?: number
  ChosenCategoryItemList?: ChosenCategorySubItem[]
}

// 精选分类子项
export interface ChosenCategorySubItem {
  ID?: number
  CustomerCategoryID: number
  Name: string
  Photo: string
  Rank: number
}

// 分类项
export interface CategoryItem {
  ID: number
  Name: string
  Picture: string
  Description?: string
  ParentID?: number
}

// 精选分类列表响应
export interface ChosenCategoryListResponse {
  Code: number
  Data: {
    CustomerCategoryChosenList: ChosenCategoryItem[]
    ParentCustomerCategorys: CategoryItem[]
  }
  Message: string
}

// 排序动作类型
export type SortAction = 1 | 2 | 3 | 4  // 1: 置顶, 2: 上移, 3: 下移, 4: 置底

// 添加精选分类参数
export interface AddChosenCategoryParams {
  MallID: number
  ProductSource: number
  ID: number
  IsChosen: boolean
  ChosenRank: number
}

// 更新精选分类参数
export interface UpdateChosenCategoryParams {
  MallID: number
  ProductSource?: number
  ID: number
  IsChosen: boolean
  ChosenRank: number
}

// 分类查询参数
export interface CategorySearchParams {
  MallID: number
  IsParent?: boolean
  IsChosen?: boolean
  Status?: number
  ProductSource?: number
  ParentID?: number
  Name?: string
  PageIndex?: number
  PageSize?: number
}