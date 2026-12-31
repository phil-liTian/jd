export interface ShopSummaryReportSearch {
  PageIndex: number
  PageSize: number
  StartTime?: string
  EndTime?: string
}

export interface ShopSummaryReportModel {
  [key: string]: any
}

export interface OrderDatasResponse {
  Data?: any[]
  Count?: number
}
