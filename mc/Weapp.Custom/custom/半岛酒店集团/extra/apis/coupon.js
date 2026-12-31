import { customV3BaseUrl } from './apiConfig'
import instance from './instance'

// 券相关接口

/**
 * 查询券列表
 * @param {Object} data - 请求参数
 * @param {string} data.couponName - 券名称（可选）
 * @param {string} data.itemId - 子分类ID（可选）
 * @param {number} data.status - 状态 0-可用券 1-历史券（可选）
 * @returns {Promise}
 * @returns {Object} response
 * @returns {number} response.bizCode - 业务状态码
 * @returns {Array} response.data - 券列表数据
 * @returns {string} response.data[].categoryId - 分类ID
 * @returns {string} response.data[].categoryName - 分类名称
 * @returns {number} response.data[].couponID - 券ID
 * @returns {string} response.data[].couponName - 券名称
 * @returns {string} response.data[].couponYXQ - 券有效期备注
 * @returns {string} response.data[].iconUrl - 图标URL
 * @returns {string} response.data[].itemId - 子分类ID
 * @returns {string} response.data[].itemName - 子分类名称
 * @returns {string} response.data[].regionId - 区域ID
 * @returns {string} response.data[].regionName - 区域名称
 * @returns {number} response.data[].ruleID - 券模版ID
 * @returns {string} response.data[].ruleNo - 券编号
 * @returns {string} response.data[].validityPeriodDesc - 有效期描述
 * @returns {string} response.data[].validityPeriodDescNew - 新有效期描述
 * @returns {string} response.msg - 返回消息
 */
export const queryCouponList = data => instance(`${customV3BaseUrl}/BanDao/queryCouponList`, data, false)

/**
 * 查询分类类型
 * @param {Object} data - 请求参数
 * @returns {Promise}
 * @returns {Object} response
 * @returns {number} response.bizCode - 业务状态码
 * @returns {Array} response.data - 分类类型数据
 * @returns {string} response.data[].categoryCode - 分类编码
 * @returns {string} response.data[].categoryId - 分类ID
 * @returns {string} response.data[].categoryName - 分类名称
 * @returns {Array} response.data[].items - 子分类列表
 * @returns {string} response.data[].items[].itemCode - 子分类编码
 * @returns {string} response.data[].items[].itemId - 子分类ID
 * @returns {string} response.data[].items[].itemName - 子分类名称
 * @returns {string} response.msg - 返回消息
 */
export const getCategoryTypes = data => instance(`${customV3BaseUrl}/BanDao/getCategoryTypes`, data, false)

// 导出所有接口
export default {
  queryCouponList,
  getCategoryTypes,
}