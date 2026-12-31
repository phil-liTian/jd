/**
 * 分类项
 */
export interface CategoryItem {
  ID: number
  Name: string
  Picture: string
  ParentID: number
  LinkedID: number
  GroupID: number
  Description: string
  ParentCategoryName?: string
}

/**
 * 获取列表请求参数
 */
export interface GetListParams {
  mallID?: number
  groupID?: number
}

/**
 * 获取列表响应数据
 */
export interface GetListResponse {
  CustomerCategorys?: CategoryItem[]
  ParentCustomerCategorys?: CategoryItem[]
  ChildCustomerCategorys?: CategoryItem[]
}