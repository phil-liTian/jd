export interface SearchForm {
  MallID: number
  OrderNo: string
  StartTime: string
  EndTime: string
  pageIndex: number
  pageSize: number
}

export interface OrderRecordedItem {
  ID: number
  OrderNo: string
  InterFaceJson: string
  InterFaceMsg: string
  CreateTime: string
  UpdateTime: string
  VerifyStatus: string
}

export interface OrderRecordedListResponse {
  OrderRecordedList: OrderRecordedItem[]
  Page: string
}