/**
 * 微信小程序代码接口模块
 * 自动生成的文件，请勿手动修改
 */

import http from '@/utils/request.js';

/**
 * 获取小程序码
 *
 * @param {Object} data - 请求参数
 * @param {string} data.appId - 小程序AppID
 * @param {string} [data.path] - 小程序页面路径
 * @param {number} [data.width] - 小程序码宽度
 * @param {boolean} [data.autoColor] - 是否自动配置线条颜色
 * @param {Object} [data.lineColor] - 线条颜色配置
 * @param {number} [data.lineColor.r] - 红色值 (0-255)
 * @param {number} [data.lineColor.g] - 绿色值 (0-255)
 * @param {number} [data.lineColor.b] - 蓝色值 (0-255)
 * @param {boolean} [data.isHyaline] - 是否需要透明底色
 * @returns {Promise<{m: number, d: {codeUrl: string, contentType: string, size: number}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {string} return.d.codeUrl - 小程序码URL
 * @returns {string} return.d.contentType - 内容类型
 * @returns {number} return.d.size - 文件大小 (字节)
 * @returns {string} return.e - 消息描述
 */
async function getCode(data) {
  return http.post('/WxMiniAppCodeApi/GetCode/', data);
}

export default {
  getCode
};