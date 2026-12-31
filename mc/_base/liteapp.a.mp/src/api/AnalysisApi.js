/**
 * 数据分析接口模块
 */

import http from '@/utils/request.js';

/**
 * 获取访问分布数据
 *
 * @param {Object} data - 请求参数
 * @param {string} data.AppId - 小程序AppID
 * @param {number} data.DateRangeType - 日期范围类型
 * @param {string} data.BeginDate - 开始日期
 * @param {string} data.EndDate - 结束日期
 * @returns {Promise<{m: number, d: Object, e: string}>} API响应
 * @returns {number} return.m - 状态码
 * @returns {Object} return.d - 访问分布数据
 * @returns {Array} return.d.AccessSourceSessionCnt - 访问来源会话数
 * @returns {Array} return.d.AccessStaytimeInfo - 访问停留时间信息
 * @returns {Array} return.d.AccessDepthInfo - 访问深度信息
 * @returns {string} return.e - 消息描述
 */
async function getVisitDistribution(data) {
  return http.post('/AnalysisApi/GetVisitDistribution/', data);
}

/**
 * 获取访问页面数据
 *
 * @param {Object} data - 请求参数
 * @param {string} data.AppId - 小程序AppID
 * @param {number} data.DateRangeType - 日期范围类型
 * @param {string} data.BeginDate - 开始日期
 * @param {string} data.EndDate - 结束日期
 * @returns {Promise<{m: number, d: Array, e: string}>} API响应
 * @returns {number} return.m - 状态码
 * @returns {Array} return.d - 访问页面数据列表
 * @returns {string} return.e - 消息描述
 */
async function getVisitPage(data) {
  return http.post('/AnalysisApi/GetVisitPage/', data);
}

/**
 * 获取行为分析数据
 *
 * @param {Object} data - 请求参数
 * @param {string} data.AppId - 小程序AppID
 * @param {number} data.DateRangeType - 日期范围类型
 * @param {string} data.BeginDate - 开始日期
 * @param {string} data.EndDate - 结束日期
 * @param {Array} data.IndexList - 指标列表
 * @returns {Promise<{m: number, d: Object, e: string}>} API响应
 * @returns {number} return.m - 状态码
 * @returns {Object} return.d - 行为分析数据
 * @returns {Array} return.d.IndexDataList - 指标数据列表
 * @returns {Array} return.d.DateList - 日期列表
 * @returns {string} return.e - 消息描述
 */
async function getBehaiverAnalysis(data) {
  return http.post('/AnalysisApi/GetBehaiverAnalysis/', data);
}

/**
 * 获取时间行为分析数据
 *
 * @param {Object} data - 请求参数
 * @param {string} data.AppId - 小程序AppID
 * @param {number} data.DateRangeType - 日期范围类型
 * @param {string} data.BeginDate - 开始日期
 * @param {string} data.EndDate - 结束日期
 * @param {Array} data.IndexList - 指标列表
 * @returns {Promise<{m: number, d: Object, e: string}>} API响应
 * @returns {number} return.m - 状态码
 * @returns {Object} return.d - 时间行为分析数据
 * @returns {Array} return.d.IndexDataList - 指标数据列表
 * @returns {Array} return.d.DateList - 日期列表
 * @returns {string} return.e - 消息描述
 */
async function getTimeBehaiverAnalysis(data) {
  return http.post('/AnalysisApi/GetTimeBehaiverAnalysis/', data);
}

export default {
  getVisitDistribution,
  getVisitPage,
  getBehaiverAnalysis,
  getTimeBehaiverAnalysis
};