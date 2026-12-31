/**
 * 券核销域展示映射常量
 */
import type { CouponCodeSource, CouponStatus, CouponType, CouponUseStatus } from './types';

type TagType = 'success' | 'info' | 'warning' | 'danger' | 'primary';

export const CODE_SOURCE_MAP: Record<CouponCodeSource, string> = {
  internal: '内部券',
  thirdParty: '三方券',
};

export const COUPON_TYPE_MAP: Record<CouponType, string> = {
  cash: '代金券',
  discount: '折扣券',
  parking: '停车券',
  exchange: '兑换券',
  entrance: '入场券',
};

export const COUPON_STATUS_MAP: Record<CouponStatus, { label: string; tagType: TagType }> = {
  normal: { label: '正常', tagType: 'success' },
  invalid: { label: '失效', tagType: 'info' },
  frozen: { label: '冻结', tagType: 'warning' },
};

export const USE_STATUS_MAP: Record<CouponUseStatus, { label: string; tagType: TagType }> = {
  unused: { label: '未使用', tagType: 'info' },
  used: { label: '已使用', tagType: 'success' },
  expired: { label: '已过期', tagType: 'warning' },
};

function toOptions<T extends string>(
  map: Record<T, string | { label: string }>
): Array<{ value: T; label: string }> {
  return (Object.keys(map) as T[]).map(value => {
    const item = map[value];
    return { value, label: typeof item === 'string' ? item : item.label };
  });
}

export const COUPON_TYPE_OPTIONS = toOptions(COUPON_TYPE_MAP);
export const COUPON_STATUS_OPTIONS = toOptions(COUPON_STATUS_MAP);
export const USE_STATUS_OPTIONS = toOptions(USE_STATUS_MAP);
export const CODE_SOURCE_OPTIONS = toOptions(CODE_SOURCE_MAP);

export const VERIFY_BUSINESS_OPTIONS = [
  { value: '优惠核销', label: '优惠核销' },
  { value: '餐饮折扣核销', label: '餐饮折扣核销' },
  { value: '停车减免核销', label: '停车减免核销' },
  { value: '兑换券核销', label: '兑换券核销' },
  { value: '活动验票核销', label: '活动验票核销' },
];
