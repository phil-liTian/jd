/**
 * 通用组件接口模块
 * 自动生成的文件，请勿手动修改
 */

import http from '@/utils/request.js';

/**
 * 批量保存通用码平台数据
 *
 * @param {Object} data - 请求参数
 * @param {Array<{appId: string, mallId: number, componentId: string, data: Object, updateTime: string}>} data.items - 数据项列表
 * @returns {Promise<{m: number, d: {success: boolean, count: number, message: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {boolean} return.d.success - 是否成功
 * @returns {number} return.d.count - 成功保存的数量
 * @returns {string} return.d.message - 结果消息
 * @returns {string} return.e - 消息描述
 */
async function saveBusinessMiniAppDataList(data) {
  return http.post('/ComponentApi/SaveBusinessMiniAppDataList/', data);
}

/**
 * 保存通用码平台数据
 *
 * @param {Object} data - 请求参数
 * @param {string} data.appId - 小程序AppID
 * @param {number} data.mallId - 项目ID
 * @param {string} data.componentId - 组件ID
 * @param {Object} data.data - 组件数据
 * @returns {Promise<{m: number, d: {success: boolean, id: number, updateTime: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {boolean} return.d.success - 是否成功
 * @returns {number} return.d.id - 数据ID
 * @returns {string} return.d.updateTime - 更新时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function saveBusinessMiniAppData(data) {
  return http.post('/ComponentApi/SaveBusinessMiniAppData/', data);
}

/**
 * 获取通用码平台数据
 *
 * @param {Object} data - 请求参数
 * @param {string} data.appId - 小程序AppID
 * @param {number} data.mallId - 项目ID
 * @param {string} data.componentId - 组件ID
 * @returns {Promise<{m: number, d: {id: number, appId: string, mallId: number, componentId: string, data: Object, updateTime: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.id - 数据ID
 * @returns {string} return.d.appId - 小程序AppID
 * @returns {number} return.d.mallId - 项目ID
 * @returns {string} return.d.componentId - 组件ID
 * @returns {Object} return.d.data - 组件数据
 * @returns {string} return.d.updateTime - 更新时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function getBusinessMiniAppData(data) {
  return http.post('/ComponentApi/GetBusinessMiniAppData/', data);
}

export default {
  saveBusinessMiniAppDataList,
  saveBusinessMiniAppData,
  getBusinessMiniAppData
};