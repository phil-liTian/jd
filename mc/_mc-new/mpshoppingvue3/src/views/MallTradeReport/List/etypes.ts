// 交易趋势报表相关类型定义

// 查询参数
export interface TradeReportSearchParams {
  MallID: number;
  StartTime?: string;
  EndTime?: string;
}

// 图表系列数据
export interface ChartSeries {
  name: string;
  data: number[];
}

// 交易趋势响应
export interface TradeReportResponse {
  categories: string[];
  series: ChartSeries[];
  series1: ChartSeries[];
  series2: ChartSeries[];
}

// 导出响应
export interface ExportResponse {
  Code: number;
  Message: string;
}