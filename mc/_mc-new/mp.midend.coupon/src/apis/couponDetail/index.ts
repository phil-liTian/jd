/**
 * 券明细域接口封装
 * @description 承担 UI 入参 → API 入参转换，使用 defHttp 发起请求
 *   禁止在 views/components 直接 import defHttp，统一走本模块
 */
import { defHttp } from '@/apis/index';
import type { CardVoucherRuleOrgDTO, OrgNodeType } from '@/types/couponTemplate';
import type {
  CouponDetailListItem,
  CouponDetailListParams,
  CouponDetailListResult,
  CouponLifeCycleItem,
  CouponLifeCycleParams,
  CouponLifeCycleResult,
} from '@/types/couponDetail';

/** 内层业务包装（defHttp 已解外层，d 字段直接是此结构） */
interface CouponInnerResponse<T> {
  bizCode: number; // 1=成功
  msg: string | null;
  data: T;
}

/** 券明细接口：POST，解内层 bizCode 包装，bizCode !== 1 时抛错 */
async function couponPost<T>(path: string, data?: unknown): Promise<T> {
  const raw = await defHttp.post({ url: `/api/mpv-coupon/${path}`, data });
  const inner = (raw?.d ?? raw) as CouponInnerResponse<T>;
  if (inner.bizCode !== 1) throw new Error(inner.msg || '业务处理失败');
  return inner.data;
}

/** 从原始对象按候选 key 取值（兼容 PascalCase / camelCase） */
function pick(raw: Record<string, unknown>, ...keys: string[]): unknown {
  for (const key of keys) {
    if (raw[key] !== undefined && raw[key] !== null) return raw[key];
  }
  return undefined;
}

function asNumber(value: unknown, fallback = 0): number {
  if (typeof value === 'number' && !Number.isNaN(value)) return value;
  if (typeof value === 'string' && value !== '' && !Number.isNaN(Number(value)))
    return Number(value);
  return fallback;
}

function asString(value: unknown, fallback = ''): string {
  if (value == null) return fallback;
  return String(value);
}

function asBoolean(value: unknown, fallback = false): boolean {
  if (typeof value === 'boolean') return value;
  return fallback;
}

function asStringArray(value: unknown): string[] {
  if (!Array.isArray(value)) return [];
  return value.map(item => String(item));
}

function transformOrg(raw: unknown): CardVoucherRuleOrgDTO {
  const item = (raw ?? {}) as Record<string, unknown>;
  return {
    nodeType: asNumber(pick(item, 'nodeType', 'NodeType')) as OrgNodeType,
    nodeId: asNumber(pick(item, 'nodeId', 'NodeId', 'NodeID')),
    parentId: asNumber(pick(item, 'parentId', 'ParentId', 'ParentID')),
    nodeName: asString(pick(item, 'nodeName', 'NodeName')),
  };
}

/** 列表项：后端 PascalCase → 前端 camelCase */
function transformListItem(raw: unknown): CouponDetailListItem {
  const item = (raw ?? {}) as Record<string, unknown>;
  return {
    id: asNumber(pick(item, 'ID', 'id')),
    ruleNo: asString(pick(item, 'RuleNo', 'ruleNo')),
    isThirdVCode: asBoolean(pick(item, 'IsThirdVCode', 'isThirdVCode')),
    createNodeType: asNumber(pick(item, 'CreateNodeType', 'createNodeType')),
    createNodeID: asNumber(
      pick(item, 'CreateNodeID', 'CreateNodeId', 'createNodeID', 'createNodeId')
    ),
    createNodeName: asString(pick(item, 'CreateNodeName', 'createNodeName')),
    thirdPartyName: asString(pick(item, 'ThirdPartyName', 'thirdPartyName')),
    type: asNumber(pick(item, 'Type', 'type')),
    name: asString(pick(item, 'Name', 'name')),
    vcode: asString(pick(item, 'VCode', 'vcode', 'Vcode')),
    state: asNumber(pick(item, 'State', 'state')),
    enableTime: asString(pick(item, 'EnableTime', 'enableTime')),
    overdueTime: asString(pick(item, 'OverdueTime', 'overdueTime')),
    availableTime: asString(pick(item, 'AvailableTime', 'availableTime')),
    singleCosts: asNumber(pick(item, 'SingleCosts', 'singleCosts')),
    subsidy: asNumber(pick(item, 'Subsidy', 'subsidy')),
    mobile: asString(pick(item, 'Mobile', 'mobile')),
    userID: asNumber(pick(item, 'UserID', 'UserId', 'userID', 'userId')),
    useInfo: asString(pick(item, 'UseInfo', 'useInfo')),
    verificationSource: asNumber(pick(item, 'VerificationSource', 'verificationSource')),
    createTime: asString(pick(item, 'CreateTime', 'createTime')),
    sendNodeType: asNumber(pick(item, 'SendNodeType', 'sendNodeType')),
    sendNodeID: asNumber(pick(item, 'SendNodeID', 'SendNodeId', 'sendNodeID', 'sendNodeId')),
    sendNodeName: asString(pick(item, 'SendNodeName', 'sendNodeName')),
    sendSource: asNumber(pick(item, 'SendSource', 'sendSource')),
    thirdPartyChannelID1: asString(pick(item, 'ThirdPartyChannelID1', 'thirdPartyChannelID1')),
    thirdPartyChannelID2: asString(pick(item, 'ThirdPartyChannelID2', 'thirdPartyChannelID2')),
    thirdPartyChannelID3: asString(pick(item, 'ThirdPartyChannelID3', 'thirdPartyChannelID3')),
    thirdPartyChannelID4: asString(pick(item, 'ThirdPartyChannelID4', 'thirdPartyChannelID4')),
    isDonation: asBoolean(pick(item, 'IsDonation', 'isDonation')),
    donationCount: asNumber(pick(item, 'DonationCount', 'donationCount')),
    useState: asNumber(pick(item, 'UseState', 'useState')),
    useNodeType: asNumber(pick(item, 'UseNodeType', 'useNodeType')),
    useNodeID: asNumber(pick(item, 'UseNodeID', 'UseNodeId', 'useNodeID', 'useNodeId')),
    useNodeName: asString(pick(item, 'UseNodeName', 'useNodeName')),
    operatorTime: asString(pick(item, 'OperatorTime', 'operatorTime')),
    operatorName: asString(pick(item, 'OperatorName', 'operatorName')),
    useSource: asNumber(pick(item, 'UseSource', 'useSource')),
    useChannelID1: asString(pick(item, 'UseChannelID1', 'useChannelID1')),
    useChannelID2: asString(pick(item, 'UseChannelID2', 'useChannelID2')),
    useChannelID3: asString(pick(item, 'UseChannelID3', 'useChannelID3')),
    useChannelID4: asString(pick(item, 'UseChannelID4', 'useChannelID4')),
    useChannels: asStringArray(pick(item, 'UseChannels', 'useChannels')),
    sendChannels: asStringArray(pick(item, 'SendChannels', 'sendChannels')),
    sendOrgs: Array.isArray(pick(item, 'SendOrgs', 'sendOrgs'))
      ? (pick(item, 'SendOrgs', 'sendOrgs') as unknown[]).map(transformOrg)
      : [],
    verifyOrgs: Array.isArray(pick(item, 'VerifyOrgs', 'verifyOrgs'))
      ? (pick(item, 'VerifyOrgs', 'verifyOrgs') as unknown[]).map(transformOrg)
      : [],
  };
}

function transformLifeCycleItem(raw: unknown): CouponLifeCycleItem {
  const item = (raw ?? {}) as Record<string, unknown>;
  return {
    operateNodeName: asString(pick(item, 'OperateNodeName', 'operateNodeName')),
    changeTime: asString(pick(item, 'ChangeTime', 'changeTime')),
    changeChannel: asNumber(pick(item, 'ChangeChannel', 'changeChannel')),
    changePeople: asString(pick(item, 'ChangePeople', 'changePeople')),
    operationType: asNumber(pick(item, 'OperationType', 'operationType')),
    changeType: asNumber(pick(item, 'ChangeType', 'changeType')),
  };
}

function transformLifeCycle(raw: unknown): CouponLifeCycleResult {
  const data = (raw ?? {}) as Record<string, unknown>;
  const list = pick(data, 'lifeCycleList', 'LifeCycleList');
  return {
    thirdPartyID: asString(pick(data, 'thirdPartyID', 'ThirdPartyID', 'thirdPartyId')),
    name: asString(pick(data, 'name', 'Name')),
    ruleNo: asString(pick(data, 'ruleNo', 'RuleNo')),
    type: asNumber(pick(data, 'type', 'Type')),
    useState: asNumber(pick(data, 'useState', 'UseState')),
    vcode: asString(pick(data, 'vcode', 'VCode', 'Vcode')),
    lifeCycleList: Array.isArray(list) ? list.map(transformLifeCycleItem) : [],
  };
}

/** 分页查询券明细列表 */
export async function listCouponDetails(
  params: CouponDetailListParams
): Promise<CouponDetailListResult> {
  const raw = await couponPost<{ list: unknown[] | null; total: number }>(
    'cardvoucherinfo/v2/list',
    params
  );
  return {
    list: (raw.list ?? []).map(transformListItem),
    total: raw.total ?? 0,
  };
}

/** 导出券明细 */
export function exportCouponDetails(params: CouponDetailListParams): Promise<null> {
  return couponPost('cardvoucherinfo/v2/export', params);
}

/** 获取券生命周期 */
export async function getCouponLifecycle(
  params: CouponLifeCycleParams
): Promise<CouponLifeCycleResult> {
  const raw = await couponPost<unknown>('cardvoucherinfo/v2/lifecycle', params);
  return transformLifeCycle(raw);
}
