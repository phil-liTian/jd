/**
 * 撤销核销域接口封装（撤销核销管理 V2）
 */
import { defHttp } from '@/apis/index';
import type {
  CouponRevokeCheckDetail,
  CouponRevokeCheckResult,
  CouponRevokeSubmitParams,
} from '@/types/couponRevoke';

interface CouponInnerResponse<T> {
  bizCode: number;
  msg: string | null;
  data: T;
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

function transformCheckDetail(raw: unknown): CouponRevokeCheckDetail {
  const item = (raw ?? {}) as Record<string, unknown>;
  return {
    Name: asString(pick(item, 'Name', 'name')),
    VCode: asString(pick(item, 'VCode', 'vcode')),
    UserID: asNumber(pick(item, 'UserID', 'userID')),
    CviiD: asNumber(pick(item, 'CviiD', 'cviiD', 'CviiD')),
    NodeID: asNumber(pick(item, 'NodeID', 'nodeID', 'NodeId')),
    UseNodeType: asNumber(pick(item, 'UseNodeType', 'useNodeType')),
    UseNodeTypeName: asString(pick(item, 'UseNodeTypeName', 'useNodeTypeName')),
    UseNodeName: asString(pick(item, 'UseNodeName', 'useNodeName')),
    UseSourceName: asString(pick(item, 'UseSourceName', 'useSourceName')),
    OperatorTimeDesc: asString(pick(item, 'OperatorTimeDesc', 'operatorTimeDesc')),
    NickName: asString(pick(item, 'NickName', 'nickName')),
    Mobile: asString(pick(item, 'Mobile', 'mobile')),
  };
}

/** 撤销核销前校验（V2） */
export async function checkCouponRevokeV2(vcode: string): Promise<CouponRevokeCheckResult> {
  try {
    const data = await couponPostV2<Record<string, unknown>>('Cancellation/V2/checkcoupon', {
      VCode: vcode,
    });
    return {
      valid: true,
      message: '校验通过',
      detail: transformCheckDetail(data),
    };
  } catch (error: unknown) {
    return {
      valid: false,
      message: error instanceof Error ? error.message : '未找到对应券码，请确认后重试。',
    };
  }
}

/** 撤销核销（V2） */
export function resetCouponRevokeV2(params: CouponRevokeSubmitParams): Promise<unknown> {
  return couponPostV2('Cancellation/V2/resetcoupon', params);
}
