/**
 * 选券组件接口封装
 * @description POST /CardVoucher/V2/selectlist
 */
import { defHttp } from '@/apis/index';
import type { CardVoucherRuleOrgDTO, OrgNodeType } from '@/types/couponTemplate';
import type {
  CouponSelectItem,
  CouponSelectListParams,
  CouponSelectListResult,
} from '@/types/couponSelect';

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

function transformOrg(raw: unknown): CardVoucherRuleOrgDTO {
  const item = (raw ?? {}) as Record<string, unknown>;
  return {
    nodeType: asNumber(pick(item, 'nodeType', 'NodeType')) as OrgNodeType,
    nodeId: asNumber(pick(item, 'nodeId', 'NodeId', 'NodeID')),
    parentId: asNumber(pick(item, 'parentId', 'ParentId', 'ParentID')),
    nodeName: asString(pick(item, 'nodeName', 'NodeName')),
  };
}

function transformItem(raw: unknown): CouponSelectItem {
  const item = (raw ?? {}) as Record<string, unknown>;
  const orgList = pick(item, 'orgVerifyList', 'OrgVerifyList');
  return {
    id: asNumber(pick(item, 'id', 'ID')),
    type: asNumber(pick(item, 'type', 'Type')),
    ruleNo: asString(pick(item, 'ruleNo', 'RuleNo')),
    name: asString(pick(item, 'name', 'Name')),
    createNodeType: asNumber(pick(item, 'createNodeType', 'CreateNodeType')),
    createNodeId: asNumber(pick(item, 'createNodeId', 'CreateNodeId', 'CreateNodeID')),
    createNodeName: asString(pick(item, 'createNodeName', 'CreateNodeName')),
    indateDesc: asString(pick(item, 'indateDesc', 'IndateDesc')),
    orgVerifyList: Array.isArray(orgList) ? orgList.map(transformOrg) : [],
    storeCount: asNumber(pick(item, 'storeCount', 'StoreCount')),
    storeOverCount: asNumber(pick(item, 'storeOverCount', 'StoreOverCount')),
    updateTime: asString(pick(item, 'updateTime', 'UpdateTime')),
  };
}

/** 选券组件分页查询 */
export async function listSelectableCoupons(
  params: CouponSelectListParams
): Promise<CouponSelectListResult> {
  const raw = await couponPost<{ list: unknown[] | null; total: number }>(
    'CardVoucher/V2/selectlist',
    params
  );
  return {
    list: (raw.list ?? []).map(transformItem),
    total: raw.total ?? 0,
  };
}
