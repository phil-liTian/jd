/**
 * 卡券投放情况域接口封装
 * @description 对接 PutInCouponManage/v2/{putinpage,putinchannelexport} 与 Service/v2/autocompletesuggestforruleall
 */
import { defHttp } from '@/apis/index';
import type {
  PutInCouponItem,
  PutInCouponListParams,
  PutInCouponListResult,
  PutInCouponQuery,
  RuleAutoCompleteItem,
  RuleAutoCompleteParams,
} from '@/types/putInCoupon';
import type { ExportBizResult } from 'remoteApp/JDUtils';

interface CouponInnerResponse<T> {
  bizCode: number;
  msg: string | null;
  data: T;
}

async function couponPost<T>(url: string, data?: unknown): Promise<T> {
  const raw = await defHttp.post({ url, data });
  const inner = (raw?.d ?? raw) as CouponInnerResponse<T>;
  if (inner.bizCode !== 1) throw new Error(inner.msg || '业务处理失败');
  return inner.data;
}

/** 仅解外层 d，保留内层 BizResult 交由统一导出方法处理 */
async function couponPostBiz(url: string, data?: unknown): Promise<ExportBizResult> {
  const raw = await defHttp.post({ url, data });
  return (raw?.d ?? raw ?? {}) as ExportBizResult;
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

function transformItem(raw: unknown): PutInCouponItem {
  const item = (raw ?? {}) as Record<string, unknown>;
  return {
    id: asNumber(pick(item, 'id', 'ID')),
    nodeID: asNumber(pick(item, 'nodeID', 'NodeID')),
    cardVoucherRuleID: asNumber(pick(item, 'cardVoucherRuleID', 'CardVoucherRuleID')),
    ruleNo: asString(pick(item, 'ruleNo', 'RuleNo')),
    ruleName: asString(pick(item, 'ruleName', 'RuleName', 'name', 'Name')),
    type: asNumber(pick(item, 'type', 'Type')),
    cardVoucherTypeName: asString(pick(item, 'cardVoucherTypeName', 'CardVoucherTypeName')),
    useSpanDsc: asString(pick(item, 'useSpanDsc', 'UseSpanDsc')),
    putInChannelID: asNumber(pick(item, 'putInChannelID', 'PutInChannelID')),
    putInChannelName: asString(pick(item, 'putInChannelName', 'PutInChannelName')),
    thirdPartyID: asString(pick(item, 'thirdPartyID', 'ThirdPartyID')),
    thirdPartyName: asString(pick(item, 'thirdPartyName', 'ThirdPartyName')),
    storeCount: asNumber(pick(item, 'storeCount', 'StoreCount')),
    storeOverCount: asNumber(pick(item, 'storeOverCount', 'StoreOverCount')),
    userModifiedDesc: asString(pick(item, 'userModifiedDesc', 'UserModifiedDesc')),
    platformType: asNumber(pick(item, 'platformType', 'PlatformType')),
    platformTypeDesc: asString(pick(item, 'platformTypeDesc', 'PlatformTypeDesc')),
    couponAttribute: asString(
      pick(item, 'couponAttribute', 'CouponAttribute', 'createNodeTypeDesc', 'CreateNodeTypeDesc')
    ),
    groupRuleNo: asString(pick(item, 'groupRuleNo', 'GroupRuleNo')),
    shopRuleNo: asString(
      pick(item, 'shopRuleNo', 'ShopRuleNo', 'merchantRuleNo', 'MerchantRuleNo')
    ),
  };
}

function transformAutoCompleteItem(raw: unknown): RuleAutoCompleteItem {
  const item = (raw ?? {}) as Record<string, unknown>;
  return {
    id: asNumber(pick(item, 'id', 'ID'), -1),
    ruleNo: asString(pick(item, 'ruleNo', 'RuleNo')),
    name: asString(pick(item, 'name', 'Name')),
  };
}

/** UI 查询 → 接口入参 */
export function toListParams(query: PutInCouponQuery): PutInCouponListParams {
  return {
    pageIndex: query.pageIndex,
    pageSize: query.pageSize,
    ruleNo: query.ruleNo || undefined,
    cardVoucherRuleID:
      query.cardVoucherRuleID === '' || query.cardVoucherRuleID == null
        ? undefined
        : Number(query.cardVoucherRuleID),
    type: query.type === '' || query.type == null ? undefined : Number(query.type),
    putInChannelID:
      query.putInChannelID === '' || query.putInChannelID == null
        ? undefined
        : Number(query.putInChannelID),
    thirdPartyName: query.thirdPartyName || undefined,
  };
}

/** 分页查询卡券投放情况 */
export async function fetchPutInCouponList(
  query: PutInCouponQuery
): Promise<PutInCouponListResult> {
  const params = toListParams(query);
  const raw = await couponPost<{ list: unknown[] | null; total: number }>(
    '/api/mpv-coupon/PutInCouponManage/v2/putinpage',
    params
  );
  return {
    list: (raw?.list ?? []).map(transformItem),
    total: raw?.total ?? 0,
  };
}

/** 券模板编号/名称自动补全（V2） */
export async function fetchRuleAutoComplete(
  params: RuleAutoCompleteParams
): Promise<RuleAutoCompleteItem[]> {
  const raw = await couponPost<unknown[] | null>(
    '/api/mpv-coupon/Service/v2/autocompletesuggestforruleall',
    {
      fieldName: params.fieldName,
      fieldValue: params.fieldValue,
      maxSelectSize: params.maxSelectSize ?? 10,
    }
  );
  return (raw ?? []).map(transformAutoCompleteItem);
}

/** 导出卡券投放情况（异步任务，返回 BizResult 交由统一导出方法处理） */
export async function exportPutInCouponList(query: PutInCouponQuery): Promise<ExportBizResult> {
  return couponPostBiz(
    '/api/mpv-coupon/PutInCouponManage/v2/putinchannelexport',
    toListParams(query)
  );
}
