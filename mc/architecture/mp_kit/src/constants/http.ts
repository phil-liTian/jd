// ============================================================
// HTTP 状态码 & 业务错误码
// ============================================================

/** HTTP 标准状态码 */
export const HTTP_STATUS = {
  OK: 200,
  CREATED: 201,
  BAD_REQUEST: 400,
  UNAUTHORIZED: 401,
  FORBIDDEN: 403,
  NOT_FOUND: 404,
  INTERNAL_SERVER_ERROR: 500,
} as const

/**
 * 业务错误码（与后端约定）
 * 后端统一返回 { code, message, data }，code 非 0 均为业务异常
 */
export const BIZ_CODE = {
  SUCCESS: 0,
  TOKEN_EXPIRED: 10001,
  NO_PERMISSION: 10002,
  USER_NOT_FOUND: 20001,
} as const