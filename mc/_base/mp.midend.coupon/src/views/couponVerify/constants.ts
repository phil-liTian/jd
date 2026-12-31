/**
 * 券核销域展示映射常量
 */

/** 券类型 */
export const VOUCHER_TYPE_MAP: Record<number, string> = {
  1: '代金券',
  2: '折扣券',
  3: '兑换券',
  4: '优惠券',
  5: '停车券',
  7: '入场券',
};

export const VOUCHER_TYPE_OPTIONS = [
  { value: 1, label: '代金券' },
  { value: 2, label: '折扣券' },
  { value: 3, label: '兑换券' },
  { value: 4, label: '优惠券' },
  { value: 5, label: '停车券' },
  { value: 7, label: '入场券' },
] as const;

/** 券状态（实例） */
export const COUPON_STATE_MAP: Record<
  number,
  { label: string; type: 'success' | 'warning' | 'info' | '' }
> = {
  1: { label: '删除', type: 'info' },
  2: { label: '冻结', type: 'warning' },
  3: { label: '正常', type: 'success' },
};

export const COUPON_STATE_OPTIONS = [
  { value: 3, label: '正常' },
  { value: 2, label: '冻结' },
] as const;

/** 券使用状态 */
type TagType = 'success' | 'info' | 'warning' | 'danger' | 'primary' | '';
export const USE_STATE_MAP: Record<number, { label: string; type: TagType }> = {
  1: { label: '已使用', type: 'success' },
  2: { label: '已过期', type: 'warning' },
  3: { label: '未使用', type: 'info' },
  4: { label: '转赠', type: 'primary' },
  5: { label: '已作废', type: 'danger' },
  6: { label: '废弃', type: 'info' },
};

export const USE_STATE_OPTIONS = [
  { value: 3, label: '未使用' },
  { value: 1, label: '已使用' },
  { value: 2, label: '已过期' },
  { value: 5, label: '已作废' },
] as const;

export const CODE_SOURCE_OPTIONS = [
  { value: false, label: '内部券' },
  { value: true, label: '三方券' },
] as const;

export const CREATE_NODE_TYPE_OPTIONS = [
  { value: 1, label: '集团' },
  { value: 2, label: '项目组' },
  { value: 3, label: '项目' },
  { value: 4, label: '项目子节点' },
] as const;

export const CREATE_NODE_TYPE_MAP: Record<number, string> = {
  1: '集团',
  2: '项目组',
  3: '项目',
  4: '项目子节点',
};

/** 核销业务选项（与模板域业务码对齐，筛选用字符串传 useChannelID1） */
export const VERIFY_BIZ_OPTIONS = [
  { value: '2', label: '后台' },
  { value: '1', label: '猫管家' },
  { value: '6', label: '开放平台' },
  { value: '3', label: '口令核销' },
  { value: '25', label: '电子印章' },
  { value: '26', label: '电影院' },
  { value: '34', label: '电商' },
  { value: '42', label: '买单' },
  { value: '15', label: '积分换礼' },
] as const;

export const VERIFY_BIZ_MAP: Record<number, string> = Object.fromEntries(
  VERIFY_BIZ_OPTIONS.map(opt => [Number(opt.value), opt.label])
);

/** 分组表头颜色（对齐 UE） */
export const GROUP_HEADER_COLORS: Record<string, { background: string; color: string }> = {
  券基础信息: { background: '#0ea5e9', color: '#ffffff' },
  归属用户信息: { background: '#10b981', color: '#ffffff' },
  核销信息: { background: '#64748b', color: '#ffffff' },
};

export const SUB_HEADER_STYLE = {
  background: '#f8fafc',
  color: '#475569',
};
