import type { CouponRevokeCancelType } from './types';

/** 撤销原因选项（与接口 CancelTypeList 对齐） */
export const REVOKE_REASON_OPTIONS = [
  {
    value: 2 as CouponRevokeCancelType,
    key: 'staffMistake',
    label: '由于服务人员失误，多核销了一张',
  },
  { value: 3 as CouponRevokeCancelType, key: 'wrongCoupon', label: '核销错了，应该核销其他的券' },
  { value: 1 as CouponRevokeCancelType, key: 'other', label: '其他' },
] as const;
