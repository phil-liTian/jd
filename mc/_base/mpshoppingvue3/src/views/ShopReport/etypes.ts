// 搜索参数
export interface ShopReportSearch {
  MallID?: number
  ShopID?: number
  StartTime?: string
  EndTime?: string
  ReportType?: string
  PageIndex?: number
  PageSize?: number
}

// 订单状态报表项
export interface OrderStatusReport {
  Name: string // 订单状态名称
  Count: number // 数量
  Price: number // 金额
  Rate: number // 百分比（用于图表）
}

// 商品销售报表项
export interface ProductReport {
  Name: string // 产品名称
  Pirce: number // 金额
  Quantity: number // 数量
}

// 报表数据域
export interface ShopReportDomain {
  OrderStatusReports?: OrderStatusReport[] // 订单状态报表列表
  ProductReports?: ProductReport[] // 商品销售报表列表
  Count?: number
  [key: string]: any
}

// 订单状态报表响应（图表用）
export interface OrderStatusChartResponse {
  name: string
  y: number
}

// 商品销售报表响应（图表用）
export type OrderProductChartResponse = [string, number][]
