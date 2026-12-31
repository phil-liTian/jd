/**
 * componentsconfig 配置读取侧的通用工具。
 *
 * toTimestamp 不在此重复实现 —— 活动模式与上下架时间用的是同一套时间解析，
 * 统一从 activityMode.js re-export，避免两份实现各自演化。
 */

import { toTimestamp } from './activityMode'

export { toTimestamp }

/* 页面 route → 配置位置前缀 */
const POSITION_MAP = {
  'views/home/index_c/index': 'home',
  'views/user/center_c/index': 'center',
}

/* 取当前页面对应的配置位置 */
export function getCurrentPosition () {
  const pages = getCurrentPages()
  const current = pages[pages.length - 1]
  const route = (current && current.route) || ''
  return POSITION_MAP[route] || ''
}

/* 单项是否在上下架时间内：未填开始/结束时间视为不限制 */
export function isOnline (item) {
  if (!item) return false
  const now = Date.now()
  const start = toTimestamp(item.startTime)
  const end = toTimestamp(item.endTime)
  if (start && now < start) return false
  if (end && now > end) return false
  return true
}

/* 按上下架时间过滤列表 */
export function filterByOnlineTime (list) {
  return toArray(list).filter(isOnline)
}

/**
 * 后台 list 类型可能返回 null / 对象 / 数组，统一成数组。
 * 读取侧一律先过这层，组件内不再各自判空。
 */
export function toArray (value) {
  if (Array.isArray(value)) return value
  if (value === null || value === undefined || value === '') return []
  return [value]
}

/**
 * 按 sort 升序，缺省值视为 0；原数组不变。
 * sort 相同的保持后台原始顺序（Array.prototype.sort 在小程序环境稳定）。
 */
export function sortBySort (list) {
  return toArray(list)
    .slice()
    .sort((a, b) => (Number(a && a.sort) || 0) - (Number(b && b.sort) || 0))
}

/**
 * link 类型未配置时后台存 null 或空对象，统一取出 Url 字符串。
 * @returns {string} 没有链接时返回空串
 */
export function extractLinkUrl (link) {
  return (link && link.Url) || ''
}

/* 尺寸配置统一转成 rpx 字符串，未配置返回默认值 */
export function toRpx (value, fallback) {
  const num = parseFloat(value)
  return `${!num || isNaN(num) ? fallback : num}rpx`
}
