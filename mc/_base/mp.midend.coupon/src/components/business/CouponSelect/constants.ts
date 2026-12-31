/**
 * 选券弹窗展示常量（公共组件，不依赖 views 域）
 */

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

export const CREATE_NODE_TYPE_MAP: Record<number, string> = {
  1: '集团',
  2: '项目组',
  3: '项目',
  4: '项目子节点',
};

export const CREATE_NODE_TYPE_OPTIONS = [
  { value: 1, label: '集团' },
  { value: 2, label: '项目组' },
  { value: 3, label: '项目' },
  { value: 4, label: '项目子节点' },
] as const;
