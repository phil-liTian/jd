// 商场订单统计相关类型定义

// 订单统计数据
export interface OrderReport {
  OrderUIDCount: number; // 下单人数
  OrderCount: number; // 下单笔数
  OrderTotalPrice: number; // 下单金额
  OrderPayUIDCount: number; // 付款人数
  OrderPayCount: number; // 付款笔数
  OrderPayTotalPrice: number; // 付款金额
  Percent: number; // 付款转换率
}

// 商场报告模型
export interface ShopReportModel {
  ShopReportDomain: {
    OrderReport: OrderReport;
  };
}

// 查询参数
export interface ReportSearchParams {
  MallID: number;
  StartTime?: string;
  EndTime?: string;
}

// 查询响应
export interface ReportResponse {
  ShopReportDomain: {
    OrderReport: OrderReport;
  };
}