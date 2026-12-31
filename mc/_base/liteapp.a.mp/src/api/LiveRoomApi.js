/**
 * 直播间接口模块
 * 自动生成的文件，请勿手动修改
 */

import http from '@/utils/request.js';

/**
 * 直播间分页列表
 *
 * @param {Object} data - 请求参数
 * @param {number} [data.pageIndex=1] - 页码
 * @param {number} [data.pageSize=20] - 每页数量
 * @param {string} [data.keyword] - 搜索关键字
 * @param {number} [data.mallId] - 项目ID
 * @returns {Promise<{m: number, d: {totalCount: number, items: Array<{id: number, name: string, roomId: string, status: number, startTime: string, endTime: string, createTime: string}>}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.totalCount - 总记录数
 * @returns {Array<Object>} return.d.items - 直播间列表
 * @returns {number} return.d.items[].id - 直播间ID
 * @returns {string} return.d.items[].name - 直播间名称
 * @returns {string} return.d.items[].roomId - 直播间RoomID
 * @returns {number} return.d.items[].status - 直播状态 (0:未开始, 1:直播中, 2:已结束)
 * @returns {string} return.d.items[].startTime - 开始时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.d.items[].endTime - 结束时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.d.items[].createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function pageList(data) {
  return http.post('/LiveRoomApi/PageList/', data);
}

/**
 * 创建直播间
 *
 * @param {Object} data - 请求参数
 * @param {string} data.name - 直播间名称
 * @param {string} data.roomId - 直播间RoomID
 * @param {number} data.mallId - 项目ID
 * @param {string} data.coverImage - 封面图片URL
 * @param {string} data.startTime - 开始时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @param {string} data.endTime - 结束时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @param {string} [data.description] - 直播描述
 * @returns {Promise<{m: number, d: {id: number, success: boolean, message: string, createTime: string}, e: string}>} API响应
 * @returns {number} return.m - 状态码 (200表示成功)
 * @returns {Object} return.d - 返回数据
 * @returns {number} return.d.id - 直播间ID
 * @returns {boolean} return.d.success - 是否创建成功
 * @returns {string} return.d.message - 创建结果消息
 * @returns {string} return.d.createTime - 创建时间 (格式: YYYY-MM-DD HH:mm:ss)
 * @returns {string} return.e - 消息描述
 */
async function addLiveInfo(data) {
  return http.post('/LiveRoomApi/AddLiveInfo/', data);
}

export default {
  pageList,
  addLiveInfo
};