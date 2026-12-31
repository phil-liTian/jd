// 从公共 etypes 重新导出，以及添加本页面专用枚举

export type {
  DeliveryCoupon,
  DeliveryLog,
  DeliveryCouponDetail,
  VerifyProductItem,
  OrderDetailPickUp,
} from '../etypes'

/**
 * 自提明细自提状态枚举
 * 对应后端 PickUpStatusEnum
 */
export enum PickUpStatusEnum {
  /** 未提货（待验证） */
  UnUse = 1,
  /** 超时自动完成 */
  ExpireComplete = 2,
  /** 超时自动退款 */
  ExpireRefound = 3,
  /** 已提货（已验证） */
  Used = 4,
  /** 正在自动完成中 */
  ExpireCompleting = 5,
  /** 正在退款中 */
  ExpireRefounding = 6,
  /** 不可用 */
  NoUse = 7,
  /** 部分提货 */
  PartUsed = 8,
  /** 超时部分自动退款 */
  ExpirePartRefound = 9,
  /** 超时部分自动完成 */
  ExpirePartComplete = 10,
}

/**
 * 提货券使用状态枚举
 * 对应后端 DeliveryCouponUseStatus
 */
export enum DeliveryCouponUseStatus {
  /** 不可用 */
  NotUse = -2,
  /** 已过期 */
  Out = -1,
  /** 待验证 */
  UnUse = 1,
  /** 已验证 */
  Used = 2,
}

/** PickUpStatus → 显示文本 */
export const PickUpStatusTextMap: Record<number, string> = {
  [PickUpStatusEnum.UnUse]: '待验证',
  [PickUpStatusEnum.ExpireComplete]: '已过期(交易完成)',
  [PickUpStatusEnum.ExpireRefound]: '已过期(已退款)',
  [PickUpStatusEnum.Used]: '已验证',
  [PickUpStatusEnum.ExpireCompleting]: '已过期(完成中)',
  [PickUpStatusEnum.ExpireRefounding]: '已过期(退款中)',
  [PickUpStatusEnum.NoUse]: '不可用',
  [PickUpStatusEnum.PartUsed]: '部分验证',
  [PickUpStatusEnum.ExpirePartRefound]: '部分验证(部分自动退款)',
  [PickUpStatusEnum.ExpirePartComplete]: '部分验证(部分已过期)',
}

/** DeliveryCouponUseStatus → 显示文本 */
export const DeliveryCouponUseStatusTextMap: Record<number, string> = {
  [DeliveryCouponUseStatus.NotUse]: '不可用',
  [DeliveryCouponUseStatus.Out]: '已过期',
  [DeliveryCouponUseStatus.UnUse]: '待验证',
  [DeliveryCouponUseStatus.Used]: '已验证',
}

/** 判断某个 PickUpStatus 是否允许继续验证 */
export const isPickUpSelectable = (pickUpStatus: number): boolean => {
  // 已验证、各类超时完成/退款、不可用 均不可再选
  const nonSelectableStatuses: number[] = [
    PickUpStatusEnum.Used,
    PickUpStatusEnum.ExpireComplete,
    PickUpStatusEnum.ExpireRefound,
    PickUpStatusEnum.ExpireCompleting,
    PickUpStatusEnum.ExpireRefounding,
    PickUpStatusEnum.NoUse,
  ]
  return !nonSelectableStatuses.includes(pickUpStatus)
}