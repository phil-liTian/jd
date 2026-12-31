// ============================================================
// 系统级常量
// 规范：不会随业务变化的固定配置值，命名使用 UPPER_SNAKE_CASE
// ============================================================

/** Token 在 localStorage 中的存储键名 */
export const TOKEN_KEY = 'access_token'

/** 默认分页大小 */
export const PAGE_SIZE = 20

/** 最大分页大小 */
export const MAX_PAGE_SIZE = 100

/** 请求超时时间（毫秒） */
export const REQUEST_TIMEOUT = 15000

/** 应用名称 */
export const APP_TITLE = import.meta.env.VITE_APP_TITLE || '后台管理系统'