import axios from 'axios';

const BASE_URL = '/api/shopping';

/**
 * POST - /api/shopping/MallSummaryReport/OrderDatas
 * 获取商场订单统计数据
 * @param params 查询参数（MallID, StartTime, EndTime）
 * @returns 订单统计响应数据
 */
export const MallSummaryReportOrderDatasAPI = (params: any) => {
  return axios.post(`${BASE_URL}/MallSummaryReport/OrderDatas`, params);
};