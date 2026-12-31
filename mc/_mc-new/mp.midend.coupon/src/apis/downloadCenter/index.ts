/**
 * 下载中心（导出任务）域接口
 * @description 列表 POST /Export/V2/getList；下载 GET /Export/V2/DownloadFile（fetch+blob，避免 axios 处理文件流）
 */
import { defHttp } from '@/apis/index';
import type {
  DownloadCenterItem,
  DownloadCenterListResult,
  DownloadCenterQuery,
} from '@/types/downloadCenter';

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

function transformItem(raw: unknown): DownloadCenterItem {
  const item = (raw ?? {}) as Record<string, unknown>;
  return {
    id: asNumber(pick(item, 'id', 'ID')),
    userName: asString(pick(item, 'userName', 'UserName')),
    exportTaskType: asNumber(pick(item, 'exportTaskType', 'ExportTaskType')),
    exportTaskTypeDesc: asString(pick(item, 'exportTaskTypeDesc', 'ExportTaskTypeDesc')),
    status: asNumber(pick(item, 'status', 'Status')),
    statusDesc: asString(pick(item, 'statusDesc', 'StatusDesc')),
    desc: asString(pick(item, 'desc', 'Desc')),
    exportInTime: asString(pick(item, 'exportInTime', 'ExportInTime')),
    downloadUrl: asString(pick(item, 'downloadUrl', 'DownloadUrl')) || undefined,
  };
}

function buildRequestBody(query: DownloadCenterQuery): Record<string, unknown> {
  const body: Record<string, unknown> = {
    pageIndex: query.page,
    pageSize: query.pageSize,
  };
  if (query.exportTaskType !== '' && query.exportTaskType != null) {
    body.exportTaskType = query.exportTaskType;
  }
  if (query.status !== '' && query.status != null) {
    body.status = query.status;
  }
  if (query.exportTimeBegin) body.exportTimeBegin = query.exportTimeBegin;
  if (query.exportTimeEnd) body.exportTimeEnd = query.exportTimeEnd;
  return body;
}

/** 导出任务分页列表 */
export async function fetchDownloadCenterList(
  query: DownloadCenterQuery
): Promise<DownloadCenterListResult> {
  const raw = await couponPost<{ list: unknown[] | null; total: number }>(
    'Export/V2/getList',
    buildRequestBody(query)
  );
  return {
    list: (raw?.list ?? []).map(transformItem),
    total: raw?.total ?? 0,
  };
}

function filenameFromDisposition(header: string | null, fallback: string): string {
  if (!header) return fallback;
  const utf8 = /filename\*=UTF-8''([^;]+)/i.exec(header);
  if (utf8?.[1]) return decodeURIComponent(utf8[1]);
  const plain = /filename="?([^";]+)"?/i.exec(header);
  if (plain?.[1]) return plain[1];
  return fallback;
}

/** 下载导出文件（直接落盘） */
export async function downloadExportFile(id: number): Promise<void> {
  const response = await fetch(`/api/mpv-coupon/Export/V2/DownloadFile?id=${id}`, {
    method: 'GET',
    credentials: 'include',
  });
  if (!response.ok) throw new Error('下载失败');

  const blob = await response.blob();
  if (blob.type.includes('application/json')) {
    const text = await blob.text();
    try {
      const json = JSON.parse(text) as { msg?: string; Message?: string };
      throw new Error(json.msg || json.Message || '下载失败');
    } catch (e) {
      if (e instanceof Error && e.message !== '下载失败') throw e;
      throw new Error('下载失败');
    }
  }

  const filename = filenameFromDisposition(
    response.headers.get('content-disposition'),
    `export-${id}`
  );
  const url = URL.createObjectURL(blob);
  const a = document.createElement('a');
  a.href = url;
  a.download = filename;
  a.click();
  URL.revokeObjectURL(url);
}
