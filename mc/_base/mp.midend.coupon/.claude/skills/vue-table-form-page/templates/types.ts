/**
 * 券核销域私有类型
 * @description 仅供本域 *.vue / composables 使用,禁止跨域 import
 *   接口实体类型已上提到 @/types/coupon-verify,此处 re-export 保持域内 import 路径稳定
 */
export type {
  CouponCodeSource,
  CouponStatus,
  CouponType,
  CouponUseStatus,
  CouponVerifyCheckResult,
  CouponVerifyItem,
  CouponVerifyListResult,
  CouponVerifyQuery,
} from '@/types/coupon-verify';
