import instance from './instance'
import {customV3BaseUrl, customV3Options} from './apiConfig'


/**
 * 获取保级金额
 * @param {Object} data - 请求参数
 * @returns {Promise} 返回保级金额信息
 * @returns {number} returns.bizCode - 业务状态码
 * @returns {Object} returns.data - 数据对象
 * @returns {number} returns.data.amount - 当前金额
 * @returns {number} returns.data.relegationAmount - 保级金额
 * @returns {string} returns.msg - 返回消息
 */
export const getRelegationDiffAmount = data => {
  return instance(`${customV3BaseUrl}/WTH/GetRelegationDiffAmount`, data, false, customV3Options)
}

/**
 * 获取升级进度
 * @param {Object} data - 请求参数
 * @returns {Promise} 返回升级进度信息
 * @returns {number} returns.bizCode - 业务状态码
 * @returns {Object} returns.data - 数据对象
 * @returns {number} returns.data.monthAmount - 月消费金额
 * @returns {number} returns.data.dayAmount - 日消费金额
 * @returns {number} returns.data.yearAmount - 年消费金额
 * @returns {Array} returns.data.list - 升级进度列表
 * @returns {string} returns.msg - 返回消息
 */
export const getUpgradeProgress = data => {
  return instance(`${customV3BaseUrl}/WTH/GetUpgradeProgress`, data, false, customV3Options)
}

/**
 * 获取清零积分
 * @param {Object} data - 请求参数
 * @returns {Promise} 返回清零积分信息
 * @returns {number} returns.bizCode - 业务状态码
 * @returns {Object} returns.data - 数据对象
 * @returns {number} returns.data.Bonus - 清零积分
 * @returns {string} returns.data.ClearTime - 清零积分时间
 * @returns {string} returns.data.RealClearTime - 实际清零时间
 * @returns {string} returns.msg - 返回消息
 */
export const getUserExpiredBouns = data => {
  return instance(`${customV3BaseUrl}/WTH/GetUserExpiredBouns`, data, false, customV3Options)
}
