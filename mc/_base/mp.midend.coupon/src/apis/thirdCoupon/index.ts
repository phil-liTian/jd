/**
 * 第三方券域接口封装
 * @description 调用 defHttp,对接后端 /thirdpartycoupon/v2/{list,export}(复用券明细V2 约定)。
 *   承担三件事:
 *   1. UI 入参 → API 入参转换:ThirdPartyCouponQuery(camelCase + crm.base 数值枚举) → V2 入参(int 码/原字段名)
 *   2. DTO 转换:后端 PascalCase+int 码 → 前端业务模型(camelCase,枚举值即后端码,原值保留)
 *   3. 响应解包:外层 {m,e,d} 由 defHttp 解 d,内层 BizResult{bizCode,msg,data} 在此解 data(list);export 不解 data,交由统一导出方法处理
 *   禁止在 views/components 直接 import defHttp,统一走本模块
 */
import { defHttp } from '@/apis/index';
import type {
  ThirdPartyCouponItem,
  ThirdPartyCouponListParams,
  ThirdPartyCouponListResult,
  ThirdPartyCouponQuery,
  ThirdPartyUseState,
} from '@/types/thirdCoupon';
import type { ExportBizResult } from 'remoteApp/JDUtils';

/** V2 报文内层 BizResult 结构 */
interface CouponInnerResponse<T> {
  bizCode: number;
  msg: string | null;
  data: T;
}

/** 调用后端 V2 接口并完成两层解包(外层 d 可由 defHttp 解,也可未解;此处取内层 BizResult) */
async function couponPost<T>(path: string, data?: unknown): Promise<T> {
  const raw = await defHttp.post({ url: `/api/mpv-coupon/${path}`, data });
  const inner = (raw?.d ?? raw) as CouponInnerResponse<T>;
  if (inner.bizCode !== 1) throw new Error(inner.msg || '业务处理失败');
  return inner.data;
}

/** 调用后端 V2 接口，仅解一层外层 d，保留内层 BizResult 交由统一导出方法处理 */
async function couponPostBiz(path: string, data?: unknown): Promise<ExportBizResult> {
  const raw = await defHttp.post({ url: `/api/mpv-coupon/${path}`, data });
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

/** 后端 V2 列表响应原始结构（list 行不含券名称/三方字段，由 CVIList/CVRList 补全） */
interface ThirdPartyVCodeListRawResponse {
  list: unknown[] | null;
  total: number;
  CVIList?: unknown[] | null;
  CVRList?: unknown[] | null;
}

/** 将补全集合按主键键化为 Map（兼容 PascalCase/camelCase） */
function indexBy(
  rawList: unknown[] | null | undefined,
  ...keys: string[]
): Map<string, Record<string, unknown>> {
  const map = new Map<string, Record<string, unknown>>();
  for (const entry of rawList ?? []) {
    const obj = (entry ?? {}) as Record<string, unknown>;
    const key = asString(pick(obj, ...keys));
    if (key) map.set(key, obj);
  }
  return map;
}

/** 将 src 的字段补到 dst（仅当 dst 缺失），以 camelCase 落地，供 transformItem 的 pick 命中 */
function assignIfMissing(
  dst: Record<string, unknown>,
  src: Record<string, unknown>,
  ...keys: string[]
): void {
  if (keys.length === 0) return;
  if (pick(dst, ...keys) != null) return;
  const v = pick(src, ...keys);
  if (v != null) {
    dst[keys[keys.length - 1] as string] = v;
  }
}

/** 后端 V2 列表项 → 前端业务模型(枚举值即后端码，原值保留) */
function transformItem(raw: unknown): ThirdPartyCouponItem {
  const item = (raw ?? {}) as Record<string, unknown>;
  return {
    id: asString(pick(item, 'ID', 'id')),
    templateNo: asString(pick(item, 'RuleNo', 'ruleNo')),
    couponType: asNumber(pick(item, 'Type', 'type')) || undefined,
    couponName: asString(pick(item, 'Name', 'name')),
    couponCode: asString(pick(item, 'VCode', 'vcode', 'VCode'.toLowerCase())),
    useStatus: (asNumber(pick(item, 'UseState', 'useState')) || undefined) as
      ThirdPartyUseState | undefined,
    status: asNumber(pick(item, 'State', 'state')) || undefined,
    thirdPartyName: asString(pick(item, 'ThirdPartyName', 'thirdPartyName')) || undefined,
    thirdRuleNo: asString(pick(item, 'TprNo', 'tprNo')) || undefined,
    thirdBusinessParam: asString(pick(item, 'TprCustomParam', 'tprCustomParam')) || undefined,
  };
}

/**
 * UI 入参 → V2 入参(int 码/原字段名)
 * @description 枚举字段值即后端码，直接透传；字段名映射为 V2 约定
 *   - 券模板编号 → ruleNo
 *   - 券名称 → name
 *   - 券码 → vCode
 *   - 三方券模板编号 → tprNo（后端 V2 以 CardVoucherRule.TprNo 精确筛选）
 *   - 三方名 → thirdPartyName
 *   - 券类型 → type / 使用状态 → useState / 状态 → state
 */
function buildRequestBody(query: ThirdPartyCouponQuery): Record<string, unknown> {
  const params: ThirdPartyCouponListParams = {
    templateNo: query.templateNo,
    couponName: query.couponName,
    couponCode: query.couponCode,
    thirdRuleNo: query.thirdRuleNo,
    thirdPartyName: query.thirdPartyName,
    couponType: query.couponType || undefined,
    useStatus: query.useStatus || undefined,
    status: query.status || undefined,
    page: query.page,
    pageSize: query.pageSize,
  };

  const body: Record<string, unknown> = {
    pageIndex: params.page,
    pageSize: params.pageSize,
    isThirdVCode: true, // 与后端强制一致,双保险
  };
  if (params.templateNo) body.ruleNo = params.templateNo;
  if (params.couponName) body.name = params.couponName;
  if (params.couponCode) body.vCode = params.couponCode;
  if (params.thirdRuleNo) body.tprNo = params.thirdRuleNo;
  if (params.thirdPartyName) body.thirdPartyName = params.thirdPartyName;
  if (params.couponType) body.type = params.couponType;
  if (params.useStatus) body.useState = params.useStatus;
  if (params.status) body.state = params.status;
  return body;
}

/** 查询第三方券列表 */
export async function fetchThirdPartyCouponList(
  query: ThirdPartyCouponQuery
): Promise<ThirdPartyCouponListResult> {
  const body = buildRequestBody(query);
  const raw = await couponPost<ThirdPartyVCodeListRawResponse>('thirdpartycoupon/v2/list', body);
  const list = (raw?.list ?? []) as Record<string, unknown>[];

  // 列表行本身不带券名称/三方字段，由 CVIList（按 CVIID）与 CVRList（按 CVRID）补全
  const cviMap = indexBy(raw?.CVIList, 'ID', 'id');
  const cvrMap = indexBy(raw?.CVRList, 'ID', 'id');
  for (const item of list) {
    const cviID = asString(pick(item, 'CVIID', 'cardVoucherInfoID'));
    const cvrID = asString(pick(item, 'CVRID', 'cardVoucherRuleID'));
    const cvi = cviID ? cviMap.get(cviID) : undefined;
    const cvr = cvrID ? cvrMap.get(cvrID) : undefined;
    // 券名称：CardVoucherInfoV2.Name（实例名优先）/ 三方名：CardVoucherInfoV2.ThirdPartyName
    if (cvi) {
      assignIfMissing(item, cvi, 'Name', 'name');
      assignIfMissing(item, cvi, 'ThirdPartyName', 'thirdPartyName');
    }
    // 三方模板编号：CardVoucherRuleV2.TprNo / 三方业务参数：TprCustomParam
    // 券名称兜底：CardVoucherRuleV2.Name（CVI 缺失时以模板名为准）
    // 三方名兜底：CardVoucherRuleV2.TprName（CVI 缺失时以模板三方名为准）
    if (cvr) {
      assignIfMissing(item, cvr, 'TprNo', 'tprNo');
      assignIfMissing(item, cvr, 'TprCustomParam', 'tprCustomParam');
      assignIfMissing(item, cvr, 'Name', 'name');
      assignIfMissing(item, cvr, 'TprName', 'thirdPartyName');
    }
  }

  return {
    list: list.map(transformItem),
    total: raw?.total ?? 0,
  };
}

/**
 * 导出第三方券
 * @description 调用 /thirdpartycoupon/v2/export，返回内层 BizResult
 *   （bizCode/msg/data），交由 crm.base 的统一导出方法 handleExportResult 处理
 */
export async function exportThirdPartyCoupon(
  query: ThirdPartyCouponQuery
): Promise<ExportBizResult> {
  const body = buildRequestBody(query);
  return couponPostBiz('thirdpartycoupon/v2/export', body);
}
