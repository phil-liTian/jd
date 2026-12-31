/*
 * @Author: phil
 * @Date: 2026-07-27 17:25:10
 */
/**
 * 券发放渠道域接口封装
 * @description 调用 defHttp，统一收敛响应结构
 *   Controller 路径前缀：/Channel/
 *   外层 { m, d, e } 由 defHttp 解包；内层 { bizCode, msg, data } 在此解包，bizCode !== 1 抛错
 */
import { defHttp } from '@/apis/index';
import { API_PREFIX_COUPON } from '@/utils/constant/api';
import type {
  PutInChannelEditParams,
  PutInChannelEditResult,
  PutInChannelItem,
  PutInChannelQuery,
} from '@/views/channel/putIn/types';

/** 内层业务包装 */
interface CouponInnerResponse<T> {
  bizCode: number;
  msg: string | null;
  data: T;
}

/** 列表查询响应 data 结构 */
interface PutInChannelListData {
  list: PutInChannelItem[];
  total: number;
}

/** 统一 POST：解内层 bizCode 包装，bizCode !== 1 抛错 */
async function couponPost<T>(path: string, data?: unknown): Promise<T> {
  const raw = await defHttp.post({ url: `${API_PREFIX_COUPON}/Channel/${path}`, data });
  const inner = (raw?.d ?? raw) as CouponInnerResponse<T>;
  if (inner.bizCode !== 1) throw new Error(inner.msg || '业务处理失败');
  return inner.data;
}

/** 查询渠道列表 */
export async function fetchPutInChannelList(
  query: PutInChannelQuery
): Promise<{ list: PutInChannelItem[]; total: number }> {
  const data: Record<string, unknown> = {
    channelNo: query.channelNo || undefined,
    name: query.name || undefined,
    state: query.state || undefined,
    pageIndex: query.pageIndex,
    pageSize: query.pageSize,
  };
  const res = await couponPost<PutInChannelListData>('PutInChannelListView', data);
  return {
    list: res?.list ?? [],
    total: res?.total ?? 0,
  };
}

/** 获取编辑页数据 */
export async function fetchPutInChannelEdit(picid: number): Promise<PutInChannelEditResult> {
  const raw = await defHttp.get({
    url: `${API_PREFIX_COUPON}/Channel/PutInChannelEdit`,
    params: { picid },
  });
  const inner = (raw?.d ?? raw) as CouponInnerResponse<PutInChannelEditResult>;
  if (inner.bizCode !== 1) throw new Error(inner.msg || '业务处理失败');
  return inner.data;
}

/** 提交新增/编辑 */
export function postPutInChannelEdit(data: PutInChannelEditParams): Promise<null> {
  return couponPost<null>('PostPutInChannelEdit', data);
}

/** 启用/禁用渠道 */
export function postPutInChannelDisable(picid: number, state: 2 | 3): Promise<null> {
  return couponPost<null>('PutInChannelDisable', { picid, state });
}
