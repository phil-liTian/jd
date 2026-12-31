/**
 * 券转赠域展示映射常量
 */

/** 券类型名称映射 */
export const VOUCHER_TYPE_MAP: Record<number, string> = {
  1: '代金券',
  2: '折扣券',
  3: '兑换券',
  4: '优惠券',
  5: '停车券',
  7: '入场券',
};

/** 券类型选项 */
export const VOUCHER_TYPE_OPTIONS = [
  { value: 1, label: '代金券' },
  { value: 2, label: '折扣券' },
  { value: 3, label: '兑换券' },
  { value: 4, label: '优惠券' },
  { value: 5, label: '停车券' },
  { value: 7, label: '入场券' },
] as const;

/** 券发放方类型选项 */
export const SEND_NODE_TYPE_OPTIONS = [
  { value: 1, label: '集团' },
  { value: 2, label: '项目组' },
  { value: 3, label: '项目' },
  { value: 4, label: '项目子节点' },
] as const;

/** 券发放方类型映射 */
export const SEND_NODE_TYPE_MAP: Record<number, string> = {
  1: '集团',
  2: '项目组',
  3: '项目',
  4: '项目子节点',
};

/** 转赠状态（DonationState） */
export const DONATION_STATE_MAP: Record<
  number,
  { label: string; type: 'success' | 'primary' | 'info' | '' }
> = {
  1: { label: '待领取', type: 'primary' },
  2: { label: '已领取', type: 'success' },
};

/** 转赠状态筛选项 */
export const DONATION_STATE_OPTIONS = [
  { value: 1, label: '待领取' },
  { value: 2, label: '已领取' },
] as const;

/** 列表分组表头颜色（对齐 UE GroupHeader） */
export const GROUP_HEADER_COLORS: Record<string, { background: string; color: string }> = {
  券基础信息: { background: '#0ea5e9', color: '#ffffff' },
  发券信息: { background: '#06b6d4', color: '#ffffff' },
  转赠信息: { background: '#8b5cf6', color: '#ffffff' },
};

/** 二级表头默认样式 */
export const SUB_HEADER_STYLE = {
  background: '#f8fafc',
  color: '#475569',
};
