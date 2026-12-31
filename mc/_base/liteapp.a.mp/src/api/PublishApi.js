/**
 * 发布接口模块
 */

import http from '@/utils/request.js';

/**
 * 获取发布信息
 *
 * @param {Object} data - 请求参数
 * @param {number} data.PublishId - 发布ID
 * @returns {Promise<{m: number, d: Object, e: string}>} API响应
 * @returns {number} return.m - 状态码
 * @returns {Object} return.d - 发布信息
 * @returns {boolean} return.d.IsFinished - 是否完成
 * @returns {Object} return.d.Record - 发布记录
 * @returns {string} return.e - 消息描述
 */
async function getPublish(data) {
  return http.post('/PublishApi/GetPublish/', data);
}

/**
 * 获取是否可以发布
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {canRelease: boolean}, e: string}>} API响应
 * @returns {number} return.m - 状态码
 * @returns {Object} return.d - 返回数据
 * @returns {boolean} return.d.canRelease - 是否可以发布
 * @returns {string} return.e - 消息描述
 */
async function getIsCanRelease(data) {
  return http.post('/PublishApi/GetIsCanRelease/', data);
}

/**
 * 获取配置内容
 *
 * @param {Object} data - 请求参数
 * @param {string} data.ConfigFileName - 配置文件名
 * @returns {Promise<{m: number, d: Object, e: string}>} API响应
 * @returns {number} return.m - 状态码
 * @returns {Object} return.d - 配置内容
 * @returns {string} return.d.TestContent - 测试环境内容
 * @returns {string} return.d.ProductContent - 生产环境内容
 * @returns {string} return.e - 消息描述
 */
async function getConfigContent(data) {
  return http.post('/PublishApi/GetConfigContent/', data);
}

/**
 * 更新配置内容
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 * @returns {number} return.m - 状态码
 * @returns {Object} return.d - 返回数据
 * @returns {boolean} return.d.success - 是否成功
 * @returns {string} return.e - 消息描述
 */
async function updateConfigContent(data) {
  return http.post('/PublishApi/UpdateConfigContent/', data);
}

/**
 * 获取发布信息
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Object, e: string}>} API响应
 * @returns {number} return.m - 状态码
 * @returns {Object} return.d - 发布信息
 * @returns {string} return.d.LastSubmitVersion - 上次提交版本
 * @returns {Array} return.d.Branches - 分支列表
 * @returns {Array} return.d.CustomBranches - 自定义分支列表
 * @returns {string} return.e - 消息描述
 */
async function getReleaseInfo(data) {
  return http.post('/PublishApi/GetReleaseInfo/', data);
}

/**
 * 确认发布
 *
 * @param {Object} data - 请求参数
 * @param {string} data.StandardBranch - 标准分支
 * @param {string} data.Version - 版本号
 * @param {string} data.Desc - 描述
 * @param {number} data.ReleaseType - 发布类型
 * @param {string} data.DevToolPort - 开发者工具端口
 * @param {Array} data.Plugins - 插件列表
 * @returns {Promise<{m: number, d: number, e: string}>} API响应
 * @returns {number} return.m - 状态码
 * @returns {number} return.d - 发布ID
 * @returns {string} return.e - 消息描述
 */
async function sureRelease(data) {
  return http.post('/PublishApi/SureRelease/', data);
}

/**
 * 获取发布列表
 *
 * @param {Object} data - 请求参数
 * @param {number} data.PageIndex - 页码
 * @param {number} data.PageSize - 每页数量
 * @returns {Promise<{m: number, d: Object, e: string}>} API响应
 * @returns {number} return.m - 状态码
 * @returns {Object} return.d - 返回数据
 * @returns {Array} return.d.Items - 发布列表
 * @returns {number} return.d.TotalCount - 总数
 * @returns {string} return.e - 消息描述
 */
async function getPublishList(data) {
  return http.post('/PublishApi/GetPublishList/', data);
}

/**
 * 上传代码
 *
 * @param {Object} data - 请求参数
 * @param {number} data.PublishId - 发布ID
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 * @returns {number} return.m - 状态码
 * @returns {Object} return.d - 返回数据
 * @returns {boolean} return.d.success - 是否成功
 * @returns {string} return.e - 消息描述
 */
async function uploadCode(data) {
  return http.post('/PublishApi/UploadCode/', data);
}

/**
 * 登录微信开发者工具
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Object, e: string}>} API响应
 * @returns {number} return.m - 状态码
 * @returns {Object} return.d - 登录信息
 * @returns {string} return.d.Base64LoginCode - Base64登录二维码
 * @returns {string} return.d.LoginDevToolPort - 登录端口
 * @returns {string} return.e - 消息描述
 */
async function loginWechatDevTool(data) {
  return http.post('/PublishApi/LoginWechatDevTool/', data);
}

/**
 * 确认登录微信开发者工具
 *
 * @param {Object} data - 请求参数
 * @param {number} data.LoginDevToolPort - 登录端口
 * @param {number} data.PublishId - 发布ID
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 * @returns {number} return.m - 状态码
 * @returns {Object} return.d - 返回数据
 * @returns {boolean} return.d.success - 是否成功
 * @returns {string} return.e - 消息描述
 */
async function sureLoginWechatDevTool(data) {
  return http.post('/PublishApi/SureLoginWechatDevTool/', data);
}

export default {
  getPublish,
  getIsCanRelease,
  getConfigContent,
  updateConfigContent,
  getReleaseInfo,
  sureRelease,
  getPublishList,
  uploadCode,
  loginWechatDevTool,
  sureLoginWechatDevTool
};