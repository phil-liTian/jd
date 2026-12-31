/**
 * 页面路径映射接口模块
 * 自动生成的文件，请勿手动修改
 */

import http from '@/utils/request.js';

/**
 * 修改路径映射
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 映射ID
 * @param {string} data.sourcePath - 源路径
 * @param {string} data.targetPath - 目标路径
 * @returns {Promise<{m: number, d: {id: number, success: boolean, message: string, updateTime: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.id - 映射ID
 * @returns {boolean} return.d.success - 是否修改成功
 * @returns {string} return.d.message - 修改结果消息
 * @returns {string} return.d.updateTime - 更新时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function updateMiniAppPathMapping(data) {
  return http.post('/WxMiniAppPagePathMappingApi/UpdateMiniAppPathMapping/', data);
}

/**
 * 获取路径映射列表
 *
 * @param {Object} data - 请求参数
 * @param {number} [data.pageIndex=1] - 页码
 * @param {number} [data.pageSize=20] - 每页数量
 * @param {string} [data.appId] - 小程序AppID
 * @returns {Promise<{m: number, d: {totalCount: number, items: Array<{id: number, appId: string, sourcePath: string, targetPath: string, createTime: string, updateTime: string}>}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.totalCount - 总记录数
 * @returns {Array<Object>} return.d.items - 路径映射列表
 * @returns {number} return.d.items[].id - 映射ID
 * @returns {string} return.d.items[].appId - 小程序AppID
 * @returns {string} return.d.items[].sourcePath - 源路径
 * @returns {string} return.d.items[].targetPath - 目标路径
 * @returns {string} return.d.items[].createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.d.items[].updateTime - 更新时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function getWxMiniAppPathMappings(data) {
  return http.post('/WxMiniAppPagePathMappingApi/GetWxMiniAppPathMappings/', data);
}

/**
 * 获取路径映射详情
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 映射ID
 * @returns {Promise<{m: number, d: {id: number, appId: string, sourcePath: string, targetPath: string, createTime: string, updateTime: string, remark: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.id - 映射ID
 * @returns {string} return.d.appId - 小程序AppID
 * @returns {string} return.d.sourcePath - 源路径
 * @returns {string} return.d.targetPath - 目标路径
 * @returns {string} return.d.createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.d.updateTime - 更新时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.d.remark - 备注
 * @returns {string} return.e - 消息描述
 */
async function getWxMiniAppPagePathing(data) {
  return http.post('/WxMiniAppPagePathMappingApi/GetWxMiniAppPagePathing/', data);
}

/**
 * 删除路径映射
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 映射ID
 * @returns {Promise<{m: number, d: {success: boolean, deletedId: number, message: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {boolean} return.d.success - 是否删除成功
 * @returns {number} return.d.deletedId - 已删除的映射ID
 * @returns {string} return.d.message - 删除结果消息
 * @returns {string} return.e - 消息描述
 */
async function deleteMiniAppPathMapping(data) {
  return http.post('/WxMiniAppPagePathMappingApi/DeleteMiniAppPathMapping/', data);
}

/**
 * 添加路径映射
 *
 * @param {Object} data - 请求参数
 * @param {string} data.appId - 小程序AppID
 * @param {string} data.sourcePath - 源路径
 * @param {string} data.targetPath - 目标路径
 * @param {string} [data.remark] - 备注
 * @returns {Promise<{m: number, d: {id: number, success: boolean, message: string, createTime: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.id - 映射ID
 * @returns {boolean} return.d.success - 是否添加成功
 * @returns {string} return.d.message - 添加结果消息
 * @returns {string} return.d.createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function addLiteAppPathMapping(data) {
  return http.post('/WxMiniAppPagePathMappingApi/AddLiteAppPathMapping/', data);
}

export default {
  updateMiniAppPathMapping,
  getWxMiniAppPathMappings,
  getWxMiniAppPagePathing,
  deleteMiniAppPathMapping,
  addLiteAppPathMapping
};