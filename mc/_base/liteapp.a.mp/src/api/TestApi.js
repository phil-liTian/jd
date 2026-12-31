/**
 * 测试接口模块
 * 自动生成的文件，请勿手动修改
 */

import http from '@/utils/request.js';

/**
 * 获取信息
 *
 * @returns {Promise<{m: number, d: {message: string, timestamp: string, version: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {string} return.d.message - 消息内容
 * @returns {string} return.d.timestamp - 时间戳 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.d.version - API版本号
 * @returns {string} return.e - 消息描述
 */
async function getInfo() {
  return http.get('/TestApi/GetInfo/');
}

export default {
  getInfo
};