/**
 * 券模板域接口 DTO 与 UE 表单类型
 * @description API 类型与 CardVoucher/V2 文档对齐；UE 表单类型用于前端表单状态
 */

/** 券类型 */
export type VoucherType = 1 | 2 | 3 | 4 | 5 | 7;

/** 有效期类型（API indateType） */
export type IndateType = 1 | 2 | 3 | 4;

/** 展示类型（API showType） */
export type ShowType = 1 | 2 | 3 | 4 | 6;

/** 周期类型（API dateCycleType） */
export type DateCycleType = 0 | 1 | 2 | 3;

/** 跳转类型（API jumpButton.jumpType） */
export type JumpType = 1 | 2 | 3;

/** 机构节点类型 */
export type OrgNodeType = 1 | 2 | 3 | 4;

/** UE 券码有效期模式 */
export type ValidityMode = 2 | 3 | 4;

/** UE 券码展示模式 */
export type CodeDisplayMode = 1 | 2 | 6;

/** UE 跳转方式 */
export type CtaType = 1 | 2 | 3;

/** 跳转按钮（API 结构） */
export interface JumpButton {
  show: boolean;
  name: string;
  jumpType: JumpType;
  jumpUrl: string;
  systemPage: string;
  /** 小程序 appid (jumpType=3) */
  miniAppId?: string;
  /** 小程序 path (jumpType=3) */
  miniPath?: string;
  /** 小程序 extraData (jumpType=3) */
  miniExtraData?: string;
}

/** 机构节点 */
export interface CardVoucherRuleOrgDTO {
  nodeType: OrgNodeType;
  nodeId: number;
  parentId: number;
  nodeName: string;
  /** 是否选中（新增/编辑提交 orgSendList / orgVerifyList 时传 true） */
  selected?: boolean;
  /** 多级节点名拼接，如：项目节点名/项目子节点名 */
  nodeNameDesc?: string;
  /** 关联节点 ID 串，使用 / 分隔，例如：31/11 */
  relatedIdStr?: string;
}

/** 可用时段条目（API dptList） */
export interface DailyPeriodTimeDTO {
  week: number;
  timeBegin: string;
  timeEnd: string;
}

/** 可用时段项（仅星期，无时段限制） */
export type PartTimeDTO = number;

/** 券模板新增/编辑 DTO（与 API 文档 CardVoucherRuleV2DTO 对齐） */
export interface CardVoucherRuleV2DTO {
  id?: string;
  /** 券模板编码（编辑时必传） */
  ruleNo?: string;
  /** 模板编号（创建后自动生成，编辑时返回） */
  voucherCode?: string;
  /** 券名称 ≤20汉字 */
  name: string;
  /** 副标题 ≤18汉字 */
  subtitle?: string;
  /** 券类型（从 URL 获取） */
  type: VoucherType;
  /** 展示类型 1=二维码 2=条形码 3=第三方条形码 4=第三方二维码 6=不展示 */
  showType: ShowType;
  /** 券说明（优惠内容） */
  description?: string;
  /** 券图片 URL */
  picUrl?: string;
  /** 使用说明（API: useDesc） */
  useDesc: string;
  /** 有效期类型 1=无(入场券) 2=固定 3=相对天数 4=相对周期 */
  indateType: IndateType;
  /** 固定有效期起 */
  fixedDateBegin?: string;
  /** 固定有效期止 */
  fixedDateEnd?: string;
  /** 相对延迟生效天数 */
  delayEffectiveDays?: number;
  /** 相对延迟生效时间 */
  delayEffectiveTime?: string;
  /** 相对生效天数 */
  effectiveDays?: number;
  /** 相对生效时间 */
  effectiveTime?: string;
  /** 周期类型 0=无 1=当周 2=当月 3=当年 */
  dateCycleType?: DateCycleType;
  /** 是否到期提醒 */
  isExpireMsg: boolean;
  /** 到期提醒时间（嵌套结构，API: expireMsgTime） */
  expireMsgTime?: { ahead: number; noticeTime: string };
  /** 到期提醒内容 */
  expireMsg?: string;
  /** 是否允许转赠 */
  isDonation: boolean;
  /** 转赠次数 */
  donationCount?: number;
  /** 是否适用门店（地理范围限制） */
  isUseDist: boolean;
  /** 使用范围距离（公里，API: distKM） */
  distKM?: number;
  /** 库存数量 */
  storeCount: number;
  /** 是否第三方码 */
  isThirdVCode: boolean;
  /** 三方券模板编号 */
  tprNo?: string;
  /** 三方名 */
  tprName?: string;
  /** 三方券自定义参数 */
  tprCustomParam?: string;
  /** 周期类型 1=每天 2=每周 3=每月 */
  cycleType?: number;
  /** 周期值 */
  cycleValue?: string;
  /** 可用时段起 */
  timeSlotStart?: string;
  /** 可用时段止 */
  timeSlotEnd?: string;
  /** 可用时段列表（选中星期即传） */
  partTimeList?: PartTimeDTO[];
  /** 时段限制列表（启用时段限制时传） */
  dptList?: DailyPeriodTimeDTO[];
  /** 跳转按钮 */
  jumpButton: JumpButton;
  /** 核销业务类型 */
  useChannelList: number[];
  /** 发码业务类型 */
  sendChannelList: number[];
  /** 是否全部发放渠道 */
  isAllSendChannel?: boolean;
  /** 发放组织列表（必填） */
  orgSendList?: CardVoucherRuleOrgDTO[];
  /** 核销组织列表（必填，size ≤ 1300） */
  orgVerifyList?: CardVoucherRuleOrgDTO[];
  /** 兑换说明 / 入场说明（兑换券 type=3、入场券 type=7） */
  exchangeInfo?: string;
  /** 优惠说明（优惠券 type=4，必填 ≤300字） */
  youHuiInfo?: string;
  /** 停车抵扣时长（分钟，停车券 type=5，条件必填） */
  insteadTime?: number;
  /** 创建方节点 ID */
  createNodeId?: number;
  /** 创建方节点类型 */
  createNodeType?: OrgNodeType;
  /** 创建方节点名称 */
  createNodeName?: string;
  /** 是否将核销方修改应用至所有已发出的券 */
  applyToAll?: boolean;
  /** 券模板有效期起（日期+时间） */
  validStartTime?: string;
  /** 券模板有效期止（日期+时间） */
  validEndTime?: string;
  /** 单张成本 */
  singleCosts?: number;
  /** 单张补贴 */
  subsidy?: number;
  /** 减免金额（代金券） */
  reduceMoney?: number;
  /** 折扣金额（折扣券） */
  discountAmount?: number;
  /** 抵扣金额（停车券） */
  insteadMoney?: number;
  /** 抵扣条件（代金券：消费满多少可用） */
  deductible?: number;
  /** 优惠内容描述 */
  descriptionDetail?: string;
}

/** UE 表单状态类型（前端表单使用，提交时转为 CardVoucherRuleV2DTO） */
export interface VoucherFormData {
  // Step 1: 基础信息
  voucherCode: string;
  name: string;
  subTitle: string;
  unitCost: string;
  unitSubsidy: string;
  discountAmount: string;
  conditionAmount: string;
  /** 停车券优惠类型: fee=抵消停车费 duration=抵消停车时长 */
  parkingBenefitType: 'fee' | 'duration' | '';
  /** 停车券优惠值（金额或分钟数） */
  parkingBenefitValue: string;
  transferEnabled: boolean;
  transferCount: string;
  creator: number;
  issuer: number[];
  verifier: number[];
  // Step 2: 使用规则
  thirdPartyCodeEnabled: boolean;
  thirdPartyTemplateId: string;
  thirdPartyName: string;
  thirdPartyCustomParams: string;
  stock: string;
  templateStart: string;
  templateEnd: string;
  validityMode: ValidityMode;
  fixedStartDate: string;
  fixedEndDate: string;
  afterReceiveStartDay: number;
  afterReceiveStartTime: string;
  afterReceiveEndDay: number;
  afterReceiveEndTime: string;
  afterReceiveCycleUnit: number;
  enableDailyTimeSlots: boolean;
  availableWeekdays: number[];
  dailyTimeSlots: Array<{ id: string; start: string; end: string }>;
  codeDisplayMode: CodeDisplayMode;
  ctaEnabled: boolean;
  ctaName: string;
  ctaType: CtaType;
  ctaSystemPage: string;
  ctaCustomUrl: string;
  ctaMiniAppId: string;
  ctaMiniPath: string;
  ctaMiniExtraData: string;
  issueBizAll: boolean;
  issueBiz: number[];
  verifyBiz: number[];
  usageRule: string;
  usageScopeEnabled: boolean;
  usageScopeDistance: string;
  messageReminderEnabled: boolean;
  expirationReminderDaysBefore: string;
  expirationReminderTime: string;
  /** 核销方修改是否应用至所有已发出的券 */
  applyToAll: boolean;
}

/** geteditdata 响应（扁平结构，字段直接在 data 上） */
export interface VoucherEditDataResult extends CardVoucherRuleV2DTO {
  orgSendList: CardVoucherRuleOrgDTO[];
  orgVerifyList: CardVoucherRuleOrgDTO[];
  /** 是否允许展示「核销方应用配置」 */
  canApplyAll?: boolean;
}

/** getdetail 响应 */
export interface VoucherDetailResult {
  cardVoucherRule: CardVoucherRuleV2DTO;
}

export type VoucherAddParams = CardVoucherRuleV2DTO;
export type VoucherModifyParams = CardVoucherRuleV2DTO;

/** 券模板列表查询参数（V2） */
export interface VoucherListParams {
  mallID?: number;
  pageSize: number;
  pageIndex: number;
  ruleNo?: string;
  name?: string;
  type?: number;
  ruleStatus?: number;
  hasDraft?: boolean;
  auditStatus?: number;
  isThirdVCode?: boolean;
  isDonation?: boolean;
  createNodeType?: number;
  createNodeID?: number;
  orgSendNodeID?: number;
  orgVerifyNodeID?: number;
  tprName?: string;
  createTimeBegin?: string;
  createTimeEnd?: string;
  updateTimeBegin?: string;
  updateTimeEnd?: string;
  isStock?: boolean;
}

/** 券模板列表单条记录 */
export interface VoucherListItem {
  id?: number;
  ruleNo: string;
  name: string;
  type: number;
  ruleStatus: number;
  hasDraft: boolean;
  auditStatus: number;
  validStartTime?: string;
  validEndTime?: string;
  indateDesc?: string;
  isThirdVCode: boolean;
  showCouponCodeExportButton?: boolean;
  tprName?: string;
  descriptionDetail?: string;
  deductible?: number;
  singleCosts?: number;
  subsidy?: number;
  codeValidStart?: string;
  codeValidEnd?: string;
  storeCount?: number;
  storeOverCount?: number;
  createNodeName?: string;
  orgSendList?: CardVoucherRuleOrgDTO[];
  orgVerifyList?: CardVoucherRuleOrgDTO[];
  isDonation: boolean;
  createTime?: string;
  updateTime?: string;
  updateName?: string;
  // 减免金额（按类型）
  reduceMoney?: number;
  discountAmount?: number;
  insteadMoney?: number;
  insteadTime?: number;
  exchangeInfo?: string;
  youHuiInfo?: string;
}

/** 券模板列表响应 */
export interface VoucherListResult {
  total: number;
  list: VoucherListItem[];
}
