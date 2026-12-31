/**
 * 券模板域展示映射常量与字段可见性
 */
import type { VoucherType } from './types';

/** 券类型名称映射 */
export const VOUCHER_TYPE_MAP: Record<VoucherType, string> = {
  1: '代金券',
  2: '折扣券',
  3: '兑换券',
  4: '优惠券',
  5: '停车券',
  7: '入场券',
};

/** 减免金额标签：按券类型变化 */
export const DISCOUNT_AMOUNT_LABEL: Record<VoucherType, string> = {
  1: '减免金额',
  2: '折扣额度',
  3: '兑换说明',
  4: '优惠金额',
  5: '抵扣金额',
  7: '入场说明',
};

/** 有效期类型选项（API indateType） */
export const INDATE_TYPE_OPTIONS = [
  { value: 2 as const, label: '固定时间' },
  { value: 3 as const, label: '发放后按区间生效' },
  { value: 4 as const, label: '发放后立即生效' },
] as const;

/** 开始生效天数选项（delayEffectiveDays）：当天=0，第2天=1，... */
export const START_DAY_OPTIONS = [
  { value: 0 as const, label: '当天' },
  { value: 1 as const, label: '第2天' },
  { value: 2 as const, label: '第3天' },
  { value: 6 as const, label: '第7天' },
  { value: 14 as const, label: '第15天' },
  { value: 29 as const, label: '第30天' },
] as const;

/** 结束生效天数选项（effectiveDays）：当天=1，第2天=2，... */
export const END_DAY_OPTIONS = [
  { value: 1 as const, label: '当天' },
  { value: 2 as const, label: '第2天' },
  { value: 3 as const, label: '第3天' },
  { value: 7 as const, label: '第7天' },
  { value: 15 as const, label: '第15天' },
  { value: 30 as const, label: '第30天' },
] as const;

/** 周期单位选项（发放后立即生效）：当周=1，当月=2，当年=3 */
export const CYCLE_UNIT_OPTIONS = [
  { value: 1 as const, label: '当周' },
  { value: 2 as const, label: '当月' },
  { value: 3 as const, label: '当年' },
] as const;

/** 每周几选项 */
export const WEEKDAY_OPTIONS = [
  { value: 1, label: '周一' },
  { value: 2, label: '周二' },
  { value: 3, label: '周三' },
  { value: 4, label: '周四' },
  { value: 5, label: '周五' },
  { value: 6, label: '周六' },
  { value: 7, label: '周日' },
] as const;

/** 券码展示模式选项（API showType） */
export const CODE_DISPLAY_MODE_OPTIONS = [
  { value: 1 as const, label: '二维码', icon: 'qrcode' },
  { value: 2 as const, label: '条形码', icon: 'barcode' },
  { value: 6 as const, label: '不展示', icon: 'hide' },
] as const;

/** 跳转方式选项（API jumpType） */
export const CTA_TYPE_OPTIONS = [
  { value: 1 as const, label: '系统功能页面' },
  { value: 2 as const, label: '自定义链接' },
  { value: 3 as const, label: '小程序' },
] as const;

/** 发码业务选项 */
export const ISSUE_BIZ_OPTIONS = [
  { value: 2 as const, label: '后台' },
  { value: 1 as const, label: '猫管家' },
  { value: 6 as const, label: '开放平台' },
  { value: 3 as const, label: '口令核销' },
  { value: 25 as const, label: '电子印章' },
  { value: 26 as const, label: '电影院' },
  { value: 34 as const, label: '电商' },
  { value: 42 as const, label: '买单' },
  { value: 15 as const, label: '积分换礼' },
] as const;

/** 核销业务选项 */
export const VERIFY_BIZ_OPTIONS = [
  { value: 2 as const, label: '后台' },
  { value: 1 as const, label: '猫管家' },
  { value: 6 as const, label: '开放平台' },
  { value: 3 as const, label: '口令核销' },
  { value: 25 as const, label: '电子印章' },
  { value: 26 as const, label: '电影院' },
  { value: 34 as const, label: '电商' },
  { value: 42 as const, label: '买单' },
  { value: 15 as const, label: '积分换礼' },
] as const;

/**
 * 字段可见性矩阵
 * @description 按 API 文档 §4，各类型券的字段显隐控制
 */
export const FIELD_VISIBILITY: Record<
  VoucherType,
  {
    indateType: boolean;
    isExpireMsg: boolean;
    isDonation: boolean;
    isUseDist: boolean;
    useChannelList: boolean;
    cycleType: boolean;
    timeSlot: boolean;
  }
> = {
  1: {
    indateType: true,
    isExpireMsg: true,
    isDonation: true,
    isUseDist: true,
    useChannelList: true,
    cycleType: true,
    timeSlot: true,
  },
  2: {
    indateType: true,
    isExpireMsg: true,
    isDonation: true,
    isUseDist: true,
    useChannelList: true,
    cycleType: true,
    timeSlot: true,
  },
  3: {
    indateType: true,
    isExpireMsg: true,
    isDonation: false,
    isUseDist: false,
    useChannelList: false,
    cycleType: true,
    timeSlot: true,
  },
  4: {
    indateType: true,
    isExpireMsg: true,
    isDonation: true,
    isUseDist: true,
    useChannelList: true,
    cycleType: true,
    timeSlot: true,
  },
  5: {
    indateType: true,
    isExpireMsg: true,
    isDonation: true,
    isUseDist: true,
    useChannelList: true,
    cycleType: true,
    timeSlot: true,
  },
  7: {
    indateType: false,
    isExpireMsg: false,
    isDonation: false,
    isUseDist: false,
    useChannelList: false,
    cycleType: false,
    timeSlot: false,
  },
};

/** 编辑模式锁定字段 */
export const EDIT_LOCKED_FIELDS = ['name', 'storeCount', 'isThirdVCode', 'useChannelList'] as const;

// ──────────────────────────────────────────────
// 列表页专用常量
// ──────────────────────────────────────────────

/** 券类型选项（含"全部"） */
export const VOUCHER_TYPE_OPTIONS = [
  { value: 1, label: '代金券' },
  { value: 2, label: '折扣券' },
  { value: 3, label: '兑换券' },
  { value: 4, label: '优惠券' },
  { value: 5, label: '停车券' },
  { value: 7, label: '入场券' },
] as const;

/** 券模板状态值 */
export const RULE_STATUS = {
  PENDING: 1, // 待激活
  ACTIVE: 2, // 已激活
  EXPIRE_STOP: 3, // 过期停用
  MANUAL_STOP: 4, // 手动停用
  DELETED: 5, // 已删除
} as const;

/** 券模板状态标签配置 */
export const RULE_STATUS_MAP: Record<
  number,
  { label: string; type: 'success' | 'primary' | 'warning' | 'danger' | 'info' | '' }
> = {
  1: { label: '待激活', type: 'primary' },
  2: { label: '已激活', type: 'success' },
  3: { label: '过期停用', type: 'warning' },
  4: { label: '手动停用', type: 'warning' },
  5: { label: '已删除', type: 'info' },
};

/** 券模板状态选项 */
export const RULE_STATUS_OPTIONS = [
  { value: 1, label: '待激活' },
  { value: 2, label: '已激活' },
  { value: 3, label: '过期停用' },
  { value: 4, label: '手动停用' },
  { value: 5, label: '已删除' },
] as const;

/** 审批状态值 */
export const AUDIT_STATUS = {
  PENDING_SUBMIT: 1, // 待提交审核
  IN_REVIEW: 2, // 审核中
  REJECTED: 3, // 审核驳回
  APPROVED: 4, // 审核通过
} as const;

/** 审批状态标签配置 */
export const AUDIT_STATUS_MAP: Record<
  number,
  { label: string; type: 'success' | 'primary' | 'warning' | 'danger' | 'info' | '' }
> = {
  1: { label: '待提交审核', type: '' },
  2: { label: '审核中', type: 'primary' },
  3: { label: '审核驳回', type: 'danger' },
  4: { label: '审核通过', type: 'success' },
};

/** 审批状态选项 */
export const AUDIT_STATUS_OPTIONS = [
  { value: 1, label: '待提交审核' },
  { value: 2, label: '审核中' },
  { value: 3, label: '审核驳回' },
  { value: 4, label: '审核通过' },
] as const;

/** 创建主体类型选项（对应 API CreateNodeType） */
export const CREATE_NODE_TYPE_OPTIONS = [
  { value: 1, label: '集团' },
  { value: 2, label: '项目组' },
  { value: 3, label: '项目' },
  { value: 4, label: '项目子节点' },
] as const;

/** 新增券类型选项（含描述文字，用于新增券弹框）*/
export const CREATE_TYPES: Array<{ value: VoucherType; desc: string }> = [
  { value: 1, desc: '可用于抵扣现金，可设置成为"满×元，减×元"' },
  { value: 2, desc: '可为用户提供消费折扣' },
  { value: 3, desc: '凭券兑换物品，可用于提供消费送赠品服务' },
  { value: 5, desc: '可用于抵扣停车费用或停车时长' },
  { value: 4, desc: '即"通用券"，建议当以上四种无法满足需求时采用' },
  { value: 7, desc: '用于有场次信息的"活动"等业务中，用户可凭券入场' },
];
