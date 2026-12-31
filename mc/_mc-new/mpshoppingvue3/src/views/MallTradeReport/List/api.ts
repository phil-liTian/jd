import request from '@/utils/request';

/**
 * POST - /api/shopping/MallTradeReport/TradeReport
 * 获取交易趋势数据
 * @param params 查询参数（MallID, StartTime, EndTime）
 * @returns 交易趋势响应数据（包含 categories, series, series1, series2）
 */
export function MallTradeReportTradeReportAPI(params: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Report/MallTradeReport',
    method: 'post',
    data: params,
  });
}

/**
 * POST - /api/shopping/MallTradeReport/TradeReportExport
 * 导出交易趋势 Excel
 * @param params 导出参数（MallID, StartTime, EndTime）
 * @returns 导出响应
 */
export function MallTradeReportTradeReportExportAPI(params: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Report/MallTradeReportExport',
    method: 'post',
    data: params,
  });
}