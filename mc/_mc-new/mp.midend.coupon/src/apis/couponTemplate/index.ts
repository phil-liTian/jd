/**
 * 券模板域接口封装
 * @description 承担 UI 入参 → API 入参转换，使用 defHttp 发起请求
 *   禁止在 views/components 直接 import defHttp，统一走本模块
 */
import { defHttp } from '@/apis/index';
import type {
  CardVoucherRuleV2DTO,
  CardVoucherRuleOrgDTO,
  DateCycleType,
  VoucherFormData,
  VoucherAddParams,
  VoucherEditDataResult,
  VoucherModifyParams,
  VoucherListParams,
  VoucherListResult,
  VoucherListItem,
  OrgNodeType,
} from '@/types/couponTemplate';

/** jd-project-selector 选中项 / 接口 OrgDTO 的宽松入参（兼容 PascalCase） */
type SelectorRawItem = {
  code?: number | string;
  id?: number | string;
  nodeId?: number | string;
  NodeId?: number | string;
  NodeID?: number | string;
  name?: string;
  nodeName?: string;
  NodeName?: string;
  type?: number | string;
  nodeType?: number | string;
  NodeType?: number | string;
  parentId?: number | string;
  ParentId?: number | string;
  ParentID?: number | string;
  relatedId?: string;
  relatedIdStr?: string;
  RelatedIdStr?: string;
  nodeNameDesc?: string;
  NodeNameDesc?: string;
  selected?: boolean;
  Selected?: boolean;
};

function pickRaw(item: SelectorRawItem, ...keys: (keyof SelectorRawItem)[]): unknown {
  for (const key of keys) {
    const val = item[key];
    if (val !== undefined && val !== null) return val;
  }
  return undefined;
}

/** 选择器选中项 / 已保存 OrgDTO → 提交用 CardVoucherRuleOrgDTO */
export function selectorItemToOrg(item: SelectorRawItem): CardVoucherRuleOrgDTO | null {
  // 接口 OrgDTO 用 nodeId；选择器 confirm 用 code。绝不能先读 id：
  // geteditdata 项常带 id:0，先读 id 会把有效 nodeId 全丢掉。
  const fromApi = pickRaw(item, 'nodeId', 'NodeId', 'NodeID');
  const fromSelector = pickRaw(item, 'code', 'id');
  const nodeId = Number(fromApi ?? fromSelector) || 0;
  if (!nodeId) return null;
  const relatedIdStr = pickRaw(item, 'relatedIdStr', 'RelatedIdStr', 'relatedId');
  const nodeName = String(pickRaw(item, 'name', 'nodeName', 'NodeName') ?? '');
  const selectedRaw = pickRaw(item, 'selected', 'Selected');
  return {
    nodeType: (Number(pickRaw(item, 'type', 'nodeType', 'NodeType')) || 0) as OrgNodeType,
    nodeId,
    parentId: Number(pickRaw(item, 'parentId', 'ParentId', 'ParentID') ?? 0) || 0,
    nodeName,
    // geteditdata 整棵树带 selected；选择器确认项无该字段时默认 true
    selected: selectedRaw === undefined ? true : isSelectedTrue(selectedRaw),
    ...(item.nodeNameDesc || item.NodeNameDesc || nodeName
      ? { nodeNameDesc: String(item.nodeNameDesc ?? item.NodeNameDesc ?? nodeName) }
      : {}),
    ...(relatedIdStr ? { relatedIdStr: String(relatedIdStr) } : {}),
  };
}

/** selected 兼容 true/1/"true"；注意 Boolean("false")===true，不能直接 Boolean() */
function isSelectedTrue(val: unknown): boolean {
  if (val === true || val === 1 || val === '1') return true;
  if (val === false || val === 0 || val === '0') return false;
  if (typeof val === 'string') return val.toLowerCase() === 'true';
  return Boolean(val);
}

function unwrapSource(source: unknown): unknown {
  if (source && typeof source === 'object' && '__v_isRef' in source) {
    return (source as unknown as { value: unknown }).value;
  }
  return source;
}

function asItemList(source: unknown): SelectorRawItem[] {
  const unwrapped = unwrapSource(source);
  if (Array.isArray(unwrapped)) {
    return unwrapped.filter(item => item != null && typeof item === 'object') as SelectorRawItem[];
  }
  if (unwrapped && typeof unwrapped === 'object') return [unwrapped as SelectorRawItem];
  return [];
}

/** 合并多个来源（confirm 回调、confirmedItems、编辑回填）为去重后的 OrgDTO 列表 */
export function collectSelectorOrgs(...sources: unknown[]): CardVoucherRuleOrgDTO[] {
  const byId = new Map<number, CardVoucherRuleOrgDTO>();
  for (const source of sources) {
    for (const raw of asItemList(source)) {
      const org = selectorItemToOrg(raw);
      if (org) byId.set(org.nodeId, org);
    }
  }
  return [...byId.values()];
}

/**
 * geteditdata 的 orgSendList/orgVerifyList 是整棵树，仅取 selected===true；
 * 若列表项均无 selected 字段，则视为已是选中列表。
 * 若过滤结果为空则回退全量，避免编辑页绑成空数组。
 */
export function pickSelectedOrgs(...sources: unknown[]): CardVoucherRuleOrgDTO[] {
  const rawItems = sources.flatMap(source => asItemList(source));
  const hasSelectedFlag = rawItems.some(
    item => item.selected !== undefined || item.Selected !== undefined
  );
  const orgs = collectSelectorOrgs(...sources);
  if (!hasSelectedFlag) return markSelected(orgs);
  const picked = orgs.filter(o => o.selected === true);
  return markSelected(picked.length ? picked : orgs);
}

function markSelected(orgs: CardVoucherRuleOrgDTO[]): CardVoucherRuleOrgDTO[] {
  return orgs.map(o => ({ ...o, parentId: o.parentId ?? 0, selected: true }));
}

/**
 * 按表单 ID 从选择器结果中取 OrgDTO；对不上时回退整份来源（新增场景 confirm 与 v-model 字段不一致）
 */
export function resolveOrgList(
  ids: Array<number | string>,
  ...sources: unknown[]
): CardVoucherRuleOrgDTO[] {
  const pool = collectSelectorOrgs(...sources);
  const matched = toSubmitOrgList(ids, pool);
  return matched.length ? matched : markSelected(pool);
}

function findOrg(
  orgTree: CardVoucherRuleOrgDTO[],
  id: number | string
): CardVoucherRuleOrgDTO | undefined {
  return orgTree.find(o => Number(o.nodeId) === Number(id));
}

function toSubmitOrgList(
  ids: Array<number | string>,
  orgTree: CardVoucherRuleOrgDTO[]
): CardVoucherRuleOrgDTO[] {
  return ids
    .map(id => findOrg(orgTree, id))
    .filter((o): o is CardVoucherRuleOrgDTO => Boolean(o))
    .map(o => ({ ...o, parentId: o.parentId ?? 0, selected: true }));
}

/** UE 表单 → API DTO 转换 */
export function formToApi(
  form: VoucherFormData,
  voucherType: number,
  orgTree: CardVoucherRuleOrgDTO[] = []
): CardVoucherRuleV2DTO {
  const indateType = form.validityMode;

  // 减免金额字段：按券类型映射到不同 API 字段
  const discountAmountNum = Number(form.discountAmount) || 0;
  const creatorOrg = findOrg(orgTree, form.creator);

  const dto: CardVoucherRuleV2DTO = {
    ruleNo: form.voucherCode || undefined,
    name: form.name,
    type: voucherType as CardVoucherRuleV2DTO['type'],
    showType: form.codeDisplayMode,
    useDesc: form.usageRule,
    indateType,
    isExpireMsg: form.messageReminderEnabled,
    expireMsgTime: form.messageReminderEnabled
      ? {
          ahead: Number(form.expirationReminderDaysBefore) || 0,
          noticeTime: form.expirationReminderTime,
        }
      : undefined,
    isDonation: form.transferEnabled,
    donationCount: Number(form.transferCount) || 0,
    isUseDist: form.usageScopeEnabled,
    distKM: Number(form.usageScopeDistance) || 0,
    storeCount: Number(form.stock) || 0,
    isThirdVCode: form.thirdPartyCodeEnabled,
    tprNo: form.thirdPartyTemplateId,
    tprName: form.thirdPartyName,
    tprCustomParam: form.thirdPartyCustomParams,
    useChannelList: form.verifyBiz,
    sendChannelList: form.issueBiz,
    isAllSendChannel: form.issueBizAll || undefined,
    validStartTime: form.templateStart || '',
    validEndTime: form.templateEnd || '',
    jumpButton: {
      show: form.ctaEnabled,
      name: form.ctaName,
      jumpType: form.ctaType,
      jumpUrl: form.ctaCustomUrl,
      systemPage: form.ctaSystemPage,
      miniAppId: form.ctaMiniAppId,
      miniPath: form.ctaMiniPath,
      miniExtraData: form.ctaMiniExtraData,
    },
    // 按券类型映射减免金额字段
    reduceMoney: voucherType === 1 ? discountAmountNum : undefined,
    discountAmount: voucherType === 2 ? discountAmountNum : undefined,
    insteadMoney:
      voucherType === 5 && form.parkingBenefitType === 'fee'
        ? Number(form.parkingBenefitValue) || 0
        : undefined,
    insteadTime:
      voucherType === 5 && form.parkingBenefitType === 'duration'
        ? Number(form.parkingBenefitValue) || undefined
        : undefined,
    singleCosts: Number(form.unitCost) || 0,
    subsidy: Number(form.unitSubsidy) || 0,
    deductible: form.conditionAmount ? Number(form.conditionAmount) : undefined,
    subtitle: form.subTitle,
    createNodeId: form.creator || 0,
    createNodeType: creatorOrg?.nodeType,
    createNodeName: creatorOrg?.nodeName,
    orgSendList: toSubmitOrgList(form.issuer, orgTree),
    orgVerifyList: toSubmitOrgList(form.verifier, orgTree),
    applyToAll: form.applyToAll,
    // 各券类型专属说明字段
    exchangeInfo:
      voucherType === 3 || voucherType === 7 ? form.discountAmount || undefined : undefined,
    youHuiInfo: voucherType === 4 ? form.discountAmount || undefined : undefined,
    // 固定有效期
    fixedDateBegin: form.validityMode === 2 ? form.fixedStartDate : undefined,
    fixedDateEnd: form.validityMode === 2 ? form.fixedEndDate : undefined,
    // 相对天数
    delayEffectiveDays: form.validityMode === 3 ? form.afterReceiveStartDay : undefined,
    delayEffectiveTime: form.validityMode === 3 ? form.afterReceiveStartTime : undefined,
    effectiveDays: form.validityMode === 3 ? form.afterReceiveEndDay : undefined,
    effectiveTime: form.validityMode === 3 ? form.afterReceiveEndTime : undefined,
    // 相对周期
    dateCycleType:
      form.validityMode === 4 ? (form.afterReceiveCycleUnit as DateCycleType) : undefined,
    // 可用时段
    cycleType: form.availableWeekdays.length > 0 ? 2 : undefined,
    cycleValue: form.availableWeekdays.length > 0 ? form.availableWeekdays.join(',') : undefined,
    timeSlotStart:
      form.enableDailyTimeSlots && form.dailyTimeSlots[0]
        ? form.dailyTimeSlots[0].start
        : undefined,
    timeSlotEnd:
      form.enableDailyTimeSlots && form.dailyTimeSlots[0] ? form.dailyTimeSlots[0].end : undefined,
    partTimeList: form.availableWeekdays.length > 0 ? [...form.availableWeekdays] : undefined,
    dptList: form.enableDailyTimeSlots
      ? form.availableWeekdays.flatMap(week =>
          form.dailyTimeSlots.map(slot => ({
            week,
            timeBegin: slot.start,
            timeEnd: slot.end,
          }))
        )
      : undefined,
  };

  return dto;
}

/** API DTO → UE 表单转换 */
export function apiToForm(dto: CardVoucherRuleV2DTO): VoucherFormData {
  const validityMode = (dto.indateType ?? 2) as import('@/types/couponTemplate').ValidityMode;

  // 减免金额：按券类型从不同 API 字段取值
  let discountAmount = '';
  switch (dto.type) {
    case 1:
      if (dto.reduceMoney != null) discountAmount = String(dto.reduceMoney);
      break;
    case 2:
      if (dto.discountAmount != null) discountAmount = String(dto.discountAmount);
      break;
    case 3:
      if (dto.exchangeInfo != null) discountAmount = String(dto.exchangeInfo);
      break;
    case 4:
      if (dto.youHuiInfo != null) discountAmount = String(dto.youHuiInfo);
      break;
    case 5:
      if (dto.insteadMoney != null) discountAmount = String(dto.insteadMoney);
      else if (dto.insteadTime != null) discountAmount = String(dto.insteadTime);
      break;
    case 7:
      if (dto.exchangeInfo != null) discountAmount = String(dto.exchangeInfo);
      break;
  }

  return {
    voucherCode: dto.voucherCode ?? '',
    name: dto.name,
    subTitle: dto.subtitle ?? '',
    unitCost: dto.singleCosts != null ? String(dto.singleCosts) : '',
    unitSubsidy: dto.subsidy != null ? String(dto.subsidy) : '',
    discountAmount,
    conditionAmount: dto.deductible != null ? String(dto.deductible) : '',
    transferEnabled: dto.isDonation,
    transferCount: dto.donationCount != null ? String(dto.donationCount) : '',
    creator: dto.createNodeId ?? 0,
    // 停车券优惠类型/值从 insteadMoney/insteadTime 反推
    parkingBenefitType:
      dto.insteadTime != null && dto.insteadTime > 0
        ? 'duration'
        : dto.insteadMoney != null && dto.insteadMoney > 0
          ? 'fee'
          : '',
    parkingBenefitValue:
      dto.insteadTime != null && dto.insteadTime > 0
        ? String(dto.insteadTime)
        : dto.insteadMoney != null && dto.insteadMoney > 0
          ? String(dto.insteadMoney)
          : '',
    issuer: [],
    verifier: [],
    thirdPartyCodeEnabled: dto.isThirdVCode,
    thirdPartyTemplateId: dto.tprNo ?? '',
    thirdPartyName: dto.tprName ?? '',
    thirdPartyCustomParams: dto.tprCustomParam ?? '',
    stock: dto.storeCount != null ? String(dto.storeCount) : '',
    templateStart: dto.validStartTime ?? '',
    templateEnd: dto.validEndTime ?? '',
    validityMode,
    fixedStartDate: dto.fixedDateBegin ?? '',
    fixedEndDate: dto.fixedDateEnd ?? '',
    afterReceiveStartDay: dto.delayEffectiveDays ?? 0,
    afterReceiveStartTime: dto.delayEffectiveTime ?? '',
    afterReceiveEndDay: dto.effectiveDays ?? 1,
    afterReceiveEndTime: dto.effectiveTime ?? '',
    afterReceiveCycleUnit: dto.dateCycleType ?? 1,
    enableDailyTimeSlots: (dto.dptList?.length ?? 0) > 0,
    availableWeekdays: dto.partTimeList ?? [],
    dailyTimeSlots: dto.dptList
      ? [
          ...new Map(dto.dptList.map(d => [d.timeBegin + '-' + d.timeEnd, d] as const)).values(),
        ].map(d => ({
          id: Date.now().toString() + Math.random(),
          start: d.timeBegin,
          end: d.timeEnd,
        }))
      : [],
    codeDisplayMode: (dto.showType ?? 1) as import('@/types/couponTemplate').CodeDisplayMode,
    ctaEnabled: dto.jumpButton?.show ?? false,
    ctaName: dto.jumpButton?.name ?? '',
    ctaType: (dto.jumpButton?.jumpType ?? 1) as import('@/types/couponTemplate').CtaType,
    ctaSystemPage: dto.jumpButton?.systemPage ?? '',
    ctaCustomUrl: dto.jumpButton?.jumpUrl ?? '',
    ctaMiniAppId: dto.jumpButton?.miniAppId ?? '',
    ctaMiniPath: dto.jumpButton?.miniPath ?? '',
    ctaMiniExtraData: dto.jumpButton?.miniExtraData ?? '',
    issueBizAll: dto.sendChannelList?.length === ISSUE_BIZ_COUNT,
    issueBiz: dto.sendChannelList ?? [],
    verifyBiz: dto.useChannelList ?? [],
    usageRule: dto.useDesc ?? '',
    usageScopeEnabled: dto.isUseDist,
    usageScopeDistance: dto.distKM != null ? String(dto.distKM) : '',
    messageReminderEnabled: dto.isExpireMsg,
    expirationReminderDaysBefore:
      dto.expireMsgTime?.ahead != null ? String(dto.expireMsgTime.ahead) : '',
    expirationReminderTime: dto.expireMsgTime?.noticeTime ?? '',
    applyToAll: dto.applyToAll ?? false,
  };
}

const ISSUE_BIZ_COUNT = 9;

/** 内层业务包装（defHttp 已解外层，d 字段直接是此结构） */
interface CouponInnerResponse<T> {
  bizCode: number; // 1=成功
  msg: string | null;
  data: T;
}

/** 券模板接口：POST，解内层 bizCode 包装，bizCode !== 1 时抛错 */
async function couponPost<T>(path: string, data?: unknown): Promise<T> {
  const raw = await defHttp.post({ url: `/api/mpv-coupon/${path}`, data });
  // 外层 { m, d, e }，defHttp 可能未完全解包，取 d 字段
  const inner = (raw?.d ?? raw) as CouponInnerResponse<T>;
  if (inner.bizCode !== 1) throw new Error(inner.msg || '业务处理失败');
  return inner.data;
}

/** 新增券模板 */
export function addVoucher(data: VoucherAddParams): Promise<null> {
  return couponPost('CardVoucher/V2/add', data);
}

/** 编辑券模板 */
export function modifyVoucher(data: VoucherModifyParams): Promise<null> {
  return couponPost('CardVoucher/V2/modify', data);
}

/** 获取编辑页数据（含机构树） */
export async function getEditData(ruleNo: string): Promise<VoucherEditDataResult> {
  const raw = await couponPost<Record<string, unknown>>('CardVoucher/V2/geteditdata', { ruleNo });
  return normalizeEditData(raw);
}

/** 获取详情 */
export async function getVoucherDetail(ruleNo: string): Promise<CardVoucherRuleV2DTO> {
  const raw = await couponPost<Record<string, unknown>>('CardVoucher/V2/getdetail', { ruleNo });
  return normalizeEditData(raw);
}

function normalizeEditData(raw: Record<string, unknown>): VoucherEditDataResult {
  const pick = (...keys: string[]) => {
    for (const key of keys) {
      if (raw[key] !== undefined && raw[key] !== null) return raw[key];
    }
    return undefined;
  };
  return {
    ...(raw as unknown as VoucherEditDataResult),
    createNodeId: Number(pick('createNodeId', 'CreateNodeId', 'CreateNodeID') ?? 0) || undefined,
    createNodeType: (Number(pick('createNodeType', 'CreateNodeType') ?? 0) || undefined) as
      OrgNodeType | undefined,
    createNodeName: String(pick('createNodeName', 'CreateNodeName') ?? '') || undefined,
    orgSendList: (pick('orgSendList', 'OrgSendList') as CardVoucherRuleOrgDTO[]) ?? [],
    orgVerifyList: (pick('orgVerifyList', 'OrgVerifyList') as CardVoucherRuleOrgDTO[]) ?? [],
    canApplyAll: Boolean(pick('canApplyAll', 'CanApplyAll')),
    applyToAll: Boolean(pick('applyToAll', 'ApplyToAll')),
  };
}

/** 分页查询券模板列表（V2） */
export async function listVouchers(params: VoucherListParams): Promise<VoucherListResult> {
  const raw = await couponPost<{ list: VoucherListItem[] | null; total: number }>(
    'CardVoucher/V2/list',
    params
  );
  return { list: raw.list ?? [], total: raw.total };
}

/** 库存调整（V2） */
export function adjustStock(data: {
  ruleNo: string;
  quantity: number;
  adjustType: 1 | 2;
}): Promise<null> {
  return couponPost('CardVoucher/V2/adjuststock', data);
}

/** 减少第三方 VCode 库存（V2） */
export function lessenThirdVCodeStoreCount(data: {
  ruleNo: string;
  count: number;
}): Promise<number> {
  return couponPost('CardVoucher/V2/lessenstorecount', data);
}

/** 删除模板（V2） */
export function deleteVoucher(ruleNo: string): Promise<null> {
  return couponPost('CardVoucher/V2/delete', { ruleNo });
}

/** 删除草稿（V2） */
export function deleteDraft(ruleNo: string): Promise<null> {
  return couponPost('CardVoucher/V2/deletedraft', { ruleNo });
}

/** 提交审核（V2） */
export function submitAudit(ruleNo: string): Promise<null> {
  return couponPost('CardVoucher/V2/submitaudit', { ruleNo });
}

/** 撤销审核（V2） */
export function revokeAudit(ruleNo: string): Promise<null> {
  return couponPost('CardVoucher/V2/revokeaudit', { ruleNo });
}

/** 审核驳回（V2） */
export function rejectAudit(ruleNo: string): Promise<null> {
  return couponPost('CardVoucher/V2/rejectaudit', { ruleNo });
}

/** 审核通过（V2） */
export function approveAudit(ruleNo: string): Promise<null> {
  return couponPost('CardVoucher/V2/approveaudit', { ruleNo });
}

/** 启用券模板（V2） */
export function enableVoucher(ruleNo: string): Promise<null> {
  return couponPost('CardVoucher/V2/enable', { ruleNo });
}

/** 停用券模板（V2） */
export function disableVoucher(ruleNo: string): Promise<null> {
  return couponPost('CardVoucher/V2/disable', { ruleNo });
}

/** 复制券模板（V2） */
export function copyVoucher(ruleNo: string): Promise<null> {
  return couponPost('CardVoucher/V2/copy', { ruleNo });
}

/** 创建券码导出任务（V2），返回新建任务ID */
export function createCouponCodeExport(data: {
  ruleID: number;
  exportCount: number;
}): Promise<{ taskId: number }> {
  return couponPost('CouponCodeExport/V2/create', data);
}

/** 导入第三方券码（文件上传，@RequestParam 方式，用 fetch 避免 axios 序列化破坏 FormData） */
export async function importThirdVCode(cvrid: number, ruleno: string, file: File): Promise<string> {
  const formData = new FormData();
  formData.append('cvrid', String(cvrid));
  formData.append('ruleno', ruleno);
  formData.append('Filedata', file);
  const resp = await fetch('/api/mpv-coupon/Import/importthirdvcode', {
    method: 'POST',
    body: formData,
  });
  if (!resp.ok) throw new Error(`请求失败: ${resp.status}`);
  const json = await resp.json();
  // 外层 { m, d, e }，d 内层 { bizCode, msg, data }
  const inner = json?.d ?? json;
  if (inner.bizCode !== 1) throw new Error(inner.msg || '导入失败');
  return inner.data;
}
