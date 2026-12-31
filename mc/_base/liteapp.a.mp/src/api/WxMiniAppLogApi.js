/**
 * 小程序异常日志接口模块
 * 自动生成的文件，请勿手动修改
 */

import http from '@/utils/request.js';

/**
 * 获取小程序行为列表
 *
 * @param {Object} data - 请求参数
 * @param {number} [data.pageIndex=1] - 页码
 * @param {number} [data.pageSize=20] - 每页数量
 * @param {string} [data.appId] - 小程序AppID
 * @param {string} [data.startTime] - 开始时间
 * @param {string} [data.endTime] - 结束时间
 * @returns {Promise<{m: number, d: {totalCount: number, items: Array<{id: number, appId: string, userId: string, action: string, pagePath: string, createTime: string}>}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.totalCount - 总记录数
 * @returns {Array<Object>} return.d.items - 行为列表
 * @returns {number} return.d.items[].id - 行为ID
 * @returns {string} return.d.items[].appId - 小程序AppID
 * @returns {string} return.d.items[].userId - 用户ID
 * @returns {string} return.d.items[].action - 行为动作
 * @returns {string} return.d.items[].pagePath - 页面路径
 * @returns {string} return.d.items[].createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function wxMiniAppBehaviers(data) {
  return http.post('/WxMiniAppLogApi/WxMiniAppBehaviers/', data);
}

/**
 * 获取异常信息列表
 *
 * @param {Object} data - 请求参数
 * @param {number} [data.pageIndex=1] - 页码
 * @param {number} [data.pageSize=20] - 每页数量
 * @param {string} [data.appId] - 小程序AppID
 * @param {string} [data.errorType] - 错误类型
 * @param {string} [data.startTime] - 开始时间
 * @param {string} [data.endTime] - 结束时间
 * @returns {Promise<{m: number, d: {totalCount: number, items: Array<{id: number, appId: string, errorType: string, errorMessage: string, stackTrace: string, userId: string, createTime: string}>}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.totalCount - 总记录数
 * @returns {Array<Object>} return.d.items - 异常信息列表
 * @returns {number} return.d.items[].id - 异常ID
 * @returns {string} return.d.items[].appId - 小程序AppID
 * @returns {string} return.d.items[].errorType - 错误类型
 * @returns {string} return.d.items[].errorMessage - 错误信息
 * @returns {string} return.d.items[].stackTrace - 堆栈信息
 * @returns {string} return.d.items[].userId - 用户ID
 * @returns {string} return.d.items[].createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function getWxMiniAppLogs(data) {
  return http.post('/WxMiniAppLogApi/GetWxMiniAppLogs/', data);
}

/**
 * 获取Times日志
 *
 * @param {Object} data - 请求参数
 * @param {number} [data.pageIndex=1] - 页码
 * @param {number} [data.pageSize=20] - 每页数量
 * @param {string} [data.appId] - 小程序AppID
 * @param {string} [data.logLevel] - 日志级别
 * @returns {Promise<{m: number, d: {totalCount: number, items: Array<{id: number, appId: string, logLevel: string, message: string, createTime: string}>}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.totalCount - 总记录数
 * @returns {Array<Object>} return.d.items - 日志列表
 * @returns {number} return.d.items[].id - 日志ID
 * @returns {string} return.d.items[].appId - 小程序AppID
 * @returns {string} return.d.items[].logLevel - 日志级别
 * @returns {string} return.d.items[].message - 日志消息
 * @returns {string} return.d.items[].createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function getTimesLogs(data) {
  return http.post('/WxMiniAppLogApi/GetTimesLogs/', data);
}

export default {
  wxMiniAppBehaviers,
  getWxMiniAppLogs,
  getTimesLogs
};