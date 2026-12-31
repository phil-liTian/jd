/**
 * 第三方券域私有类型
 * @description 仅供本域 *.vue / composables 使用,禁止跨域 import
 *   接口实体类型已上提到 @/types/thirdCoupon,此处 re-export 保持域内 import 路径稳定
 *   券类型 / 券使用状态复用 crm.base coupon 枚举（remoteApp/JDEnums），不在本域重复声明
 */
export type {
  ThirdPartyCouponItem,
  ThirdPartyCouponListParams,
  ThirdPartyCouponListResult,
  ThirdPartyCouponQuery,
  ThirdPartyStatus,
} from '@/types/thirdCoupon';
