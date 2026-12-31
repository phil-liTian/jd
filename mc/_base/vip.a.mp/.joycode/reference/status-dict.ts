// 参考source中的字典表实现
/**
 * 状态字典枚举
 * 将C# StatusDict转换为JavaScript枚举
 */

// 基础状态枚举
export const StatusEnum = {
  Normal: 1,    // 启用
  Freezed: 0,   // 禁用
  Deleted: -1   // 删除
} as const;

// 状态名称映射
export const StatusDict = {
  [StatusEnum.Normal]: '启用',
  [StatusEnum.Freezed]: '禁用',
  [StatusEnum.Deleted]: '删除'
} as const;

// 支付渠道枚举
export const PayTypeEnum = {
  AliAppPay: 1,        // 支付宝App支付
  AliWapPay: 2,        // 支付宝收银台支付
  UnionPay: 3,         // 银联全渠道
  UmsWxPay: 4,         // 银联商务
  WxMin: 5,            // 微信小程序
  AliMinPay: 6,        // 支付宝小程序
  YunShanFuMinPay: 7   // 云闪付小程序
} as const;

// 支付渠道名称映射
export const PromotionPayChannelDict = {
  [PayTypeEnum.AliAppPay]: '支付宝App支付',
  [PayTypeEnum.AliWapPay]: '支付宝收银台支付',
  [PayTypeEnum.UnionPay]: '银联全渠道',
  [PayTypeEnum.UmsWxPay]: '银联商务',
  [PayTypeEnum.WxMin]: '微信小程序',
  [PayTypeEnum.AliMinPay]: '支付宝小程序',
  [PayTypeEnum.YunShanFuMinPay]: '云闪付小程序'
} as const;

// 支付方式枚举
export const PromotionPayTypeEnum = {
  Free: 1,      // 免费
  AllBonus: 2,  // 全积分
  AllMoney: 3,  // 全金额
  Mixed: 4      // 混支
} as const;

// 支付方式名称映射
export const PromotionPayTypeDict = {
  [PromotionPayTypeEnum.Free]: '免费',
  [PromotionPayTypeEnum.AllBonus]: '全积分',
  [PromotionPayTypeEnum.AllMoney]: '全金额',
  [PromotionPayTypeEnum.Mixed]: '混支'
} as const;

// 订单状态枚举
export const PromotionOrderStatusEnum = {
  Unpay: 1,        // 待支付
  Payed: 2,        // 已支付
  Expired: 3,      // 订单关闭
  AuditSuccess: 4, // 交易成功
  AuditFaile: 5    // 交易失败
} as const;

// 订单状态名称映射
export const PromotionOrderStatusDict = {
  [PromotionOrderStatusEnum.Unpay]: '待支付',
  [PromotionOrderStatusEnum.Payed]: '已支付',
  [PromotionOrderStatusEnum.Expired]: '订单关闭',
  [PromotionOrderStatusEnum.AuditSuccess]: '交易成功',
  [PromotionOrderStatusEnum.AuditFaile]: '交易失败'
} as const;

// 报名状态枚举
export const PromotionSignStatusEnum = {
  UnAudited: 1,    // 待审核
  SignSuccess: 2,  // 报名成功
  SignFaile: 3     // 报名失败
} as const;

// 报名状态名称映射
export const PromotionSignStatusDict = {
  [PromotionSignStatusEnum.UnAudited]: '待审核',
  [PromotionSignStatusEnum.SignSuccess]: '报名成功',
  [PromotionSignStatusEnum.SignFaile]: '报名失败'
} as const;

// 发券状态枚举
export const PromotionCouponStatusEnum = {
  SendSuccess: 1,  // 发券成功
  SendFaile: 2,    // 发券失败
  Sending: 3       // 发券中
} as const;

// 发券状态名称映射
export const PromotionCouponStatusDict = {
  [PromotionCouponStatusEnum.SendSuccess]: '发券成功',
  [PromotionCouponStatusEnum.SendFaile]: '发券失败',
  [PromotionCouponStatusEnum.Sending]: '发券中'
} as const;

// 退款状态枚举
export const PromotionRefundStatusEnum = {
  NotRefund: 1,     // 未退款
  RefundAudit: 2,   // 退款审核中
  Refunding: 3,     // 退款中
  Refunded: 4       // 已退款
} as const;

// 退款状态名称映射
export const PromotionRefundStatusDict = {
  [PromotionRefundStatusEnum.NotRefund]: '未退款',
  [PromotionRefundStatusEnum.RefundAudit]: '退款审核中',
  [PromotionRefundStatusEnum.Refunding]: '退款中',
  [PromotionRefundStatusEnum.Refunded]: '已退款'
} as const;

// 退单状态枚举
export const PromotionRefundOrderStatusEnum = {
  Refunding: 1,        // 退还中
  RefundSuccess: 2,    // 退还成功
  RefundFaile: 3,      // 退还失败
  RefundAudit: 4,      // 退款待审核
  CancelRefund: 5,     // 取消退款
  RefundAuditing: 6,   // 退款中
  RefundAuditReject: 7 // 退款审核驳回
} as const;

// 退单状态名称映射
export const PromotionRefundOrderStatusDict = {
  [PromotionRefundOrderStatusEnum.Refunding]: '退还中',
  [PromotionRefundOrderStatusEnum.RefundSuccess]: '退还成功',
  [PromotionRefundOrderStatusEnum.RefundFaile]: '退还失败',
  [PromotionRefundOrderStatusEnum.RefundAudit]: '退款待审核',
  [PromotionRefundOrderStatusEnum.CancelRefund]: '取消退款',
  [PromotionRefundOrderStatusEnum.RefundAuditing]: '退款中',
  [PromotionRefundOrderStatusEnum.RefundAuditReject]: '退款审核驳回'
} as const;

// 审核状态枚举
export const AuditStatusEnum = {
  NotAudit: 1,   // 待审核
  AuditYes: 2,   // 已通过
  AuditNo: 3,    // 未通过
  Cancelled: 4   // 已取消
} as const;

// 审核状态名称映射
export const AuditStatusTypeDict = {
  [AuditStatusEnum.NotAudit]: '待审核',
  [AuditStatusEnum.AuditYes]: '已通过',
  [AuditStatusEnum.AuditNo]: '未通过',
  [AuditStatusEnum.Cancelled]: '已取消'
} as const;

// 商户审核状态枚举
export const MerchantReviewStatusEnum = {
  None: 0,        // 全部
  UnAudited: 1,   // 待审核
  AuditReject: 2, // 审核驳回
  OnLine: 3,      // 已上线
  OffLine: 4      // 已下线
} as const;

// 商户审核状态名称映射
export const MerchantReviewStatusDict = {
  [MerchantReviewStatusEnum.None]: '全部',
  [MerchantReviewStatusEnum.UnAudited]: '待审核',
  [MerchantReviewStatusEnum.AuditReject]: '审核驳回',
  [MerchantReviewStatusEnum.OnLine]: '已上线',
  [MerchantReviewStatusEnum.OffLine]: '已下线'
} as const;

// 报名字段类型枚举
export const MallCardFieldsTypeEnum = {
  Text: 1,               // 文本类
  Number: 2,             // 数字类
  Dropdownbox: 3,        // 单选类
  Checkbox: 4,           // 多选类
  Linkeddropdownbox: 5,  // 省市区
  Datepicker: 6,         // 年月日
  Photo: 7,              // 图片类
  Video: 8,              // 视频类
  Area: 9,               // 文本类【多行】
  Radiobutton: 10,       // 单选类【Radio button】
  ManyCheckBox: 11       // 多选类【CheckBox】
} as const;

// 报名字段类型名称映射
export const SignFieldTypeDict = {
  [MallCardFieldsTypeEnum.Text]: '文本类',
  [MallCardFieldsTypeEnum.Number]: '数字类',
  [MallCardFieldsTypeEnum.Dropdownbox]: '单选类',
  [MallCardFieldsTypeEnum.Checkbox]: '多选类',
  [MallCardFieldsTypeEnum.Linkeddropdownbox]: '省市区',
  [MallCardFieldsTypeEnum.Datepicker]: '年月日',
  [MallCardFieldsTypeEnum.Photo]: '图片类',
  [MallCardFieldsTypeEnum.Video]: '视频类',
  [MallCardFieldsTypeEnum.Area]: '文本类【多行】',
  [MallCardFieldsTypeEnum.Radiobutton]: '单选类【Radio button】',
  [MallCardFieldsTypeEnum.ManyCheckBox]: '多选类【CheckBox】'
} as const;

// 工具函数：根据枚举值获取名称
export function getStatusName(status: number): string {
  return StatusDict[status as keyof typeof StatusDict] || '未知状态';
}

export function getPayChannelName(payType: number): string {
  return PromotionPayChannelDict[payType as keyof typeof PromotionPayChannelDict] || '未知支付渠道';
}

export function getPayTypeName(payType: number): string {
  return PromotionPayTypeDict[payType as keyof typeof PromotionPayTypeDict] || '未知支付方式';
}

export function getOrderStatusName(status: number): string {
  return PromotionOrderStatusDict[status as keyof typeof PromotionOrderStatusDict] || '未知订单状态';
}

export function getSignStatusName(status: number): string {
  return PromotionSignStatusDict[status as keyof typeof PromotionSignStatusDict] || '未知报名状态';
}

export function getCouponStatusName(status: number): string {
  return PromotionCouponStatusDict[status as keyof typeof PromotionCouponStatusDict] || '未知发券状态';
}

export function getRefundStatusName(status: number): string {
  return PromotionRefundStatusDict[status as keyof typeof PromotionRefundStatusDict] || '未知退款状态';
}

export function getRefundOrderStatusName(status: number): string {
  return PromotionRefundOrderStatusDict[status as keyof typeof PromotionRefundOrderStatusDict] || '未知退单状态';
}

export function getAuditStatusName(status: number): string {
  return AuditStatusTypeDict[status as keyof typeof AuditStatusTypeDict] || '未知审核状态';
}

export function getMerchantReviewStatusName(status: number): string {
  return MerchantReviewStatusDict[status as keyof typeof MerchantReviewStatusDict] || '未知商户审核状态';
}

export function getSignFieldTypeName(type: number): string {
  return SignFieldTypeDict[type as keyof typeof SignFieldTypeDict] || '未知字段类型';
}

// 默认导出所有枚举和字典
export default {
  StatusEnum,
  StatusDict,
  PayTypeEnum,
  PromotionPayChannelDict,
  PromotionPayTypeEnum,
  PromotionPayTypeDict,
  PromotionOrderStatusEnum,
  PromotionOrderStatusDict,
  PromotionSignStatusEnum,
  PromotionSignStatusDict,
  PromotionCouponStatusEnum,
  PromotionCouponStatusDict,
  PromotionRefundStatusEnum,
  PromotionRefundStatusDict,
  PromotionRefundOrderStatusEnum,
  PromotionRefundOrderStatusDict,
  AuditStatusEnum,
  AuditStatusTypeDict,
  MerchantReviewStatusEnum,
  MerchantReviewStatusDict,
  MallCardFieldsTypeEnum,
  SignFieldTypeDict,
  getStatusName,
  getPayChannelName,
  getPayTypeName,
  getOrderStatusName,
  getSignStatusName,
  getCouponStatusName,
  getRefundStatusName,
  getRefundOrderStatusName,
  getAuditStatusName,
  getMerchantReviewStatusName,
  getSignFieldTypeName
};