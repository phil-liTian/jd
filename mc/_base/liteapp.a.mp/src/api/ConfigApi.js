/**
 * 配置管理接口模块
 * 自动生成的文件，请勿手动修改
 */

import http from '@/utils/request.js';

/**
 * 获取配置列表
 *
 * @param {Object} data - 请求参数
 * @param {number} [data.pageIndex=1] - 页码
 * @param {number} [data.pageSize=20] - 每页数量
 * @param {string} [data.keyword] - 搜索关键字
 * @param {string} [data.configType] - 配置类型
 * @returns {Promise<{m: number, d: {totalCount: number, items: Array<{id: number, name: string, configType: string, content: string, createTime: string, updateTime: string}>}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.totalCount - 总记录数
 * @returns {Array<Object>} return.d.items - 配置列表
 * @returns {number} return.d.items[].id - 配置ID
 * @returns {string} return.d.items[].name - 配置名称
 * @returns {string} return.d.items[].configType - 配置类型
 * @returns {string} return.d.items[].content - 配置内容
 * @returns {string} return.d.items[].createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.d.items[].updateTime - 更新时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function getConfigList(data) {
  return http.post('/ConfigApi/GetConfigList/', data);
}

/**
 * 获取配置
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 配置ID
 * @returns {Promise<{m: number, d: {id: number, name: string, configType: string, content: string, createTime: string, updateTime: string, remark: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.id - 配置ID
 * @returns {string} return.d.name - 配置名称
 * @returns {string} return.d.configType - 配置类型
 * @returns {string} return.d.content - 配置内容
 * @returns {string} return.d.createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.d.updateTime - 更新时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.d.remark - 备注
 * @returns {string} return.e - 消息描述
 */
async function getConfig(data) {
  return http.post('/ConfigApi/GetConfig/', data);
}

/**
 * 删除配置
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 配置ID
 * @returns {Promise<{m: number, d: {success: boolean, deletedId: number, message: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {boolean} return.d.success - 是否删除成功
 * @returns {number} return.d.deletedId - 已删除的配置ID
 * @returns {string} return.d.message - 删除结果消息
 * @returns {string} return.e - 消息描述
 */
async function deleteConfig(data) {
  return http.post('/ConfigApi/DeleteConfig/', data);
}

/**
 * 解析配置文件
 *
 * @param {Object} data - 请求参数
 * @param {string} data.filePath - 配置文件路径
 * @param {string} data.fileType - 文件类型
 * @returns {Promise<{m: number, d: {success: boolean, parsedData: Object, message: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {boolean} return.d.success - 是否解析成功
 * @returns {Object} return.d.parsedData - 解析后的数据
 * @returns {string} return.d.message - 解析结果消息
 * @returns {string} return.e - 消息描述
 */
async function analysisConfig(data) {
  return http.post('/ConfigApi/AnalysisConfig/', data);
}

/**
 * 添加或修改配置
 *
 * @param {Object} data - 请求参数
 * @param {number} [data.id] - 配置ID（修改时必填，添加时不需要）
 * @param {string} data.name - 配置名称
 * @param {string} data.configType - 配置类型
 * @param {string} data.content - 配置内容
 * @param {string} [data.remark] - 备注
 * @returns {Promise<{m: number, d: {id: number, success: boolean, message: string, updateTime: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.id - 配置ID
 * @returns {boolean} return.d.success - 是否操作成功
 * @returns {string} return.d.message - 操作结果消息
 * @returns {string} return.d.updateTime - 更新时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function addOrUpdateConfig(data) {
  return http.post('/ConfigApi/AddOrUpdateConfig/', data);
}

export default {
  getConfigList,
  getConfig,
  deleteConfig,
  analysisConfig,
  addOrUpdateConfig
};