export const SearchParams = {
  proj: ['mallId', 'mallEntType', 'prodCode', 'prodStatus'],
  identification: [
    'orderNo',
    'createTime',
    'submitTime',
    'mainProcessStatus',
    'shopId',
    'tradeTime',
    'completeTime',
    'aiIdentifyStatus',
    'batchStatus',
    'manualIdentify',
    'manualIdentifyOwner',
    'userId',
    'mobile',
    'consumeStatus',
    'consumeTradeID',
    'batchNo',
    'aiFormNo',
    'manualFormNo',
    'riskSiftStatus',
    'riskFormNo',
    'groupId',
    'mallId',
    'sourceChannel',
  ],
  consum: [
    'orderDetailNo',
    'createTime',
    'submitTime',
    'mainProcessStatus',
    'aiIdentifyStatus',
    'shopId',
    'tradeTime',
    'completeTime',
    'manualIdentify',
    'manualIdentifyOwner',
    'userId',
    'mobile',
    'orderNo',
    'batchNo',
    'batchStatus',
    'groupId',
    'mallId',
    'sourceChannel',
  ],
  aiIdentify: [
    'formNo',
    'createTime',
    'submitTime',
    'identifyStatus',
    'shopId',
    'mainProcessStatus',
    'tradeTime',
    'completeTime',
    'manualIdentify',
    'manualIdentifyOwner',
    'userId',
    'mobile',
    'orderNo',
    'orderDetailNo',
    'batchNo',
    'batchStatus',
    'riskSiftStatus',
    'riskFormNo',
    'groupId',
    'mallId',
    'sourceChannel',
  ],
  arIdentify: [
    'formNo',
    'completeTime',
    'submitTime',
    'identifyStatus',
    'identifyOwner',
    'userId',
    'mobile',
    'shopId',
    'mainProcessStatus',
    'orderNo',
    'orderDetailNo',
    'aiFormNo',
    'finalIdentifyUserId',
    'tradeTime',
    'batchNo',
    'batchStatus',
    'groupId',
    'mallId',
    'reIdentify',
    'reIdentifyReason',
    'sourceChannel',
  ],
  shop: ['shopId', 'openAIIdentify', 'billCheckStatus', 'billTruthCheck', 'billTypeCheck', 'currentMallCheck', 'directManualIdentify', 'hasBlock', 'shopReceiptMode', 'mallReceiptMode'],
  worklist: [
    'manualFormItemNo',
    'completeTime',
    'submitTime',
    'identifyStatus',
    'identifyWorkType',
    'orderNo',
    'orderDetailNo',
    'aiFormNo',
    'manualFormNo',
    'reIdentifyReason',
    'groupId',
    'mallId',
    'shopId',
    'creator',
  ],
  riskscreen: [
    'riskFormNo',
    'orderNo',
    'riskSiftStatus',
    'submitTime',
    'completeTime',
    'riskReviewTime',
    'riskReviewerName',
    'returnBonusFlag',
    'returnBonusStatus',
    'freezeUserFlag',
    'userId',
    'mobile',
    'consumeTime',
    'shopId',
  ],
  mission: [
    'missionId',
    'missionStatus',
    'createTime',
    'completeTime',
    'creator',
    'auditOperateOwner',
  ],
  missionDetail: [
    'auditFormNo',
    'orderNo',
    'missionId',
    'auditStatus',
    'identifyStatus',
    'consumeStatus',
    'consumeShopId',
    'tradeTime',
    'completeTime',
    'mobile',
    'userId',
    'createTime',
    'auditorName',
    'auditCompleteTime'
  ],
  rulesList: [
    'ruleName',
    'mallIdList',
    'effectiveTimeType',
    'triggerTypeList',
    'triggerMethod',
    'clientShowType',
    'serverInterceptType',
    'serverActionType',
    'triggerTimesMin',
    'triggerTimesMax',
    'status',
  ],
  replenishList: [
    'auditNo',
    'createTime',
    'submitTime',
    'auditStatus',
    'userId',
    'mobile',
    'shopId',
    'aiFormNo',
    'finalIdentifyUserId',
    'tradeTime',
    'auditFinishTime',
    'consumeStatus',
  ],
  revise: [
    'reviseNo',
    'orderNo',
    'reviseTime',
    'reviseCreateType',
    'associatedOrderNo',
    'completeTime',
    'userId',
    'mobile',
    'refundAndPointsStatus',
    'invalidStatus',
    'consumeStatus',
    'reviseItemInfoStr',
    'reviseUserName',
    'reviseType',
    'consumeDealType',
    'reviseItemInfoTypes'
  ],
}

//系统环境枚举
export const EnvironmentEnum = [
  { label: '开发环境', value: 'DEV' },
  { label: '测试环境', value: 'TEST' },
  { label: '预发布环境', value: 'SIMULATION' },
  { label: '生产环境', value: 'PRODUCT' },
]

export const MallEntTypeEnum = [
  { label: '正式', value: 1 },
  { label: '测试', value: 2 },
]

export const ProdStatusEnum = [
  { label: '未开始', value: 0 },
  { label: '正常', value: 1 },
  { label: '预警', value: 2 },
  { label: '手动停用', value: 3 },
  { label: '过期停用', value: 4 },
  { label: '过期占用信用', value: 5 },
]

//数据状态枚举
export const ShopStatusEnum = [
  { label: '正常', value: 1 },
  { label: '冻结', value: 0 },
  { label: '删除', value: -1 },
]

//是否
export const BooleanEnum = [
  { label: '是', value: true },
  { label: '否', value: false },
]

//识别状态
export const OperateTypeEnum = [
  { label: '待识别', value: 0 },
  { label: '识别通过', value: 1 },
  { label: '识别中', value: 2 },
  { label: '识别驳回', value: 3 },
  { label: '指派商场', value: 4 },
  { label: '指派平台', value: 6 },
  { label: '跳过', value: 7 },
  { label: '工单作废', value: 8 },
  { label: '商场介入', value: 9 },
]

//识别方类型枚举
export const IdentifyOwnerEnum = [
  { label: 'AI', value: 1 },
  { label: '平台', value: 2 },
  { label: '商场', value: 3 },
  { label: '风险筛查', value: 4 },
]

export const ArIdentifyOwnerEnum = [
  { label: '平台', value: 2 },
  { label: '商场', value: 3 },
]

// 票据检查状态
export const BillCheckStatusEnum = [
  { label: '待配置', value: 1 },
  { label: '配置成功', value: 2 },
  { label: '配置失败', value: 3 },
]

// 票据类型枚举
export const BillTypeEnum = [
  { label: '支付渠道账单', value: 1 },
  { label: '点菜单', value: 2 },
  { label: '发票', value: 3 },
  { label: '非票据', value: 4 },
  { label: '结账单', value: 5 },
  { label: '客用单', value: 6 },
  { label: '签购单', value: 7 },
  { label: '消费清单', value: 8 },
  { label: '预结单', value: 9 },
  { label: '手写收据', value: 10 },
  { label: '外卖单', value: 11 },
]


// 票据类型枚举(允许通过票据类型)
export const WhiteBillTypeEnum = [
  // { label: '支付渠道账单', value: 1 },
  { label: '点菜单', value: 2 },
  // { label: '发票', value: 3 },
  // { label: '非票据', value: 4 },
  { label: '结账单', value: 5 },
  { label: '客用单', value: 6 },
  { label: '签购单', value: 7 },
  { label: '消费清单', value: 8 },
  { label: '预结单', value: 9 },
  // { label: '手写收据', value: 10 },
]

// 票据类型枚举(驳回)
export const BillType2Enum = [
  // { label: '支付渠道账单', value: 1 },
  // { label: '点菜单', value: 2 },
  { label: '发票', value: 3 },
  { label: '非票据', value: 4 },
  // { label: '结账单', value: 5 },
  // { label: '客用单', value: 6 },
  { label: '签购单', value: 7 },
  // { label: '消费清单', value: 8 },
  // { label: '预结单', value: 9 },
  { label: '手写收据', value: 10 },
]

// 消费积分状态枚举
export const ConsumeBonusStatusEnum = [
  { label: '待积分', value: 0 },
  { label: '积分审核中', value: 1 },
  { label: '积分成功', value: 2 },
  { label: '积分失败', value: 3 },
]

// 是否本商场校验结果枚举
export const CurrentMallIdentifyResultEnum = [
  { label: '通过', value: 1 },
  { label: '不通过', value: 2 },
  { label: '未开启识别', value: 98 },
]

// 票据类型枚举
export const FieldTypeEnum = [
  { label: '商户', value: 1 },
  { label: '金额', value: 2 },
  { label: '识别消费时间', value: 3 },
  { label: '交易流水号', value: 4 },
  { label: '设备号(POS机号)', value: 5 },
]

// 识别状态
export const IdentifyStatusEnum = [
  { label: '待识别', value: 0 },
  { label: '识别通过', value: 1 },
  { label: '识别中', value: 2 },
  { label: '识别驳回', value: 3 },
  { label: '指派商场', value: 4 },
  { label: '指派平台', value: 6 },
  { label: '跳过', value: 7 },
  { label: '工单作废', value: 8 },
  { label: '超时回收', value: 9 },
  { label: '商场介入', value: 10 },
  { label: '超时未完成', value: 11 },
  { label: '用户取消提交', value: 98 },
  { label: '优先审核', value: 99 },
]

export const IdentifyStatusBEnum = [
  { label: '待识别', value: 0 },
  { label: '识别完成', value: 1 },
  { label: '识别中', value: 2 },
  { label: '识别完成', value: 3 },
  { label: '指派商场', value: 4 },
  { label: '指派平台', value: 6 },
  { label: '跳过', value: 7 },
  { label: '工单作废', value: 8 },
  { label: '超时回收', value: 9 },
  { label: '商场介入', value: 10 },
  { label: '超时未完成', value: 11 },
  { label: '用户取消提交', value: 98 },
  { label: '优先审核', value: 99 },
]

export const ArIdentifyStatusEnum = [
  { label: '待识别', value: 0 },
  { label: '识别中', value: 2 },
  { label: '识别完成', value: 1 },
]

export const BillIdentifyStatusEnum = [
  { label: '待识别', value: 0 },
  { label: '识别通过', value: 1 },
  { label: '识别中', value: 2 },
  { label: '识别驳回', value: 3 },
  { label: '用户取消提交', value: 98 },
]

export const CustomIdentifyStatusEnum = [
  { label: '待识别', value: 0 },
  { label: '识别通过', value: 1 },
  { label: '识别中', value: 2 },
  { label: '识别驳回', value: 3 },
  { label: '用户取消提交', value: 98 },
]

export const AiIdentifyStatusEnum = [
  { label: '识别通过', value: 1 },
  { label: '识别驳回', value: 3 },
]

export const WorkIdentifyStatusEnum = [
  { label: '识别通过', value: 1 },
  { label: '识别中', value: 2 },
  { label: '识别驳回', value: 3 },
  { label: '指派商场', value: 4 },
  { label: '跳过', value: 7 },
  { label: '工单作废', value: 8 },
  { label: '超时回收', value: 9 },
  { label: '商场介入', value: 10 },
  { label: '超时未完成', value: 11 },
]

// 审核工单类型枚举
export const IdentifyWorkTypeEnum = [
  { label: '初审', value: 1 },
  { label: '复审', value: 2 },
]

export const SourceChannelEnum = [
  { label: '拍照提交', value: 1 },
  { label: '订单截图上传', value: 2 },
]

// 进入人工识别依据枚举
export const ManualIdentifyReasonEnum = [
  { label: '全局金额门槛', value: 1 },
  { label: '指定商户人工识别', value: 2 },
  { label: '用户选择人工', value: 3 },
  { label: '商户金额门槛', value: 4 },
  { label: '触发自定义规则', value: 5 },
  { label: '全局消费日期限制', value: 6 },
  { label: '异常金额进人工', value: 7 },
  { label: '订单截图上传', value: 8 },
]

// 工单操作日志 - 操作方
export const OperateSourceEnum = [
  { label: '平台', value: 1 },
  { label: '商场', value: 2 },
]

// 复审来源原因枚举
export const ReIdentifyReasonEnum = [
  { label: '跳过', value: 1 },
  { label: '初审不一致', value: 2 },
  { label: '优先审核', value: 3 },
]

// 驳回配置类型
export const RejectConfigTypeEnum = [
  { label: '标准', value: 1 },
  { label: '自定义', value: 2 },
]

// 商户来源枚举
export const ShopSourceEnum = [
  { label: '小票', value: 1 },
  { label: '第三方', value: 2 },
]

// 真伪识别结果枚举
export const TruthIdentifyResultEnum = [
  { label: '通过', value: 1 },
  { label: '不通过', value: 2 },
  { label: '未开启识别', value: 98 },
]

// 票类型识别结果枚举
export const TypeIdentifyResultEnum = [
  { label: '支付渠道账单', value: 1 },
  { label: '点菜单', value: 2 },
  { label: '发票', value: 3 },
  { label: '非票据', value: 4 },
  { label: '结账单', value: 5 },
  { label: '客用单', value: 6 },
  { label: '签购单', value: 7 },
  { label: '消费清单', value: 8 },
  { label: '预结单', value: 9 },
  { label: '手写收据', value: 10 },
  { label: '外卖单', value: 11 },
  { label: '未开启识别', value: 98 },
  { label: '非票', value: 99 },
]

export const TypeIdentifyResult2Enum = [
  { label: '非票据', value: 4 },
  { label: '支付渠道账单', value: 1 },
  { label: '点菜单', value: 2 },
  { label: '发票', value: 3 },
  { label: '结账单', value: 5 },
  { label: '客用单', value: 6 },
  { label: '签购单', value: 7 },
  { label: '消费清单', value: 8 },
  { label: '预结单', value: 9 },
  { label: '手写收据', value: 10 },
  { label: '外卖单', value: 11 },
]

// 识别模式枚举
export const IdentifyModeEnum = [
  { label: 'AI识别', value: 1 },
  { label: '票面文字识别', value: 2 },
]

// 数据状态枚举
export const BizStatusEnum = [
  { label: '正常', value: 1 },
  { label: '冻结', value: 2 },
  { label: '删除', value: 3 },
]

// 数据状态枚举 用于中心专库中使用的状态枚举值
export const StatusEnum = [
  { label: '正常', value: 1 },
  { label: '冻结', value: 0 },
  { label: '删除', value: -1 },
]

export const SettlementBaseEnum = [
  { label: '未计费', value: 0 },
  { label: '全局金额门槛', value: 1 },
  { label: '指定商户', value: 2 },
  { label: '商户金额门槛', value: 4 },
  { label: '自定义规则', value: 5 },
]

export const RiskSiftStatusEnum = [
  { label: '待筛查', value: 1 },
  { label: '风险移除', value: 2 },
  { label: '风险认定', value: 3 },
]

export const AiMarkRiskTypeListEnum = [
  { label: '疑似电子篡改', value: 1 },
  { label: '疑似手写篡改', value: 2 },
  { label: '疑似异常金额', value: 3 },
  { label: '疑似异常日期', value: 4 },
  { label: '自定义规则', value: 5 },
]

export const ConsumeStatusEnum = [
  { label: '待积分', value: 0 },
  { label: '积分审核中', value: 1 },
  { label: '积分成功', value: 2 },
  { label: '积分失败', value: 3 },
  { label: '无需积分', value: 4 },
]

export const ReturnBonusStatusEnum = [
  { label: '成功', value: 1 },
  { label: '失败', value: 2 },
]

export const MissionStatusEnum = [
  { label: '待执行', value: 1 },
  { label: '执行中', value: 2 },
  { label: '已完成', value: 3 },
  { label: '已超期', value: 4 },
  { label: '已终止', value: 5 },
]

export const auditOperateOwnerEnum = [
  { label: '平台', value: 1 },
  { label: '商场', value: 2 },
]

export const AuditStatusEnum = [
  { label: '待审计', value: 1 },
  { label: '审计中', value: 2 },
  { label: '审计完成', value: 3 },
]

export const MainProcessStatusEnum = [
  { label: '待识别', value: 0 },
  { label: '识别通过', value: 1 },
  { label: '识别中', value: 2 },
  { label: '识别驳回', value: 3 },
  { label: '未提交', value: 4 },
  { label: '待提交', value: 5 },
  { label: '已提交处理中', value: 6 },
  { label: '禁止提交', value: 7 },
  { label: '识别终止', value: 8 },
]

export const BatchStatusEnum = [
  { label: '是', value: 0 },
  { label: '否', value: 1 },
]

export const BooleanCheckEnum = [
  { label: '是', value: 0 },
  { label: '否', value: 1 },
  { label: '跟随全局', value: 2 },
]

export const BooleanFullEnum = [
  { label: '是', value: true },
  { label: '否', value: false },
]

export const ReceiptModeEnum = [
  { label: '风眼', value: 1 },
  { label: '扫描仪', value: 2 },
]

export const TruthIdentifyValueEnum = [
  { label: '真实票据', value: 0 },
  { label: '电子篡改', value: 1 },
  { label: '屏拍票据', value: 2 },
  { label: '手写篡改', value: 3 },
  { label: '打印伪造', value: 4 },
]

export const EffectiveTimeTypeEnum = [
  { label: '全部时间', value: 1 },
  { label: '工作日', value: 2 },
  { label: '节假日和公休日', value: 3 },
]

export const TriggerTypeListEnum = [
  { label: '票类', value: 1 },
  { label: '关键词', value: 2 },
  { label: '商户', value: 3 },
  { label: '金额', value: 4 },
  { label: '日期', value: 5 },
  { label: '风险票据', value: 6 },
]

export const TriggerMethodEnum = [
  { label: '全部满足', value: 1 },
  { label: '任意', value: 2 },
]

export const ClientShowTypeEnum = [
  { label: '拒绝', value: 1 },
  { label: '仅首次拒绝', value: 2 },
  { label: '放行', value: 3 },
]

export const ServerInterceptTypeEnum = [
  { label: '拦截', value: 1 },
  { label: '不拦截', value: 2 },
]

export const ServerActionTypeEnum = [
  { label: '转猫酷人工识别', value: 1 },
  { label: '转商场识别与审核', value: 2 },
  { label: '转风险票据筛查', value: 3 },
  { label: '系统直接处理', value: 4 },
  { label: '搁置并完结', value: 5 },
  { label: '完结', value: 6 },
]

export const RuleStatusEnum = [
  { label: '草稿', value: 1 },
  { label: '启用', value: 2 },
]

export const LegalityEnum = [
  { label: '合法', value: 1 },
  { label: '不合法', value: 2 },
]

export const ReplenishAuditStatusEnum = [
  { label: '待审核', value: 1 },
  // { label: '审核中', value: 2 },
  { label: '审核通过', value: 3 },
  { label: '审核驳回', value: 4 },
]

export const ReviseCreateTypeEnum = [
  { label: '消费票据识别主单', value: 1 },
  { label: '风险筛查', value: 2 },
  { label: '审计', value: 3 },
]

export const InvalidStatusEnum = [
  { label: '成功', value: 0 },
  { label: '失败', value: 1 },
  { label: '未作废', value: 2 },
]

export const RefundAndPointsStatusEnum = [
  { label: '成功', value: 0 },
  { label: '失败', value: 1 },
]

export const ReviseTypeEnum = [
  { label: '修订已有识别信息', value: 1 },
  { label: '驳回票据', value: 2 },
]

export const ConsumeDealTypeEnum = [
  { label: '不作调整', value: 1 },
  { label: '作废原消费积分记录', value: 2 },
  { label: '作废并重新录入消费积分', value: 3 },
  { label: '新增消费积分', value: 4 },
]

const allOptions = {
  EnvironmentEnum,
  ShopStatusEnum,
  BooleanEnum,
  BillCheckStatusEnum,
  BillTypeEnum,
  WhiteBillTypeEnum,
  ConsumeBonusStatusEnum,
  CurrentMallIdentifyResultEnum,
  FieldTypeEnum,
  IdentifyStatusEnum,
  IdentifyWorkTypeEnum,
  ManualIdentifyReasonEnum,
  OperateSourceEnum,
  ReIdentifyReasonEnum,
  RejectConfigTypeEnum,
  ShopSourceEnum,
  TruthIdentifyResultEnum,
  TypeIdentifyResultEnum,
  BizStatusEnum,
  StatusEnum,
  IdentifyOwnerEnum,
  ProdStatusEnum,
  MallEntTypeEnum,
  IdentifyModeEnum,
  SettlementBaseEnum,
  BillType2Enum,
  RiskSiftStatusEnum,
  ReturnBonusStatusEnum,
  AiMarkRiskTypeListEnum,
  ConsumeStatusEnum,
  MissionStatusEnum,
  auditOperateOwnerEnum,
  AuditStatusEnum,
  MainProcessStatusEnum,
  BatchStatusEnum,
  ReceiptModeEnum,
  BooleanCheckEnum,
  TruthIdentifyValueEnum,
  EffectiveTimeTypeEnum,
  TriggerTypeListEnum,
  TriggerMethodEnum,
  ClientShowTypeEnum,
  ServerInterceptTypeEnum,
  ServerActionTypeEnum,
  RuleStatusEnum,
  LegalityEnum,
  ArIdentifyStatusEnum,
  TypeIdentifyResult2Enum,
  BooleanFullEnum,
  IdentifyStatusBEnum,
  ReplenishAuditStatusEnum,
  ReviseCreateTypeEnum,
  InvalidStatusEnum,
  RefundAndPointsStatusEnum,
  ReviseTypeEnum,
  ConsumeDealTypeEnum,
  SourceChannelEnum,
}

export function reverseOptions(optionsName: String) {
  if (!optionsName) return {}
  return allOptions[optionsName].reduce((a, b: any) => ({ ...a, [b.value]: b.label }), {})
}
