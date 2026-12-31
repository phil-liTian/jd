// ============================================================
// 下拉选项 / 映射表
// 规范：命名使用 PascalCase + Options 后缀，供 el-select 等组件直接使用
// ============================================================

import { UserStatus, UserRole } from './enums'

/** 用户状态选项 */
export const UserStatusOptions = [
  { label: '启用', value: UserStatus.Active },
  { label: '禁用', value: UserStatus.Disabled },
]

/** 用户角色选项 */
export const UserRoleOptions = [
  { label: '管理员', value: UserRole.Admin },
  { label: '编辑', value: UserRole.Editor },
  { label: '访客', value: UserRole.Viewer },
]

/** 性别选项 */
export const GenderOptions = [
  { label: '男', value: 1 },
  { label: '女', value: 2 },
  { label: '保密', value: 0 },
]

/** 订单状态选项 */
export const OrderStatusOptions = [
  { label: '待支付', value: 0 },
  { label: '已支付', value: 1 },
  { label: '已发货', value: 2 },
  { label: '已完成', value: 3 },
  { label: '已取消', value: 4 },
]