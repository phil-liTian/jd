/**
 * 券核销域接口封装
 * @description 列表/导出对接 /couponverf/v2/*；券码校验仍走独立 check 接口
 */
import { defHttp } from '@/apis/index';
import type { CardVoucherRuleOrgDTO, OrgNodeType } from '@/types/couponTemplate';
import type {
  CouponVerifyCheckResult,
  CouponVerifyListItem,
  CouponVerifyListParams,
  CouponVerifyPrecheckDetail,
  CouponVerifyPrecheckResult,
  CouponVerifyListResult,
  CouponVerifyWriteOffParams,
  CouponVerifyWriteOffResult,
} from '@/types/couponVerify';

interface CouponInnerResponse<T> {
  bizCode: number;
  msg: string | null;
  data: T;
}

async function couponPost<T>(path: string, data?: unknown): Promise<T> {
  const raw = await defHttp.post({ url: `/api/mpv-coupon/${path}`, data });
  const inner = (raw?.d ?? raw) as CouponInnerResponse<T>;
  if (inner.bizCode !== 1) throw new Error(inner.msg || '业务处理失败');
  return inner.data;
}

async function couponPostV2<T>(path: string, data?: unknown): Promise<T> {
  const raw = await defHttp.post({ url: `/api/mpv-coupon/${path}`, data });
  const inner = (raw?.d ?? raw) as CouponInnerResponse<T>;
  if (inner.bizCode !== 1 && inner.bizCode !== 0) throw new Error(inner.msg || '业务处理失败');
  return inner.data;
}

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

function transformListItem(raw: unknown): CouponVerifyListItem {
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
    nickName: asString(pick(item, 'NickName', 'nickName', 'Nickname')),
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

function transformPrecheckDetail(raw: unknown): CouponVerifyPrecheckDetail {
  const item = (raw ?? {}) as Record<string, unknown>;
  return {
    ruleNo: asString(pick(item, 'ruleNo', 'RuleNo')),
    isThirdVCode: asBoolean(pick(item, 'isThirdVCode', 'IsThirdVCode')),
    codeSource: asString(pick(item, 'codeSource', 'CodeSource')),
    createNodeName: asString(pick(item, 'createNodeName', 'CreateNodeName')),
    tprName: asString(pick(item, 'tprName', 'TprName')),
    type: asNumber(pick(item, 'type', 'Type')),
    typeName: asString(pick(item, 'typeName', 'TypeName')),
    name: asString(pick(item, 'name', 'Name')),
    state: asNumber(pick(item, 'state', 'State')),
    desc: asString(pick(item, 'desc', 'Desc')),
    enableTime: asString(pick(item, 'enableTime', 'EnableTime')),
    overdueTime: asString(pick(item, 'overdueTime', 'OverdueTime')),
    usePartTime: asString(pick(item, 'usePartTime', 'UsePartTime')),
    nickName: asString(pick(item, 'nickName', 'NickName')),
    mobile: asString(pick(item, 'mobile', 'Mobile')),
    userID: asNumber(pick(item, 'userID', 'UserID')),
    useState: asNumber(pick(item, 'useState', 'UseState')),
    availableCount: asNumber(pick(item, 'availableCount', 'AvailableCount')),
    nodeList: Array.isArray(pick(item, 'nodeList', 'NodeList'))
      ? (pick(item, 'nodeList', 'NodeList') as unknown[]).map(transformOrg)
      : [],
    useSourceName: asString(pick(item, 'useSourceName', 'UseSourceName')),
    operatorAccount: asString(pick(item, 'operatorAccount', 'OperatorAccount')),
    relatedVCodes: asStringArray(pick(item, 'relatedVCodes', 'RelatedVCodes')),
    VCode: asString(pick(item, 'VCode', 'vcode')),
  };
}

/** 分页查询券核销明细 V2 列表 */
export async function listCouponVerifies(
  params: CouponVerifyListParams
): Promise<CouponVerifyListResult> {
  const raw = await couponPost<{ list: unknown[] | null; total: number }>(
    'couponverf/v2/list',
    params
  );
  return {
    list: (raw.list ?? []).map(transformListItem),
    total: raw.total ?? 0,
  };
}

/** 导出券核销明细 V2 */
export function exportCouponVerifies(params: CouponVerifyListParams): Promise<null> {
  return couponPost('couponverf/v2/export', params);
}

/** 券核销前校验（V2） */
export async function checkCouponCodeV2(vcode: string): Promise<CouponVerifyPrecheckResult> {
  try {
    const data = await couponPostV2<Record<string, unknown>>('CardVoucher/V2/checkvcode', {
      VCode: vcode,
    });
    return {
      valid: true,
      message: '校验通过',
      detail: transformPrecheckDetail(data),
    };
  } catch (error: unknown) {
    return {
      valid: false,
      message: error instanceof Error ? error.message : '校验失败',
    };
  }
}

/** 券核销（V2） */
export function writeOffCouponV2(
  params: CouponVerifyWriteOffParams
): Promise<CouponVerifyWriteOffResult> {
  return couponPostV2('CardVoucher/V2/mallverification', params);
}

/** @deprecated 使用 listCouponVerifies */
export const fetchVerifyList = listCouponVerifies;

/** @deprecated 使用 checkCouponCodeV2 */
export const checkCouponCode: (
  couponCode: string
) => Promise<CouponVerifyCheckResult> = async couponCode => {
  const result = await checkCouponCodeV2(couponCode);
  return { valid: result.valid, message: result.message };
};
