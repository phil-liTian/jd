/**
 * 券核销域私有类型 re-export
 */
export type {
  CouponVerifyListParams,
  CouponVerifyListItem,
  CouponVerifyListResult,
  CouponVerifyCheckResult,
  CouponVerifyPrecheckDetail,
  CouponVerifyPrecheckResult,
  CouponVerifyWriteOffParams,
  CouponVerifyWriteOffResult,
} from '@/types/couponVerify';

export type { CardVoucherRuleOrgDTO } from '@/types/couponTemplate';

/** @deprecated 兼容旧测试命名 */
export type CouponVerifyItem = import('@/types/couponVerify').CouponVerifyListItem;
