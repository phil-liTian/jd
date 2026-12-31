/**
 * 状态字典枚举
 * 将C# StatusDict转换为JavaScript枚举
 */

// 基础状态枚举
var StatusEnum = {
  Normal: 1,    // 启用
  Freezed: 0,   // 禁用
  Deleted: -1   // 删除
};

// 状态名称映射
var StatusDict = {
  1: '启用',
  0: '禁用',
  '-1': '删除'
};

// 支付渠道枚举
var PayTypeEnum = {
  AliAppPay: 1,        // 支付宝App支付
  AliWapPay: 2,        // 支付宝收银台支付
  UnionPay: 3,         // 银联全渠道
  UmsWxPay: 4,         // 银联商务
  WxMin: 5,            // 微信小程序
  AliMinPay: 6,        // 支付宝小程序
  YunShanFuMinPay: 7   // 云闪付小程序
};

// 支付渠道名称映射
var PromotionPayChannelDict = {
  1: '支付宝App支付',
  2: '支付宝收银台支付',
  3: '银联全渠道',
  4: '银联商务',
  5: '微信小程序',
  6: '支付宝小程序',
  7: '云闪付小程序'
};

// 支付方式枚举
var PromotionPayTypeEnum = {
  Free: 1,      // 免费
  AllBonus: 2,  // 全积分
  AllMoney: 3,  // 全金额
  Mixed: 4      // 混支
};

// 支付方式名称映射
var PromotionPayTypeDict = {
  1: '免费',
  2: '全积分',
  3: '全金额',
  4: '混支'
};

// 订单状态枚举
var PromotionOrderStatusEnum = {
  None: 0,          // 初始化
  Unpay: 10,        // 待支付
  Payed: 20,        // 已支付
  Expired: 30,      // 订单关闭
  AuditSuccess: 40, // 交易成功
  AuditFaile: 50,    // 交易失败
  SubmitSuccess: 60    // 提交成功
};

// 订单状态名称映射
var PromotionOrderStatusDict = {
  // 0: '初始化',
  10: '待支付',
  20: '已支付',
  30: '订单关闭',
  40: '交易成功',
  50: '交易失败',
  // 60: '提交成功'
};

// 报名状态枚举
var PromotionSignStatusEnum = {
  None: 0,          // 初始化
  UnAudited: 10,    // 待审核
  SignSuccess: 20,  // 报名成功
  SignFaile: 30     // 报名失败
};

// 报名状态名称映射
var PromotionSignStatusDict = {
  0: '初始化',
  10: '待审核',
  20: '报名成功',
  30: '报名失败'
};

// 发券状态枚举
var PromotionCouponStatusEnum = {
  None: 1,          // 初始化
  SendSuccess: 10,  // 发券成功
  SendFaile: 20,    // 发券失败
  Sending: 30       // 发券中
};

// 发券状态名称映射
var PromotionCouponStatusDict = {
  // 1: '初始化',
  10: '发券成功',
  20: '发券失败',
  30: '发券中'
};

// 退款状态枚举
var PromotionRefundStatusEnum = {
  None: 0,          // 初始化
  NotRefund: 1,     // 未退款
  RefundAudit: 2,   // 退款审核中
  Refunding: 8,     // 退款中
  Refunded: 16       // 已退款
};

// 退款状态名称映射
var PromotionRefundStatusDict = {
  // 0: '初始化',
  1: '未退款',
  2: '退款审核中',
  8: '退款中',
  16: '已退款'
};

// 退单状态枚举
var PromotionRefundOrderStatusEnum = {
  Refunding: 1,        // 退还中
  RefundSuccess: 2,    // 退还成功
  RefundFaile: 3,      // 退还失败
  RefundAudit: 4,      // 退款待审核
  CancelRefund: 5,     // 取消退款
  RefundAuditing: 6,   // 退款中
  RefundAuditReject: 7 // 退款审核驳回
};

// 退单状态名称映射
var PromotionRefundOrderStatusDict = {
  1: '退还中',
  2: '退还成功',
  3: '退还失败',
  4: '退款待审核',
  5: '取消退款',
  6: '退款中',
  7: '退款审核驳回'
};

// 审核状态枚举
var AuditStatusEnum = {
  NotAudit: 1,   // 待审核
  AuditYes: 2,   // 已通过
  AuditNo: 3,    // 未通过
  Cancelled: 4   // 已取消
};

// 审核状态名称映射
var AuditStatusTypeDict = {
  1: '待审核',
  2: '已通过',
  3: '未通过',
  4: '已取消'
};

// 商户审核状态枚举
var MerchantReviewStatusEnum = {
  None: 0,        // 全部
  UnAudited: 1,   // 待审核
  AuditReject: 2, // 审核驳回
  OnLine: 3,      // 已上线
  OffLine: 4      // 已下线
};

// 商户审核状态名称映射
var MerchantReviewStatusDict = {
  0: '全部',
  1: '待审核',
  2: '审核驳回',
  3: '已上线',
  4: '已下线'
};

// 报名字段类型枚举
var MallCardFieldsTypeEnum = {
  Text: 1,               // 文本类
  Number: 9,             // 数字类
  Dropdownbox: 7,        // 单选类
  Checkbox: 5,           // 多选类
  Linkeddropdownbox: 8,  // 省市区
  Datepicker: 6,         // 年月日
  Photo: 10,              // 图片类
  Video: 17,              // 视频类
  Area: 2,               // 文本类【多行】
  Suggest: 3,            // 输入框
  Radiobutton: 4,        // 单选类【Radio button】
  ManyCheckBox: 14,      // 多选类【CheckBox】
  Password: 11,          // 密码类
  ProCityArea: 12,       // 省市区
  VehicleNumber: 13,     // 车牌号
  MultiLevelLinkage: 15, // 多级下拉选择
  Credentials: 16,       // 证件类

};

// 报名字段类型名称映射
var SignFieldTypeDict = {
  1: '文本类',
  2: '数字类',
  3: '单选类',
  4: '多选类',
  5: '省市区',
  6: '年月日',
  7: '图片类',
  8: '视频类',
  9: '文本类【多行】',
  10: '单选类【Radio button】',
  11: '多选类【CheckBox】'
};

// 工具函数：根据枚举值获取名称
function getStatusName(status) {
  return StatusDict[status] || '未知状态';
}

function getPayChannelName(payType) {
  return PromotionPayChannelDict[payType] || '未知支付渠道';
}

function getPayTypeName(payType) {
  return PromotionPayTypeDict[payType] || '未知支付方式';
}

function getOrderStatusName(status) {
  return PromotionOrderStatusDict[status] || '未知订单状态';
}

function getSignStatusName(status) {
  return PromotionSignStatusDict[status] || '未知报名状态';
}

function getCouponStatusName(status) {
  return PromotionCouponStatusDict[status] || '';
}

function getRefundStatusName(status) {
  return PromotionRefundStatusDict[status] || '未知退款状态';
}

function getRefundOrderStatusName(status) {
  return PromotionRefundOrderStatusDict[status] || '未知退单状态';
}

function getAuditStatusName(status) {
  return AuditStatusTypeDict[status] || '未知审核状态';
}

function getMerchantReviewStatusName(status) {
  return MerchantReviewStatusDict[status] || '未知商户审核状态';
}

function getSignFieldTypeName(type) {
  return SignFieldTypeDict[type] || '未知字段类型';
}