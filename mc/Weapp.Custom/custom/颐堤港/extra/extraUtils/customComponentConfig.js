/* 页面 route -> 配置位置前缀 */
const POSITION_MAP = {
  'views/home/index_c/index': 'home',
  'views/index_c/index': 'mall',
  'views/user/center_c/center': 'center',
}

/* 取当前页面对应的配置位置：home 首页 / mall 电商页 / center 个人中心 */
export function getCurrentPosition () {
  const pages = getCurrentPages()
  const current = pages[pages.length - 1]
  const route = (current && current.route) || ''
  return POSITION_MAP[route] || ''
}

/* 把 'YYYY-MM-DD HH:mm:ss' 转成时间戳，iOS 不识别 '-' 需替换为 '/' */
function toTimestamp (value) {
  if (!value) return 0
  const time = new Date(String(value).replace(/-/g, '/')).getTime()
  return isNaN(time) ? 0 : time
}

/* 单项是否在上下架时间内：未填开始/结束时间视为不限制 */
export function isOnline (item) {
  const now = Date.now()
  const start = toTimestamp(item.startTime)
  const end = toTimestamp(item.endTime)
  if (start && now < start) return false
  if (end && now > end) return false
  return true
}

/* 按上下架时间过滤列表 */
export function filterByOnlineTime (list) {
  return list.filter(isOnline)
}

/* image 存图床相对路径，由 mc-image 补全域名；link 未配置时后台存为空字符串 */
export function normalizeImageItem (item) {
  const { image, link } = item
  return {
    src: image || '',
    url: (link && link.Url) || '',
  }
}

/* 尺寸配置统一转成 rpx 字符串，未配置返回默认值 */
export function toRpx (value, fallback) {
  const num = parseFloat(value)
  return `${!num || isNaN(num) ? fallback : num}rpx`
}
