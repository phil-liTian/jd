/**
 *  API模块
 * 自动生成的文件，请勿手动修改
 */

import http from '@/utils/request.js';

/**
 * 测试接口
 *
 * @returns {Promise<Object>} API响应
 */
async test(data) {
  return http.get('/test/invoke');
}
