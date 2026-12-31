/**
 * 权限控制接口模块
 * 自动生成的文件，请勿手动修改
 */

import http from '@/utils/request.js';

/**
 * 删除发布人
 *
 * @param {Object} data - 请求参数
 * @param {number} data.userId - 用户ID
 * @param {string} data.projectKey - 项目标识
 * @returns {Promise<{m: number, d: {success: boolean, deletedUserId: number, message: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {boolean} return.d.success - 是否删除成功
 * @returns {number} return.d.deletedUserId - 已删除的用户ID
 * @returns {string} return.d.message - 删除结果消息
 * @returns {string} return.e - 消息描述
 */
async function removeReleasePermissionUser(data) {
  return http.post('/PermissionControlApi/removeReleasePermissionUser/', data);
}

/**
 * 删除所有发布人
 *
 * @param {Object} data - 请求参数
 * @param {string} data.projectKey - 项目标识
 * @returns {Promise<{m: number, d: {success: boolean, count: number, message: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {boolean} return.d.success - 是否删除成功
 * @returns {number} return.d.count - 删除的用户数量
 * @returns {string} return.d.message - 删除结果消息
 * @returns {string} return.e - 消息描述
 */
async function removeReleasePermissionAll(data) {
  return http.post('/PermissionControlApi/removeReleasePermissionAll/', data);
}

/**
 * 获取有发布权限的人
 *
 * @param {Object} data - 请求参数
 * @param {string} data.projectKey - 项目标识
 * @returns {Promise<{m: number, d: {users: Array<{userId: number, userName: string, userEmail: string, addTime: string}>}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {Array<Object>} return.d.users - 有发布权限的用户列表
 * @returns {number} return.d.users[].userId - 用户ID
 * @returns {string} return.d.users[].userName - 用户名
 * @returns {string} return.d.users[].userEmail - 用户邮箱
 * @returns {string} return.d.users[].addTime - 添加时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function getReleasePermission(data) {
  return http.post('/PermissionControlApi/getReleasePermission/', data);
}

/**
 * 添加发布人
 *
 * @param {Object} data - 请求参数
 * @param {number} data.userId - 用户ID
 * @param {string} data.projectKey - 项目标识
 * @returns {Promise<{m: number, d: {success: boolean, addedUserId: number, addTime: string, message: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {boolean} return.d.success - 是否添加成功
 * @returns {number} return.d.addedUserId - 已添加的用户ID
 * @returns {string} return.d.addTime - 添加时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.d.message - 添加结果消息
 * @returns {string} return.e - 消息描述
 */
async function addReleasePermissionUser(data) {
  return http.post('/PermissionControlApi/addReleasePermissionUser/', data);
}

export default {
  removeReleasePermissionUser,
  removeReleasePermissionAll,
  getReleasePermission,
  addReleasePermissionUser
};