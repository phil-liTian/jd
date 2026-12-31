/**
 * 投放渠道域接口封装
 * @description 调用 defHttp，统一收敛响应结构
 *   Controller 路径前缀：/Channel/
 *   外层 { m, d, e } 由 defHttp 解包；内层 { bizCode, msg, data } 在此解包，bizCode !== 1 抛错
 */
import { defHttp } from '@/apis/index';
import { API_PREFIX_COUPON } from '@/utils/constant/api';
import type {
  UseChannelEditParams,
  UseChannelEditResult,
  UseChannelItem,
  UseChannelListResult,
  UseChannelQuery,
} from '@/views/channel/use/types';

/** 内层业务包装 */
interface CouponInnerResponse<T> {
  bizCode: number;
  msg: string | null;
  data: T;
}

/** 列表查询响应 data 结构 */
interface UseChannelListData {
  list: UseChannelItem[];
  total: number;
}

/** 统一 POST：解内层 bizCode 包装，bizCode !== 1 抛错 */
async function couponPost<T>(path: string, data?: unknown): Promise<T> {
  const raw = await defHttp.post({ url: `${API_PREFIX_COUPON}/Channel/${path}`, data });
  const inner = (raw?.d ?? raw) as CouponInnerResponse<T>;
  if (inner.bizCode !== 1) throw new Error(inner.msg || '业务处理失败');
  return inner.data;
}

/** 查询投放渠道列表 */
export async function fetchUseChannelList(query: UseChannelQuery): Promise<UseChannelListResult> {
  const data: Record<string, unknown> = {
    name: query.name || undefined,
    pageIndex: query.pageIndex,
    pageSize: query.pageSize,
  };
  const res = await couponPost<UseChannelListData>('UseChannelListView', data);
  return {
    list: res?.list ?? [],
    total: res?.total ?? 0,
  };
}

/** 获取编辑页数据（ucid=0 为新增，>0 为编辑回显） */
export async function fetchUseChannelEdit(ucid: number): Promise<UseChannelEditResult> {
  const raw = await defHttp.get({
    url: `${API_PREFIX_COUPON}/Channel/UseChannelEdit`,
    params: { ucid },
  });
  const inner = (raw?.d ?? raw) as CouponInnerResponse<UseChannelEditResult>;
  if (inner.bizCode !== 1) throw new Error(inner.msg || '业务处理失败');
  return inner.data;
}

/** 提交新增/编辑（id=0 走新增，id>0 走编辑） */
export function postUseChannelEdit(data: UseChannelEditParams): Promise<null> {
  return couponPost<null>('PostUseChannelEdit', data);
}
