// 搜索表单类型
export interface SearchForm {
  name?: string
  description?: string
  status?: number
  cType?: number
  parentId?: number
  mallId?: number
  groupId?: number
  type?: number // 1: 商场分类, 2: 猫酷公共库分类, 3: 集团公共库分类
}

// 排序类型
export interface SortModel {
  sortField: string
  sortType: string
  sortCount?: number
}

// 分类项类型 - 后端返回的字段名为大写
export interface CategoryItem {
  ID: number
  Name: string
  Description: string
  Picture: string
  Rank: number
  Status: number
  CType?: number
  IsParent?: boolean
  ParentID: number
  MallID: number
  GroupID: number
  ShopID?: number
  LinkedID: number
  OpenDeliveryChannel?: boolean
  DeliveryChannels?: number[]
  IsSupportJumpOtherUrl?: boolean
  SysfunctionResID?: number
  ProductSource?: number
  IsChosen?: boolean
  ChosenRank?: number
}

// 分类域类型 - 后端返回的完整数据结构
export interface CategoryDomain {
  CustomerCategorys: CategoryItem[]
  ParentCustomerCategorys: CategoryItem[]
  ChildCustomerCategorys: CategoryItem[]
  CustomerCategoryCount: number
}

// 分类表单类型
export interface CategoryForm {
  id?: number
  mallId?: number
  groupId?: number
  name: string
  description: string
  picture: string
  rank: number | string
  status?: number
  cType?: number
  isParent?: boolean
  parentId?: number
  productSource?: number
  openDeliveryChannel?: boolean
  deliveryChannels?: number[]
  isSupportJumpOtherUrl?: boolean
  sysfunctionData?: any
  linkedID?: number
}

// 分类选择弹窗数据类型
export interface CategoryControlData {
  data2: CategoryItem[]
  data: CategoryItem[]
}

// 分页响应类型
export interface PageResponse<T> {
  list: T[]
  total: number
  pageIndex: number
  pageSize: number
}

// 搜索参数类型
export interface CustomerCategorySearchParams {
  Name?: string
  Description?: string
  Status?: number
  IsParent?: boolean
  ParentID?: number
  MallID?: number
  GroupID?: number
  ProductSource?: number
  Type?: number
  PageIndex?: number
  PageSize?: number
  Sort?: SortModel[]
}