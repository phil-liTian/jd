/**
 * 券类型枚举
 * 取值与后端 CouponType 保持严格一致，请勿随意调整
 */
export enum CouponType {
  /** 无意义的，防止某些序列化工具在序列化时报错 */
  None = 0,
  /** 代金券 */
  Vouchers = 1,
  /** 折扣券 */
  DiscountCoupon = 2,
  /** 兑换券 */
  ExchangeVoucher = 3,
  /** 优惠券 */
  Coupon = 4,
  /** 停车券 */
  ParkingTicket = 5,
  /** 团购券 */
  BuyCoupons = 6,
  /** 入场券 */
  EntranceVoucher = 7,
}

/**
 * 券类型 → 中文标签
 * 用于 UI 直接展示，避免散落在各组件中硬编码
 */
export const CouponTypeLabel: Record<CouponType, string> = {
  [CouponType.None]: '无意义的',
  [CouponType.Vouchers]: '代金券',
  [CouponType.DiscountCoupon]: '折扣券',
  [CouponType.ExchangeVoucher]: '兑换券',
  [CouponType.Coupon]: '优惠券',
  [CouponType.ParkingTicket]: '停车券',
  [CouponType.BuyCoupons]: '团购券',
  [CouponType.EntranceVoucher]: '入场券',
};

/**
 * 券类型下拉选项
 * 过滤掉 None（占位值），用于前端下拉列表选择
 */
export const CouponTypeOptions: { label: string; value: CouponType }[] = (
  Object.keys(CouponTypeLabel) as unknown as CouponType[]
)
  .map((key) => Number(key) as CouponType)
  .filter((value) => value !== CouponType.None)
  .map((value) => ({ label: CouponTypeLabel[value], value }));

