/**
 * 插件接口模块
 * 自动生成的文件，请勿手动修改
 */

import http from '@/utils/request.js';

/**
 * 修改插件
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 插件ID
 * @param {string} data.name - 插件名称
 * @param {string} data.appId - 插件AppID
 * @param {string} data.version - 插件版本
 * @param {string} [data.description] - 插件描述
 * @returns {Promise<{m: number, d: {id: number, success: boolean, message: string, updateTime: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.id - 插件ID
 * @returns {boolean} return.d.success - 是否修改成功
 * @returns {string} return.d.message - 修改结果消息
 * @returns {string} return.d.updateTime - 更新时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function updatePlugin(data) {
  return http.post('/PluginApi/UpdatePlugin/', data);
}

/**
 * 获取插件列表
 *
 * @param {Object} data - 请求参数
 * @param {number} [data.pageIndex=1] - 页码
 * @param {number} [data.pageSize=20] - 每页数量
 * @param {string} [data.keyword] - 搜索关键字
 * @returns {Promise<{m: number, d: {totalCount: number, items: Array<{id: number, name: string, appId: string, version: string, status: number, createTime: string, updateTime: string}>}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.totalCount - 总记录数
 * @returns {Array<Object>} return.d.items - 插件列表
 * @returns {number} return.d.items[].id - 插件ID
 * @returns {string} return.d.items[].name - 插件名称
 * @returns {string} return.d.items[].appId - 插件AppID
 * @returns {string} return.d.items[].version - 插件版本
 * @returns {number} return.d.items[].status - 插件状态 (0:禁用, 1:启用)
 * @returns {string} return.d.items[].createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.d.items[].updateTime - 更新时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function getPlugines(data) {
  return http.post('/PluginApi/GetPlugines/', data);
}

/**
 * 获取插件详情
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 插件ID
 * @returns {Promise<{m: number, d: {id: number, name: string, appId: string, version: string, description: string, status: number, createTime: string, updateTime: string, configData: Object}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.id - 插件ID
 * @returns {string} return.d.name - 插件名称
 * @returns {string} return.d.appId - 插件AppID
 * @returns {string} return.d.version - 插件版本
 * @returns {string} return.d.description - 插件描述
 * @returns {number} return.d.status - 插件状态 (0:禁用, 1:启用)
 * @returns {string} return.d.createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.d.updateTime - 更新时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {Object} return.d.configData - 配置数据
 * @returns {string} return.e - 消息描述
 */
async function getPlugin(data) {
  return http.post('/PluginApi/GetPlugin/', data);
}

/**
 * 添加插件
 *
 * @param {Object} data - 请求参数
 * @param {string} data.name - 插件名称
 * @param {string} data.appId - 插件AppID
 * @param {string} data.version - 插件版本
 * @param {string} [data.description] - 插件描述
 * @param {Object} [data.configData] - 配置数据
 * @returns {Promise<{m: number, d: {id: number, success: boolean, message: string, createTime: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.id - 插件ID
 * @returns {boolean} return.d.success - 是否添加成功
 * @returns {string} return.d.message - 添加结果消息
 * @returns {string} return.d.createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function addPlugin(data) {
  return http.post('/PluginApi/AddPlugin/', data);
}

export default {
  updatePlugin,
  getPlugines,
  getPlugin,
  addPlugin
};