export interface StandardTemplateUseSearch {
  PageIndex: number
  PageSize: number
  Name?: string
  Status?: number
}

export interface StandardTemplateUseModel {
  ID: number
  Name: string
  PhotoURL: string
  CategoryID?: number
  CategoryName?: string
  Sort: number
  Status: number
  CreatedOn?: string
  UpdatedOn?: string
  [key: string]: any
}

export interface StandardTemplateUseResponse {
  Templates?: StandardTemplateUseModel[]
  Count?: number
}
