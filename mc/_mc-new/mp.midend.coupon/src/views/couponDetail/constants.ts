/**
 * 券明细域展示映射常量
 */

/** 券类型名称映射 */
export const VOUCHER_TYPE_MAP: Record<number, string> = {
  1: '代金券',
  2: '折扣券',
  3: '兑换券',
  4: '优惠券',
  5: '停车券',
  7: '入场券',
};

/** 券类型选项 */
export const VOUCHER_TYPE_OPTIONS = [
  { value: 1, label: '代金券' },
  { value: 2, label: '折扣券' },
  { value: 3, label: '兑换券' },
  { value: 4, label: '优惠券' },
  { value: 5, label: '停车券' },
  { value: 7, label: '入场券' },
] as const;

/** 券状态标签配置 */
export const COUPON_STATE_MAP: Record<
  number,
  { label: string; type: 'success' | 'warning' | 'info' | '' }
> = {
  1: { label: '删除', type: 'info' },
  2: { label: '冻结', type: 'warning' },
  3: { label: '正常', type: 'success' },
};

/** 券状态选项（筛选用，仅正常/冻结） */
export const COUPON_STATE_OPTIONS = [
  { value: 3, label: '正常' },
  { value: 2, label: '冻结' },
] as const;

/** 券使用状态标签配置 */
type TagType = 'success' | 'info' | 'warning' | 'danger' | 'primary' | '';
export const USE_STATE_MAP: Record<number, { label: string; type: TagType }> = {
  1: { label: '已使用', type: 'success' },
  2: { label: '已过期', type: 'warning' },
  3: { label: '未使用', type: 'info' },
  4: { label: '转赠', type: 'primary' },
  5: { label: '已作废', type: 'danger' },
  6: { label: '废弃', type: 'info' },
};

/** 券使用状态选项（筛选用，仅未使用/已使用/已过期/已作废） */
export const USE_STATE_OPTIONS = [
  { value: 3, label: '未使用' },
  { value: 1, label: '已使用' },
  { value: 2, label: '已过期' },
  { value: 5, label: '已作废' },
] as const;

/** 券码来源选项 */
export const CODE_SOURCE_OPTIONS = [
  { value: false, label: '内部券' },
  { value: true, label: '三方券' },
] as const;

/** 创建主体类型选项 */
export const CREATE_NODE_TYPE_OPTIONS = [
  { value: 1, label: '集团' },
  { value: 2, label: '项目组' },
  { value: 3, label: '项目' },
  { value: 4, label: '项目子节点' },
] as const;

/** 创建主体类型映射 */
export const CREATE_NODE_TYPE_MAP: Record<number, string> = {
  1: '集团',
  2: '项目组',
  3: '项目',
  4: '项目子节点',
};

/** 转赠功能状态选项 */
export const DONATION_STATUS_OPTIONS = [
  { value: true, label: '允许转赠' },
  { value: false, label: '不可转赠' },
] as const;

/** 列表分组表头颜色（对齐 UE GroupHeader） */
export const GROUP_HEADER_COLORS: Record<string, { background: string; color: string }> = {
  券基础信息: { background: '#0ea5e9', color: '#ffffff' }, // sky-500
  归属用户信息: { background: '#10b981', color: '#ffffff' }, // emerald-500
  券使用条件: { background: '#f59e0b', color: '#ffffff' }, // amber-500
  发券信息: { background: '#06b6d4', color: '#ffffff' }, // cyan-500
  转赠信息: { background: '#8b5cf6', color: '#ffffff' }, // violet-500
  核销信息: { background: '#64748b', color: '#ffffff' }, // slate-500
  操作: { background: '#94a3b8', color: '#ffffff' }, // slate-400
};

/** 二级表头默认样式 */
export const SUB_HEADER_STYLE = {
  background: '#f8fafc', // slate-50
  color: '#475569', // slate-600
};

/** 生命周期变更类型 */
export const LIFE_CYCLE_CHANGE_TYPE_MAP: Record<number, string> = {
  1: '领取',
  2: '核销',
  3: '过期',
  4: '撤销核销',
  5: '退券（领取撤销）',
  6: '冻结',
  7: '删除',
  8: '转赠',
  9: '恢复',
  10: '合并',
};

/** 生命周期操作业务（缺 56，与后端枚举一致） */
export const LIFE_CYCLE_CHANGE_CHANNEL_MAP: Record<number, string> = {
  1: '猫管家',
  2: '后台',
  3: '口令核销',
  4: '会员系统',
  5: '停车',
  6: '开放平台',
  7: '团购',
  8: 'C端用户',
  9: '活动',
  10: '优惠',
  11: '抽奖',
  12: '签到',
  13: '打印发券',
  14: '后台发券',
  15: '积分换礼',
  16: '问卷调查',
  17: '兑换码',
  18: '满赠',
  19: '盒子',
  20: '收单',
  21: '礼品卡促销',
  22: '智能营销',
  23: '运动云勋章',
  24: '邀请',
  25: '电子印章',
  26: '电影院',
  27: '生日礼',
  28: '升级礼',
  29: '微信券系统',
  30: '开卡',
  31: 'IMS主动',
  32: 'IMS自动实时',
  33: 'IMS自动定时',
  34: '电商',
  35: '青蛙券',
  36: '社群-圈子',
  37: 'IMS主动(集团)',
  38: 'IMS自动实时(集团)',
  39: 'IMS自动定时(集团)',
  40: '满赠(集团)',
  41: '套餐大礼包',
  42: '买单',
  43: '定制扫码积分',
  44: '营销游戏',
  45: '白得',
  46: '领券中心',
  47: '定制任务机制系统',
  48: '天环广场试用商品券',
  49: '天环广场试用奖励',
  50: '勋章',
  51: '音乐喷泉',
  52: 'IFS定制消费积分换券',
  53: 'park1903储值卡券核销',
  54: '前滩太古里-智能跑道',
  55: 'IFS定制Office Club会员发券',
  57: '券码添加',
  58: '领取码添加',
  59: '定制积分换礼活动',
  60: '物品领取',
  61: '礼品包装',
  62: '到店打卡',
  63: '商户券营销',
  64: '预约抽签',
  65: '长宁八八定制停车券核销',
  66: '新鸿基撤销核销',
  67: '尚嘉中心-消费返现',
  68: '付费会员',
  69: '成都天府大悦城-定制新人礼',
  70: '券手动操作',
  71: '定制核销券',
  72: '企业微信',
  73: '支付宝专用金',
  74: '星河-提货卡',
  75: '电商（抖音）',
  76: '停车缴费加购',
  77: '宜家券系统',
  78: '型动计划',
};

/** 生命周期操作人账号类型 */
export const LIFE_CYCLE_OPERATION_TYPE_MAP: Record<number, string> = {
  1: '集团',
  2: '项目组',
  3: '项目',
  4: '项目子节点',
};
