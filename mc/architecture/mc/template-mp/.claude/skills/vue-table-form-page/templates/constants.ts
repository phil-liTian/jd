/*
 * @Author: phil
 * @Date: 2026-07-14 20:13:10
 */
/**
 * 券核销域展示映射常量
 */
import type { CouponCodeSource, CouponStatus, CouponType, CouponUseStatus } from './types';

type TagType = 'success' | 'info' | 'warning' | 'danger' | 'primary';

/** 券码来源映射 */
export const CODE_SOURCE_MAP: Record<CouponCodeSource, string> = {
  internal: '内部券',
  thirdParty: '三方券',
};

/** 券类型映射 */
export const COUPON_TYPE_MAP: Record<CouponType, string> = {
  cash: '代金券',
  discount: '折扣券',
  parking: '停车券',
  exchange: '兑换券',
  entrance: '入场券',
};

/** 券状态映射 */
export const COUPON_STATUS_MAP: Record<CouponStatus, { label: string; tagType: TagType }> = {
  normal: { label: '正常', tagType: 'success' },
  invalid: { label: '失效', tagType: 'info' },
  frozen: { label: '冻结', tagType: 'warning' },
};

/** 券使用状态映射 */
export const USE_STATUS_MAP: Record<CouponUseStatus, { label: string; tagType: TagType }> = {
  unused: { label: '未使用', tagType: 'info' },
  used: { label: '已使用', tagType: 'success' },
  expired: { label: '已过期', tagType: 'warning' },
};

/** 通用下拉选项生成 */
function toOptions<T extends string>(
  map: Record<T, string | { label: string }>
): Array<{ value: T; label: string }> {
  return (Object.keys(map) as T[]).map(value => {
    const item = map[value];
    return {
      value,
      label: typeof item === 'string' ? item : item.label,
    };
  });
}

/** 券类型下拉选项 */
export const COUPON_TYPE_OPTIONS = toOptions(COUPON_TYPE_MAP);

/** 券状态下拉选项 */
export const COUPON_STATUS_OPTIONS = toOptions(COUPON_STATUS_MAP);

/** 券使用状态下拉选项 */
export const USE_STATUS_OPTIONS = toOptions(USE_STATUS_MAP);

/** 券码来源下拉选项 */
export const CODE_SOURCE_OPTIONS = toOptions(CODE_SOURCE_MAP);

/** 核销业务下拉选项 */
export const VERIFY_BUSINESS_OPTIONS = [
  { value: '优惠核销', label: '优惠核销' },
  { value: '餐饮折扣核销', label: '餐饮折扣核销' },
  { value: '停车减免核销', label: '停车减免核销' },
  { value: '兑换券核销', label: '兑换券核销' },
  { value: '活动验票核销', label: '活动验票核销' },
];
