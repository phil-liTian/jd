import {request} from '@/utils/request'
import {createThrottledApi} from '@/utils/apiThrottle'

const baseUrlv3 = process.env.VUE_APP_CustomV3

/**
 * 自定义页面配置相关API接口
 * 包含配置管理功能 分类13832
 */

/**
 * 获取配置
 * @param {Object} data - 获取配置参数
 * @param {string} data.key - 配置键
 * @returns {Promise} 返回配置信息
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 业务信息
 * @returns {Object} data - 业务结果
 * @returns {number} data.id - ID
 * @returns {number} data.mallId - 商场ID
 * @returns {string} data.key - 配置键
 * @returns {string} data.keyName - 配置键名称
 * @returns {string} data.keyDescription - 配置键描述
 * @returns {string} data.configItemsJson - 配置项JSON
 * @returns {string} data.configValuesJson - 配置值JSON
 * @returns {string} data.permissionPoint - 权限点
 */
export function getConfig(data) {
  return request({
    url: `${baseUrlv3}/CustomPage/getConfig`,
    method: 'post',
    data
  })
}

/**
 * 保存配置
 * @param {Object} data - 保存配置参数
 * @param {string} data.key - 配置键
 * @param {string} data.keyName - 配置键名称
 * @param {string} data.keyDescription - 配置键描述
 * @param {string} data.configItemsJson - 配置项JSON
 * @param {string} data.configValuesJson - 配置值JSON
 * @param {string} data.permissionPoint - 权限点
 * @returns {Promise} 返回保存结果
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 业务信息
 * @returns {boolean} data - 业务结果
 */
export function saveConfig(data) {
  return request({
    url: `${baseUrlv3}/CustomPage/saveConfig`,
    method: 'post',
    data
  })
}

/**
 * 获取值
 * @param {Object} data - 获取值参数
 * @param {string} data.key - 配置键
 * @returns {Promise} 返回值信息
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 业务信息
 * @returns {Object} data - 业务结果
 * @returns {number} data.id - ID
 * @returns {number} data.mallId - 商场ID
 * @returns {string} data.key - 配置键
 * @returns {string} data.keyName - 配置键名称
 * @returns {string} data.keyDescription - 配置键描述
 * @returns {string} data.configItemsJson - 配置项JSON
 * @returns {string} data.configValuesJson - 配置值JSON
 * @returns {string} data.permissionPoint - 权限点
 */
export function getValue(data) {
  return request({
    url: `${baseUrlv3}/CustomPage/getValue`,
    method: 'post',
    data
  })
}

/**
 * 保存值
 * @param {Object} data - 保存值参数
 * @param {string} data.key - 配置键
 * @param {string} data.configValuesJson - 配置值JSON
 * @returns {Promise} 返回保存结果
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 业务信息
 * @returns {boolean} data - 业务结果
 */
export function saveValue(data) {
  return request({
    url: `${baseUrlv3}/CustomPage/saveValue`,
    method: 'post',
    data
  })
}

/**
 * 获取配置列表
 * @param {Object} data - 获取配置列表参数
 * @param {string} data.key - 配置键（可选，用于搜索）
 * @param {string} data.keyName - 配置名称（可选，用于搜索）
 * @param {number} data.pageIndex - 页索引，从1开始，默认1
 * @param {number} data.pageSize - 每页数量，默认10
 * @returns {Promise} 返回配置列表
 * @returns {number} bizCode - 业务状态码
 * @returns {string} msg - 业务信息
 * @returns {Object} data - 业务结果
 * @returns {number} data.pageIndex - 页索引
 * @returns {number} data.pageSize - 页大小
 * @returns {number} data.totalCount - 数据总行数
 * @returns {Array} data.data - 配置列表
 * @returns {number} data.data[].id - ID
 * @returns {number} data.data[].mallId - 商场ID
 * @returns {string} data.data[].key - 配置键
 * @returns {string} data.data[].keyName - 配置键名称
 * @returns {string} data.data[].keyDescription - 配置键描述
 * @returns {string} data.data[].configItemsJson - 配置项JSON
 * @returns {string} data.data[].configValuesJson - 配置值JSON
 * @returns {string} data.data[].permissionPoint - 权限点
 */
export function getConfigList(data) {
  return request({
    url: `${baseUrlv3}/CustomPage/getConfigList`,
    method: 'post',
    data
  })
}