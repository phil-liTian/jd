// ============================================================
// 业务枚举定义
// 规范：与后端约定的状态值，避免在业务代码中硬编码数字/字符串
// ============================================================

// ✅ 方式一：TypeScript 原生 enum（适合需要反向映射的场景）
export enum UserStatus {
  Disabled = 0,
  Active = 1,
}

export enum UserRole {
  Admin = 'admin',
  Editor = 'editor',
  Viewer = 'viewer',
}

// ✅ 方式二：as const 对象（更现代，类型推导更精确，推荐优先使用）
export const OrderStatus = {
  Pending: 0,
  Paid: 1,
  Shipped: 2,
  Completed: 3,
  Cancelled: 4,
} as const

export type OrderStatusType = (typeof OrderStatus)[keyof typeof OrderStatus]

export const RoleType = {
  SuperAdmin: 'super_admin',
  Admin: 'admin',
  User: 'user',
} as const

export type RoleTypeValue = (typeof RoleType)[keyof typeof RoleType]