/**
 * 券明细域私有类型
 * @description 仅供本域 *.vue / composables 使用，禁止跨域 import
 *   接口实体类型已上提到 @/types/couponDetail，此处 re-export 保持域内 import 路径稳定
 */
export type {
  CouponDetailListParams,
  CouponDetailListItem,
  CouponDetailListResult,
  CouponLifeCycleParams,
  CouponLifeCycleItem,
  CouponLifeCycleResult,
} from '@/types/couponDetail';

export type { CardVoucherRuleOrgDTO } from '@/types/couponTemplate';
