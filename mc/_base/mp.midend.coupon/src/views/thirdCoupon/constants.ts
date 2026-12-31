/**
 * 第三方券域展示映射常量
 * @description 券类型文案与选项复用 crm.base coupon 枚举（remoteApp/JDEnums，值与后端码一致），
 *   券使用状态 / 券状态因业务取值子集与 crm.base 不完全一致，按后端码本地定义。
 *   券状态按后端 State 码取值：删除=1 / 正常=3
 *   券使用状态按后端 UseCouponState 码取值：已使用=1 / 未使用=3
 */

export type TagType = 'success' | 'info' | 'warning' | 'danger' | 'primary';

/** 券使用状态选项（后端 UseCouponState 码：已使用=1 / 未使用=3） */
export const USE_STATUS_OPTIONS: { label: string; value: number }[] = [
  { label: '已使用', value: 1 },
  { label: '未使用', value: 3 },
];

/** 券使用状态 → 中文标签 */
export const USE_STATUS_LABEL: Record<number, string> = {
  1: '已使用',
  3: '未使用',
};

/** 券使用状态 → tag 样式 */
export const USE_STATUS_TAG: Record<number, TagType> = {
  1: 'success',
  3: 'info',
};

/** 券状态选项（库存维度，后端 State 码：正常=3 / 删除=1） */
export const STATUS_OPTIONS: { label: string; value: number }[] = [
  { label: '正常', value: 3 },
  { label: '删除', value: 1 },
];

/** 券状态 → 中文标签 */
export const STATUS_LABEL: Record<number, string> = {
  3: '正常',
  1: '删除',
};

/** 券状态 → tag 样式 */
export const STATUS_TAG: Record<number, TagType> = {
  3: 'success',
  1: 'danger',
};
