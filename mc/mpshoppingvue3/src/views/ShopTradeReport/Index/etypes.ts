export interface ShopTradeReportSearch {
  ShopID?: number
  MallID?: number
  StartTime?: string
  EndTime?: string
}

export interface ShopReportModel {
  categories: string[]
  series: SeriesItem[]
  series1: SeriesItem[]
  series2: SeriesItem[]
}

export interface SeriesItem {
  name: string
  data: number[]
}

export interface ShopTradeReportDomain {
  Reports?: any[]
  Count?: number
  OrderTradeReport?: OrderTradeReportData
  [key: string]: any
}

export interface OrderTradeReportData {
  Dates: string[]
  Orders: number[]
  PayOrders: number[]
  Amounts: number[]
  Percents: number[]
}
