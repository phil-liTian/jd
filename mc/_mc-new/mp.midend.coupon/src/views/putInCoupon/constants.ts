/**
 * 卡券投放情况域展示常量
 */

/** 下拉空值展示 */
export const EMPTY_TEXT = '-';

/** 券类型选项 */
export const VOUCHER_TYPE_OPTIONS = [
  { value: 1, label: '代金券' },
  { value: 2, label: '折扣券' },
  { value: 3, label: '兑换券' },
  { value: 4, label: '优惠券' },
  { value: 5, label: '停车券' },
  { value: 7, label: '入场券' },
] as const;

/** 自动补全选项文案：ruleNo[name] */
export function formatRuleOptionLabel(ruleNo: string, name: string): string {
  return `${ruleNo}[${name}]`;
}
