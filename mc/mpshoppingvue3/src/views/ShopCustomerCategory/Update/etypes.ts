export interface CustomerCategoryModel {
  ID?: number
  Name: string
  Description: string
  Status: number
  ParentID?: number
  Rank?: number
  CreatedOn?: string
}

export interface CustomerCategoryDomain {
  CustomerCategorys?: any[]
  CustomerCategoryCount?: number
}
