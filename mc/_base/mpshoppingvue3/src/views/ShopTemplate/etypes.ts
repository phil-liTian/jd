export interface ActivitySearch {
  PageIndex: number
  PageSize: number
  Name?: string
  Status?: number
}

export interface ActivityModel {
  ID: number
  Name: string
  ImageURL: string
  LinkURL?: string
  Sort: number
  StartTime?: string
  EndTime?: string
  Status: number
  [key: string]: any
}

export interface ActivityListResponse {
  Activities?: ActivityModel[]
  Count?: number
}

export interface FocusPhotoModel {
  ID: number
  ImageURL: string
  LinkURL?: string
  Sort: number
  [key: string]: any
}

export interface FocusPhotoListResponse {
  Photos?: FocusPhotoModel[]
  Count?: number
}
