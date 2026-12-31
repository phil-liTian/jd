export interface CustomerCategorySearch {
  PageIndex: number
  PageSize: number
  Name?: string
  Description?: string
  Status?: number
  MallID?: number
}

export interface CustomerCategoryDomain {
  CustomerCategorys?: any[]
  CustomerCategoryCount?: number
  [key: string]: any
}

export interface CustomerCategoryModel {
  ID?: number
  Name: string
  Description: string
  Status: number
  ParentID?: number
  Rank?: number
  [key: string]: any
}

export interface CustomerCategorysModel {
  CustomerCategoryDomain?: CustomerCategoryDomain
  Page?: string
}

export interface Result {
  Code: number
  Message?: string
  Data?: any
  Exception?: any
}
