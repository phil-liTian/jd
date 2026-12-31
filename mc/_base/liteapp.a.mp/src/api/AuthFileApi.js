/**
 * 认证文件接口模块
 * 自动生成的文件，请勿手动修改
 */

import http from '@/utils/request.js';

/**
 * 获取认证文件列表
 *
 * @param {Object} data - 请求参数
 * @param {number} [data.pageIndex=1] - 页码
 * @param {number} [data.pageSize=20] - 每页数量
 * @param {string} [data.keyword] - 搜索关键字
 * @returns {Promise<{m: number, d: {totalCount: number, items: Array<{id: number, name: string, path: string, type: string, createTime: string, updateTime: string}>}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.totalCount - 总记录数
 * @returns {Array<Object>} return.d.items - 认证文件列表
 * @returns {number} return.d.items[].id - 认证文件ID
 * @returns {string} return.d.items[].name - 认证文件名称
 * @returns {string} return.d.items[].path - 认证文件路径
 * @returns {string} return.d.items[].type - 认证文件类型
 * @returns {string} return.d.items[].createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.d.items[].updateTime - 更新时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function getAuthFileList(data) {
  return http.post('/AuthFileApi/GetAuthFileList/', data);
}

/**
 * 获取认证文件
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 认证文件ID
 * @returns {Promise<{m: number, d: {id: number, name: string, path: string, type: string, createTime: string, updateTime: string, fileSize: number, description: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.id - 认证文件ID
 * @returns {string} return.d.name - 认证文件名称
 * @returns {string} return.d.path - 认证文件路径
 * @returns {string} return.d.type - 认证文件类型
 * @returns {string} return.d.createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.d.updateTime - 更新时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {number} return.d.fileSize - 文件大小 (字节)
 * @returns {string} return.d.description - 文件描述
 * @returns {string} return.e - 消息描述
 */
async function getAuthFile(data) {
  return http.post('/AuthFileApi/GetAuthFile/', data);
}

/**
 * 移除认证文件
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 认证文件ID
 * @returns {Promise<{m: number, d: {success: boolean, deletedId: number, message: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {boolean} return.d.success - 是否删除成功
 * @returns {number} return.d.deletedId - 已删除的认证文件ID
 * @returns {string} return.d.message - 删除结果消息
 * @returns {string} return.e - 消息描述
 */
async function deleteAuthFile(data) {
  return http.post('/AuthFileApi/DeleteAuthFile/', data);
}

/**
 * 添加或修改认证文件
 *
 * @param {Object} data - 请求参数
 * @param {number} [data.id] - 认证文件ID（修改时必填，添加时不需要）
 * @param {string} data.name - 认证文件名称
 * @param {string} data.path - 认证文件路径
 * @param {string} data.type - 认证文件类型
 * @param {string} [data.description] - 文件描述
 * @param {string} [data.remark] - 备注
 * @returns {Promise<{m: number, d: {id: number, success: boolean, message: string, createTime: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.id - 认证文件ID
 * @returns {boolean} return.d.success - 是否操作成功
 * @returns {string} return.d.message - 操作结果消息
 * @returns {string} return.d.createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function addOrUpdateAuthFile(data) {
  return http.post('/AuthFileApi/AddOrUpdateAuthFile/', data);
}

export default {
  getAuthFileList,
  getAuthFile,
  deleteAuthFile,
  addOrUpdateAuthFile
};