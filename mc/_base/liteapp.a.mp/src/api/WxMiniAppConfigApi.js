/**
 * 微信小程序配置接口模块
 * 自动生成的文件，请勿手动修改
 */

import http from '@/utils/request.js';

/**
 * 修改是否开启获取token
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 配置ID
 * @param {boolean} data.isCanGetToken - 是否可以获取token
 * @returns {Promise<{m: number, d: {success: boolean, message: string, updateTime: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {boolean} return.d.success - 是否修改成功
 * @returns {string} return.d.message - 修改结果消息
 * @returns {string} return.d.updateTime - 更新时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function updateIsCanGetToken(data) {
  return http.post('/WxMiniAppConfigApi/UpdateIsCanGetToken/', data);
}

/**
 * 获取配置列表
 *
 * @param {Object} data - 请求参数
 * @param {number} [data.pageIndex=1] - 页码
 * @param {number} [data.pageSize=20] - 每页数量
 * @param {string} [data.keyword] - 搜索关键字
 * @returns {Promise<{m: number, d: {totalCount: number, items: Array<{id: number, appName: string, appId: string, mallId: number, isCanGetToken: boolean, createTime: string, updateTime: string}>}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.totalCount - 总记录数
 * @returns {Array<Object>} return.d.items - 配置列表
 * @returns {number} return.d.items[].id - 配置ID
 * @returns {string} return.d.items[].appName - 小程序名称
 * @returns {string} return.d.items[].appId - 小程序AppID
 * @returns {number} return.d.items[].mallId - 项目ID
 * @returns {boolean} return.d.items[].isCanGetToken - 是否可以获取token
 * @returns {string} return.d.items[].createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.d.items[].updateTime - 更新时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function getWxMiniAppConfigList(data) {
  return http.post('/WxMiniAppConfigApi/GetWxMiniAppConfigList/', data);
}

/**
 * 获取配置
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 配置ID
 * @returns {Promise<{m: number, d: {id: number, appName: string, appId: string, mallId: number, appSecret: string, isCanGetToken: boolean, createTime: string, updateTime: string, configData: Object}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.id - 配置ID
 * @returns {string} return.d.appName - 小程序名称
 * @returns {string} return.d.appId - 小程序AppID
 * @returns {number} return.d.mallId - 项目ID
 * @returns {string} return.d.appSecret - 小程序密钥
 * @returns {boolean} return.d.isCanGetToken - 是否可以获取token
 * @returns {string} return.d.createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.d.updateTime - 更新时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {Object} return.d.configData - 配置数据
 * @returns {string} return.e - 消息描述
 */
async function getWxMiniAppConfig(data) {
  return http.post('/WxMiniAppConfigApi/GetWxMiniAppConfig/', data);
}

/**
 * 验证密钥
 *
 * @param {Object} data - 请求参数
 * @param {string} data.appId - 小程序AppID
 * @param {string} data.appSecret - 小程序密钥
 * @returns {Promise<{m: number, d: {isValid: boolean, message: string, checkTime: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {boolean} return.d.isValid - 密钥是否有效
 * @returns {string} return.d.message - 验证结果消息
 * @returns {string} return.d.checkTime - 验证时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function getAppSecrectIsValidate(data) {
  return http.post('/WxMiniAppConfigApi/GetAppSecrectIsValidate/', data);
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
async function deleteWxMiniConfig(data) {
  return http.post('/WxMiniAppConfigApi/DeleteWxMiniConfig/', data);
}

/**
 * 添加或修改配置
 *
 * @param {Object} data - 请求参数
 * @param {number} [data.id] - 配置ID（修改时必填，添加时不需要）
 * @param {string} data.appName - 小程序名称
 * @param {string} data.appId - 小程序AppID
 * @param {number} data.mallId - 项目ID
 * @param {string} data.appSecret - 小程序密钥
 * @param {boolean} [data.isCanGetToken] - 是否可以获取token
 * @param {Object} [data.configData] - 配置数据
 * @returns {Promise<{m: number, d: {id: number, success: boolean, message: string, updateTime: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.id - 配置ID
 * @returns {boolean} return.d.success - 是否操作成功
 * @returns {string} return.d.message - 操作结果消息
 * @returns {string} return.d.updateTime - 更新时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function addOrUpdateWxMiniAppConfig(data) {
  return http.post('/WxMiniAppConfigApi/AddOrUpdateWxMiniAppConfig/', data);
}

export default {
  updateIsCanGetToken,
  getWxMiniAppConfigList,
  getWxMiniAppConfig,
  getAppSecrectIsValidate,
  deleteWxMiniConfig,
  addOrUpdateWxMiniAppConfig
};