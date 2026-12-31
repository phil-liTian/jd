/**
 * 通用域名接口模块
 * 自动生成的文件，请勿手动修改
 */

import http from '@/utils/request.js';

/**
 * 获取通用域名信息列表
 *
 * @returns {Promise<{m: number, d: {domains: Array<{id: number, domain: string, type: number, status: number, createTime: string, updateTime: string}>}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {Array<Object>} return.d.domains - 通用域名列表
 * @returns {number} return.d.domains[].id - 域名ID
 * @returns {string} return.d.domains[].domain - 域名
 * @returns {number} return.d.domains[].type - 域名类型
 * @returns {number} return.d.domains[].status - 域名状态 (0:禁用, 1:启用)
 * @returns {string} return.d.domains[].createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.d.domains[].updateTime - 更新时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function getCommonDomaines() {
  return http.post('/WxMiniAppCommonDomainApi/GetCommonDomaines');
}

/**
 * 删除通用域名
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 域名ID
 * @returns {Promise<{m: number, d: {success: boolean, deletedId: number, message: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {boolean} return.d.success - 是否删除成功
 * @returns {number} return.d.deletedId - 已删除的域名ID
 * @returns {string} return.d.message - 删除结果消息
 * @returns {string} return.e - 消息描述
 */
async function deleteCommonDomain(data) {
  return http.post('/WxMiniAppCommonDomainApi/DeleteCommonDomain/', data);
}

/**
 * 添加通用域名
 *
 * @param {Object} data - 请求参数
 * @param {string} data.domain - 域名
 * @param {number} data.type - 域名类型
 * @returns {Promise<{m: number, d: {id: number, success: boolean, message: string, createTime: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.id - 域名ID
 * @returns {boolean} return.d.success - 是否添加成功
 * @returns {string} return.d.message - 添加结果消息
 * @returns {string} return.d.createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function addCommonDomain(data) {
  return http.post('/WxMiniAppCommonDomainApi/AddCommonDomain/', data);
}

export default {
  getCommonDomaines,
  deleteCommonDomain,
  addCommonDomain
};