# Download Center List Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add a「下载中心」list page that filters export tasks and downloads files only when status is 导出成功.

**Architecture:** Standard domain module (`downloadCenter`): shared types under `src/types`, single API exit under `src/apis/downloadCenter`, list view under `src/views/downloadCenter`, plus vite-plugin-mock. List uses POST `/Export/V2/getList`; download uses GET `/Export/V2/DownloadFile` via `fetch` + blob save (same pattern as FormData uploads that bypass axios).

**Tech Stack:** Vue 3.5, TypeScript 5.9, Element Plus, Vitest, vite-plugin-mock, unplugin-vue-router, pnpm

## Global Constraints

- Spec: `docs/superpowers/specs/2026-08-11-download-center-design.md`
- Views/components must not import `defHttp`; call `@a/downloadCenter` only
- Enums: const object + union types; no TS `enum`
- Download button visible only when `status === 3` (ExportSuccess)
- User column binds `userName`; missing → `-`
- Do not change `handlerExportCommon` / external DownLoadCenter URL
- Do not configure frontend menus
- Do not git commit (repo rule: user commits)
- Follow `docs/architecture/ai-code-conventions.md`: pagination flex-end; operation column `fixed="right"`; filter `label-width="120px"`

## File Structure

| File                                                   | Responsibility                                  |
| ------------------------------------------------------ | ----------------------------------------------- |
| `src/types/downloadCenter.ts`                          | DTO / Query / Result / status & type unions     |
| `src/apis/downloadCenter/index.ts`                     | `fetchDownloadCenterList`, `downloadExportFile` |
| `src/apis/downloadCenter/__tests__/index.spec.ts`      | API unit tests                                  |
| `mock/downloadCenter/index.ts`                         | Mock getList (+ optional download stub)         |
| `src/views/downloadCenter/types.ts`                    | Re-export `@/types/downloadCenter`              |
| `src/views/downloadCenter/constants.ts`                | Options / labels / tag maps                     |
| `src/views/downloadCenter/List.vue`                    | Filter + table + pagination + download          |
| `src/views/downloadCenter/__tests__/constants.spec.ts` | Constants tests                                 |
| `src/views/downloadCenter/__tests__/List.spec.ts`      | List component tests                            |

---

### Task 1: Types + constants + constants tests

**Files:**

- Create: `src/types/downloadCenter.ts`
- Create: `src/views/downloadCenter/types.ts`
- Create: `src/views/downloadCenter/constants.ts`
- Create: `src/views/downloadCenter/__tests__/constants.spec.ts`

**Interfaces:**

- Produces:
  - `ExportStatus` values `1|2|3|4|5`
  - `ExportTaskType` values `1|2|3|5|6|7|9|10|11|12|13|14|15|16|17|18`
  - `DownloadCenterItem`, `DownloadCenterQuery`, `DownloadCenterListParams`, `DownloadCenterListResult`
  - `EXPORT_STATUS_OPTIONS`, `EXPORT_STATUS_LABEL`, `EXPORT_STATUS_TAG`
  - `EXPORT_TASK_TYPE_OPTIONS`, `EXPORT_TASK_TYPE_LABEL`
  - `EXPORT_STATUS_SUCCESS = 3`

- [ ] **Step 1: Write failing constants test**

Create `src/views/downloadCenter/__tests__/constants.spec.ts`:

```ts
import { describe, expect, it } from 'vitest';
import {
  EXPORT_STATUS_OPTIONS,
  EXPORT_STATUS_LABEL,
  EXPORT_STATUS_TAG,
  EXPORT_STATUS_SUCCESS,
  EXPORT_TASK_TYPE_OPTIONS,
  EXPORT_TASK_TYPE_LABEL,
} from '../constants';

describe('downloadCenter constants', () => {
  describe('EXPORT_STATUS', () => {
    it('options cover 1–5', () => {
      expect(EXPORT_STATUS_OPTIONS.map(o => o.value).sort()).toEqual([1, 2, 3, 4, 5]);
    });

    it('labels match spec copy', () => {
      expect(EXPORT_STATUS_LABEL[1]).toBe('排队中');
      expect(EXPORT_STATUS_LABEL[2]).toBe('导出中');
      expect(EXPORT_STATUS_LABEL[3]).toBe('导出成功');
      expect(EXPORT_STATUS_LABEL[4]).toBe('失败');
      expect(EXPORT_STATUS_LABEL[5]).toBe('已失效');
    });

    it('EXPORT_STATUS_SUCCESS is 3', () => {
      expect(EXPORT_STATUS_SUCCESS).toBe(3);
    });

    it('tag types are defined for all statuses', () => {
      [1, 2, 3, 4, 5].forEach(v => {
        expect(EXPORT_STATUS_TAG[v]).toBeTruthy();
      });
    });
  });

  describe('EXPORT_TASK_TYPE', () => {
    it('options exclude 4 and 8 and include 1–18 set', () => {
      const values = EXPORT_TASK_TYPE_OPTIONS.map(o => o.value).sort((a, b) => a - b);
      expect(values).toEqual([1, 2, 3, 5, 6, 7, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18]);
    });

    it('sample labels match spec', () => {
      expect(EXPORT_TASK_TYPE_LABEL[1]).toBe('券详细');
      expect(EXPORT_TASK_TYPE_LABEL[15]).toBe('券码导出-纯券码');
      expect(EXPORT_TASK_TYPE_LABEL[18]).toBe('猫管家券核销明细');
    });
  });
});
```

- [ ] **Step 2: Run test to verify it fails**

```powershell
pnpm test -- src/views/downloadCenter/__tests__/constants.spec.ts
```

Expected: FAIL (cannot resolve `../constants`)

- [ ] **Step 3: Create types**

Create `src/types/downloadCenter.ts`:

```ts
/** 导出状态（后端码） */
export const ExportStatus = {
  Queue: 1,
  ExportIn: 2,
  ExportSuccess: 3,
  Failure: 4,
  Expired: 5,
} as const;
export type ExportStatus = (typeof ExportStatus)[keyof typeof ExportStatus];

/** 导出类型（后端码；无 4、8） */
export const ExportTaskType = {
  CardVoucherInfoList: 1,
  ThirdPartyVCode: 2,
  VoucherChannelList: 3,
  OfflineCouponList: 5,
  OfflineDeliveryList: 6,
  DeliveryPointList: 7,
  MPPutInCouponList: 9,
  CatSendVoucherList: 10,
  OpRecordList: 11,
  RecordList: 12,
  CancelList: 13,
  PutInChannelList: 14,
  CouponCodeExport_Code: 15,
  CouponCodeExport_ScanCode: 16,
  CouponDonationList: 17,
  McCardVoucherInfoList: 18,
} as const;
export type ExportTaskType = (typeof ExportTaskType)[keyof typeof ExportTaskType];

/** 导出任务列表项 */
export interface DownloadCenterItem {
  id: number;
  userName: string;
  exportTaskType: number;
  exportTaskTypeDesc: string;
  status: number;
  statusDesc: string;
  desc: string;
  exportInTime: string;
  downloadUrl?: string;
}

/** API 列表入参（未选枚举不传） */
export interface DownloadCenterListParams {
  exportTaskType?: ExportTaskType;
  status?: ExportStatus;
  exportTimeBegin?: string;
  exportTimeEnd?: string;
  pageIndex: number;
  pageSize: number;
}

/** 列表响应 */
export interface DownloadCenterListResult {
  list: DownloadCenterItem[];
  total: number;
}

/** UI 查询入参（未选枚举用 ''） */
export interface DownloadCenterQuery {
  exportTaskType: ExportTaskType | '';
  status: ExportStatus | '';
  exportTimeBegin: string;
  exportTimeEnd: string;
  page: number;
  pageSize: number;
}
```

Create `src/views/downloadCenter/types.ts`:

```ts
export type {
  ExportStatus,
  ExportTaskType,
  DownloadCenterItem,
  DownloadCenterListParams,
  DownloadCenterListResult,
  DownloadCenterQuery,
} from '@/types/downloadCenter';

export { ExportStatus, ExportTaskType } from '@/types/downloadCenter';
```

- [ ] **Step 4: Create constants**

Create `src/views/downloadCenter/constants.ts`:

```ts
import type { ExportStatus, ExportTaskType } from './types';

export type TagType = 'success' | 'info' | 'warning' | 'danger' | 'primary';

export const EXPORT_STATUS_SUCCESS = 3 as const;

export const EXPORT_STATUS_LABEL: Record<number, string> = {
  1: '排队中',
  2: '导出中',
  3: '导出成功',
  4: '失败',
  5: '已失效',
};

export const EXPORT_STATUS_TAG: Record<number, TagType> = {
  1: 'info',
  2: 'warning',
  3: 'success',
  4: 'danger',
  5: 'info',
};

export const EXPORT_STATUS_OPTIONS: { label: string; value: ExportStatus }[] = (
  Object.entries(EXPORT_STATUS_LABEL) as [string, string][]
).map(([value, label]) => ({ label, value: Number(value) as ExportStatus }));

export const EXPORT_TASK_TYPE_LABEL: Record<number, string> = {
  1: '券详细',
  2: '第三方券',
  3: '渠道领取详细',
  5: '猫管家发券',
  6: '线下主动发券操作记录',
  7: '导出投放点数据',
  9: '导出发券详情数据',
  10: '猫管家发券列表',
  11: '猫管家券操作列表',
  12: '猫管家发券记录列表',
  13: '撤销核销记录列表',
  14: '券库存投放渠道记录列表',
  15: '券码导出-纯券码',
  16: '券码导出-可扫券码',
  17: '券转赠记录列表',
  18: '猫管家券核销明细',
};

export const EXPORT_TASK_TYPE_OPTIONS: { label: string; value: ExportTaskType }[] = (
  Object.entries(EXPORT_TASK_TYPE_LABEL) as [string, string][]
).map(([value, label]) => ({ label, value: Number(value) as ExportTaskType }));
```

- [ ] **Step 5: Run constants tests**

```powershell
pnpm test -- src/views/downloadCenter/__tests__/constants.spec.ts
```

Expected: PASS

---

### Task 2: API layer (list + download) + tests

**Files:**

- Create: `src/apis/downloadCenter/index.ts`
- Create: `src/apis/downloadCenter/__tests__/index.spec.ts`

**Interfaces:**

- Consumes: types from `@/types/downloadCenter`
- Produces:
  - `fetchDownloadCenterList(query: DownloadCenterQuery): Promise<DownloadCenterListResult>`
  - `downloadExportFile(id: number): Promise<void>`

- [ ] **Step 1: Write failing API tests**

Create `src/apis/downloadCenter/__tests__/index.spec.ts`:

```ts
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { fetchDownloadCenterList, downloadExportFile } from '../index';

vi.mock('@/apis/index', () => ({
  defHttp: {
    post: vi.fn(),
  },
}));

import { defHttp } from '@/apis/index';

function wrapData<T>(data: T) {
  return { d: { bizCode: 1, msg: null, data } };
}

describe('apis/downloadCenter', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  describe('fetchDownloadCenterList', () => {
    const baseQuery = {
      exportTaskType: '' as const,
      status: '' as const,
      exportTimeBegin: '',
      exportTimeEnd: '',
      page: 1,
      pageSize: 20,
    };

    it('POST Export/V2/getList and maps fields including userName', async () => {
      vi.mocked(defHttp.post).mockResolvedValue(
        wrapData({
          total: 1,
          list: [
            {
              id: 11,
              userName: '张三',
              exportTaskType: 1,
              exportTaskTypeDesc: '券详细',
              status: 3,
              statusDesc: '导出成功',
              desc: '券详细导出',
              exportInTime: '2026-08-11T10:00:00',
              downloadUrl: 'https://example.com/a.xlsx',
            },
          ],
        })
      );

      const result = await fetchDownloadCenterList(baseQuery);

      expect(defHttp.post).toHaveBeenCalledWith({
        url: '/api/mpv-coupon/Export/V2/getList',
        data: { pageIndex: 1, pageSize: 20 },
      });
      expect(result).toEqual({
        total: 1,
        list: [
          {
            id: 11,
            userName: '张三',
            exportTaskType: 1,
            exportTaskTypeDesc: '券详细',
            status: 3,
            statusDesc: '导出成功',
            desc: '券详细导出',
            exportInTime: '2026-08-11T10:00:00',
            downloadUrl: 'https://example.com/a.xlsx',
          },
        ],
      });
    });

    it('omits empty enums/dates and maps page → pageIndex', async () => {
      vi.mocked(defHttp.post).mockResolvedValue(wrapData({ list: [], total: 0 }));

      await fetchDownloadCenterList({
        ...baseQuery,
        exportTaskType: 1,
        status: 3,
        exportTimeBegin: '2026-08-01',
        exportTimeEnd: '2026-08-11',
        page: 2,
        pageSize: 50,
      });

      expect(vi.mocked(defHttp.post).mock.calls[0][0].data).toEqual({
        exportTaskType: 1,
        status: 3,
        exportTimeBegin: '2026-08-01',
        exportTimeEnd: '2026-08-11',
        pageIndex: 2,
        pageSize: 50,
      });
    });

    it('userName missing becomes empty string', async () => {
      vi.mocked(defHttp.post).mockResolvedValue(
        wrapData({
          total: 1,
          list: [{ id: 1, exportTaskType: 1, status: 1 }],
        })
      );
      const result = await fetchDownloadCenterList(baseQuery);
      expect(result.list[0].userName).toBe('');
    });

    it('bizCode !== 1 throws', async () => {
      vi.mocked(defHttp.post).mockResolvedValue({
        d: { bizCode: 0, msg: '失败', data: null },
      });
      await expect(fetchDownloadCenterList(baseQuery)).rejects.toThrow('失败');
    });

    it('list null → empty array', async () => {
      vi.mocked(defHttp.post).mockResolvedValue(wrapData({ list: null, total: 0 }));
      await expect(fetchDownloadCenterList(baseQuery)).resolves.toEqual({
        list: [],
        total: 0,
      });
    });
  });

  describe('downloadExportFile', () => {
    it('GET DownloadFile with id and triggers blob download', async () => {
      const click = vi.fn();
      const revoke = vi.fn();
      vi.stubGlobal(
        'fetch',
        vi.fn().mockResolvedValue({
          ok: true,
          blob: async () => new Blob(['xlsx'], { type: 'application/octet-stream' }),
          headers: { get: () => null },
        })
      );
      vi.stubGlobal('URL', {
        createObjectURL: vi.fn(() => 'blob:mock'),
        revokeObjectURL: revoke,
      });
      const createElement = document.createElement.bind(document);
      vi.spyOn(document, 'createElement').mockImplementation(tag => {
        const el = createElement(tag);
        if (tag === 'a') {
          Object.defineProperty(el, 'click', { value: click });
        }
        return el;
      });

      await downloadExportFile(99);

      expect(fetch).toHaveBeenCalledWith('/api/mpv-coupon/Export/V2/DownloadFile?id=99', {
        method: 'GET',
        credentials: 'include',
      });
      expect(click).toHaveBeenCalled();
      expect(revoke).toHaveBeenCalledWith('blob:mock');

      vi.unstubAllGlobals();
      vi.restoreAllMocks();
    });

    it('non-ok response throws', async () => {
      vi.stubGlobal(
        'fetch',
        vi.fn().mockResolvedValue({ ok: false, status: 500, blob: async () => new Blob() })
      );
      await expect(downloadExportFile(1)).rejects.toThrow('下载失败');
      vi.unstubAllGlobals();
    });
  });
});
```

- [ ] **Step 2: Run API tests to verify fail**

```powershell
pnpm test -- src/apis/downloadCenter/__tests__/index.spec.ts
```

Expected: FAIL (module not found)

- [ ] **Step 3: Implement API module**

Create `src/apis/downloadCenter/index.ts`:

```ts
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
```

- [ ] **Step 4: Run API tests**

```powershell
pnpm test -- src/apis/downloadCenter/__tests__/index.spec.ts
```

Expected: PASS

Fix JSON-error branch if the test double needs `headers.get` — keep implementation aligned with tests; if `blob.type` check breaks the happy path test (`application/octet-stream`), leave as-is (tests use octet-stream).

---

### Task 3: Mock list API

**Files:**

- Create: `mock/downloadCenter/index.ts`

**Interfaces:**

- Produces: vite-plugin-mock handlers for `POST /api/mpv-coupon/Export/V2/getList`

- [ ] **Step 1: Create mock**

Create `mock/downloadCenter/index.ts`:

```ts
import type { MockMethod } from 'vite-plugin-mock';

const STATUS_DESC: Record<number, string> = {
  1: '排队中',
  2: '导出中',
  3: '导出成功',
  4: '失败',
  5: '已失效',
};

const TYPE_DESC: Record<number, string> = {
  1: '券详细',
  2: '第三方券',
  3: '渠道领取详细',
  5: '猫管家发券',
  9: '导出发券详情数据',
  15: '券码导出-纯券码',
  18: '猫管家券核销明细',
};

const TYPE_KEYS = Object.keys(TYPE_DESC).map(Number);

function pad(n: number, len = 2): string {
  return String(n).padStart(len, '0');
}

function mockRecord(index: number): Record<string, unknown> {
  const exportTaskType = TYPE_KEYS[index % TYPE_KEYS.length];
  const status = (index % 5) + 1;
  const day = (index % 28) + 1;
  return {
    id: index + 1,
    uid: 1000 + index,
    userName: `用户${index + 1}`,
    email: `user${index + 1}@example.com`,
    exportTaskType,
    exportTaskTypeDesc: TYPE_DESC[exportTaskType],
    status,
    statusDesc: STATUS_DESC[status],
    desc: `${TYPE_DESC[exportTaskType]}任务`,
    downloadUrl: status === 3 ? `https://example.com/export-${index + 1}.xlsx` : '',
    createTime: `2026-08-${pad(day)}T09:00:00`,
    exportInTime: `2026-08-${pad(day)}T10:00:00`,
    exportEndTime: status >= 3 ? `2026-08-${pad(day)}T10:05:00` : '',
  };
}

const TOTAL = 47;
const ALL = Array.from({ length: TOTAL }, (_, i) => mockRecord(i));

function wrapBiz<T>(data: T) {
  return { m: 1, e: '', d: { bizCode: 1, msg: null, data } };
}

export default [
  {
    url: '/api/mpv-coupon/Export/V2/getList',
    method: 'post',
    response: ({ body }: { body: Record<string, unknown> }) => {
      let list = ALL.slice();
      const type = body?.exportTaskType;
      const status = body?.status;
      if (type !== undefined && type !== null && type !== '') {
        list = list.filter(r => r.exportTaskType === Number(type));
      }
      if (status !== undefined && status !== null && status !== '') {
        list = list.filter(r => r.status === Number(status));
      }
      const begin = body?.exportTimeBegin ? String(body.exportTimeBegin) : '';
      const end = body?.exportTimeEnd ? String(body.exportTimeEnd) : '';
      if (begin) list = list.filter(r => String(r.exportInTime) >= begin);
      if (end) list = list.filter(r => String(r.exportInTime).slice(0, 10) <= end.slice(0, 10));

      const pageIndex = Number(body?.pageIndex ?? 1);
      const pageSize = Number(body?.pageSize ?? 20);
      const start = (pageIndex - 1) * pageSize;
      return wrapBiz({ list: list.slice(start, start + pageSize), total: list.length });
    },
  },
] as MockMethod[];
```

- [ ] **Step 2: Confirm mock is auto-loaded**

Check how mocks are registered (usually `vite-plugin-mock` scans `mock/`). No code change if already recursive. If there is an explicit index, add the new module — only if such an index exists.

```powershell
rg "vite-plugin-mock|mock/" vite.config.ts
```

If mocks are glob-loaded from `mock/`, nothing else to do.

---

### Task 4: List page + component tests

**Files:**

- Create: `src/views/downloadCenter/List.vue`
- Create: `src/views/downloadCenter/__tests__/List.spec.ts`

**Interfaces:**

- Consumes: `fetchDownloadCenterList`, `downloadExportFile` from `@a/downloadCenter`; constants from `./constants`; types from `./types`

- [ ] **Step 1: Write failing List tests**

Create `src/views/downloadCenter/__tests__/List.spec.ts`:

```ts
import { flushPromises, mount } from '@vue/test-utils';
import ElementPlus from 'element-plus';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import List from '../List.vue';

vi.mock('@a/downloadCenter', () => ({
  fetchDownloadCenterList: vi.fn(),
  downloadExportFile: vi.fn(),
}));

import { downloadExportFile, fetchDownloadCenterList } from '@a/downloadCenter';

const successRow = {
  id: 1,
  userName: '张三',
  exportTaskType: 1,
  exportTaskTypeDesc: '券详细',
  status: 3,
  statusDesc: '导出成功',
  desc: '描述A',
  exportInTime: '2026-08-11T10:00:00',
};

const queueRow = {
  ...successRow,
  id: 2,
  userName: '李四',
  status: 1,
  statusDesc: '排队中',
  desc: '描述B',
};

function createWrapper() {
  return mount(List, {
    global: { plugins: [ElementPlus] },
  });
}

describe('DownloadCenterList', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.mocked(fetchDownloadCenterList).mockResolvedValue({ list: [], total: 0 });
    vi.mocked(downloadExportFile).mockResolvedValue(undefined);
  });

  it('mount loads list', async () => {
    createWrapper();
    await flushPromises();
    expect(fetchDownloadCenterList).toHaveBeenCalledTimes(1);
  });

  it('renders title 下载中心', () => {
    const wrapper = createWrapper();
    expect(wrapper.text()).toContain('下载中心');
  });

  it('shows download only for export success', async () => {
    vi.mocked(fetchDownloadCenterList).mockResolvedValue({
      list: [successRow, queueRow],
      total: 2,
    });
    const wrapper = createWrapper();
    await flushPromises();

    const downloadButtons = wrapper.findAll('button').filter(b => b.text().includes('下载'));
    expect(downloadButtons).toHaveLength(1);
  });

  it('click download calls downloadExportFile with id', async () => {
    vi.mocked(fetchDownloadCenterList).mockResolvedValue({
      list: [successRow],
      total: 1,
    });
    const wrapper = createWrapper();
    await flushPromises();

    const btn = wrapper.findAll('button').find(b => b.text().includes('下载'));
    await btn?.trigger('click');
    await flushPromises();

    expect(downloadExportFile).toHaveBeenCalledWith(1);
  });

  it('reset resets page and reloads', async () => {
    const wrapper = createWrapper();
    await flushPromises();
    vi.mocked(fetchDownloadCenterList).mockClear();

    const resetBtn = wrapper.findAll('button').find(b => b.text().includes('重置'));
    await resetBtn?.trigger('click');
    await flushPromises();

    expect(fetchDownloadCenterList).toHaveBeenCalledTimes(1);
  });

  it('renders userName and falls back to - when empty', async () => {
    vi.mocked(fetchDownloadCenterList).mockResolvedValue({
      list: [{ ...successRow, userName: '' }],
      total: 1,
    });
    const wrapper = createWrapper();
    await flushPromises();
    expect(wrapper.text()).toContain('-');
  });
});
```

- [ ] **Step 2: Run List tests to verify fail**

```powershell
pnpm test -- src/views/downloadCenter/__tests__/List.spec.ts
```

Expected: FAIL (List.vue missing)

- [ ] **Step 3: Implement List.vue**

Create `src/views/downloadCenter/List.vue`:

```vue
<template>
  <el-card>
    <h3>下载中心</h3>
    <el-divider />
    <el-form ref="formRef" :model="query" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="6">
          <el-form-item label="导出类型" prop="exportTaskType">
            <el-select v-model="query.exportTaskType" placeholder="请选择导出类型" clearable>
              <el-option
                v-for="opt in EXPORT_TASK_TYPE_OPTIONS"
                :key="opt.value"
                :label="opt.label"
                :value="opt.value"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="6">
          <el-form-item label="导出状态" prop="status">
            <el-select v-model="query.status" placeholder="请选择导出状态" clearable>
              <el-option
                v-for="opt in EXPORT_STATUS_OPTIONS"
                :key="opt.value"
                :label="opt.label"
                :value="opt.value"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="导出时间">
            <el-date-picker
              v-model="dateRange"
              type="daterange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="YYYY-MM-DD"
              style="width: 100%"
            />
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" :icon="Search" @click="handleSearch">
          查询
        </el-button>
        <el-button round plain type="primary" :icon="RefreshLeft" @click="handleReset">
          重置
        </el-button>
      </el-form-item>
    </el-form>

    <el-divider />

    <el-table v-loading="loading" :data="tableData" stripe style="width: 100%">
      <el-table-column prop="id" label="id" width="90" align="center" />
      <el-table-column label="用户" min-width="120" show-overflow-tooltip>
        <template #default="{ row }">
          {{ (row as DownloadCenterItem).userName || '-' }}
        </template>
      </el-table-column>
      <el-table-column label="导出数据类型" min-width="160" show-overflow-tooltip>
        <template #default="{ row }">
          {{
            (row as DownloadCenterItem).exportTaskTypeDesc ||
            EXPORT_TASK_TYPE_LABEL[(row as DownloadCenterItem).exportTaskType] ||
            '-'
          }}
        </template>
      </el-table-column>
      <el-table-column label="导出状态" width="120" align="center">
        <template #default="{ row }">
          <el-tag
            v-if="(row as DownloadCenterItem).status"
            :type="EXPORT_STATUS_TAG[(row as DownloadCenterItem).status] || 'info'"
          >
            {{
              (row as DownloadCenterItem).statusDesc ||
              EXPORT_STATUS_LABEL[(row as DownloadCenterItem).status] ||
              '-'
            }}
          </el-tag>
          <span v-else>-</span>
        </template>
      </el-table-column>
      <el-table-column prop="desc" label="描述" min-width="160" show-overflow-tooltip />
      <el-table-column label="导出时间" min-width="170">
        <template #default="{ row }">
          {{ (row as DownloadCenterItem).exportInTime || '-' }}
        </template>
      </el-table-column>
      <el-table-column label="操作" fixed="right" width="100" align="center">
        <template #default="{ row }">
          <el-button
            v-if="(row as DownloadCenterItem).status === EXPORT_STATUS_SUCCESS"
            type="primary"
            link
            :loading="downloadingId === (row as DownloadCenterItem).id"
            @click="handleDownload(row as DownloadCenterItem)"
          >
            下载
          </el-button>
        </template>
      </el-table-column>
    </el-table>

    <div class="table-pagination">
      <el-pagination
        v-model:current-page="query.page"
        v-model:page-size="query.pageSize"
        prev-text="上一页"
        next-text="下一页"
        :total="total"
        :page-sizes="[20, 50, 100]"
        layout="prev, pager, next, sizes"
        :background="DEFAULT_PAGINATION.background"
        @size-change="handleSizeChange"
        @current-change="fetchList"
      />
    </div>
  </el-card>
</template>

<script setup lang="ts">
  import { Search, RefreshLeft } from '@element-plus/icons-vue';
  import type { FormInstance } from 'element-plus';
  import {
    EXPORT_STATUS_OPTIONS,
    EXPORT_STATUS_LABEL,
    EXPORT_STATUS_TAG,
    EXPORT_STATUS_SUCCESS,
    EXPORT_TASK_TYPE_OPTIONS,
    EXPORT_TASK_TYPE_LABEL,
  } from './constants';
  import type { DownloadCenterItem, DownloadCenterQuery } from './types';

  defineOptions({ name: 'DownloadCenterList' });
  definePage({
    name: 'DownloadCenterList',
    meta: { title: '下载中心' },
  });

  const formRef = ref<FormInstance>();
  const loading = ref(false);
  const downloadingId = ref<number | null>(null);
  const total = ref(0);
  const tableData = ref<DownloadCenterItem[]>([]);
  const dateRange = ref<[string, string] | null>(null);

  const query = reactive<DownloadCenterQuery>({
    exportTaskType: '',
    status: '',
    exportTimeBegin: '',
    exportTimeEnd: '',
    page: DEFAULT_PAGINATION.page,
    pageSize: 20,
  });

  function syncDateRangeToQuery() {
    query.exportTimeBegin = dateRange.value?.[0] ?? '';
    query.exportTimeEnd = dateRange.value?.[1] ?? '';
  }

  async function fetchList() {
    loading.value = true;
    syncDateRangeToQuery();
    try {
      const res = await fetchDownloadCenterList(query);
      tableData.value = res.list;
      total.value = res.total;
    } catch {
      ElMessage.error('查询下载列表失败');
    } finally {
      loading.value = false;
    }
  }

  function handleSearch() {
    query.page = DEFAULT_PAGINATION.page;
    fetchList();
  }

  function handleReset() {
    formRef.value?.resetFields();
    dateRange.value = null;
    query.exportTimeBegin = '';
    query.exportTimeEnd = '';
    query.page = DEFAULT_PAGINATION.page;
    fetchList();
  }

  function handleSizeChange() {
    query.page = DEFAULT_PAGINATION.page;
    fetchList();
  }

  async function handleDownload(row: DownloadCenterItem) {
    downloadingId.value = row.id;
    try {
      await downloadExportFile(row.id);
    } catch (error: unknown) {
      ElMessage.error(error instanceof Error ? error.message : '下载失败');
    } finally {
      downloadingId.value = null;
    }
  }

  onMounted(fetchList);
</script>

<style scoped lang="less">
  .table-pagination {
    display: flex;
    justify-content: flex-end;
    margin-top: 16px;
  }
</style>
```

Notes for implementer:

- `fetchDownloadCenterList` / `downloadExportFile` / `DEFAULT_PAGINATION` / `ElMessage` / `ref` / `reactive` / `onMounted` are auto-imported — do not manually import them unless the test environment requires it.
- If List tests fail on unresolved auto-imports, add explicit imports from `@a/downloadCenter` and `@/utils/constant/pagination` in the script (prefer matching sibling pages; thirdCoupon relies on auto-import).
- Slot params: use `{ row }` + `as DownloadCenterItem` (no typed slot annotation).

- [ ] **Step 4: Run List tests**

```powershell
pnpm test -- src/views/downloadCenter/__tests__/List.spec.ts
```

Expected: PASS

- [ ] **Step 5: Run full related suite + typecheck**

```powershell
pnpm test -- src/views/downloadCenter src/apis/downloadCenter
pnpm typecheck
```

Expected: PASS (typed-router may regenerate on next `pnpm dev`; if `definePage` types complain until then, run `pnpm dev` briefly or accept generated `typed-router.d.ts` update without committing unless user asks).

---

## Self-Review Checklist (plan author)

| Spec requirement                                          | Task                      |
| --------------------------------------------------------- | ------------------------- |
| Filters: type / status / time                             | Task 4                    |
| Columns: id / user / type / status / desc / time / action | Task 4                    |
| Download only status=3, hidden otherwise                  | Task 4                    |
| Direct file download via DownloadFile                     | Task 2 + 4                |
| userName with `-` fallback                                | Task 2 transform + Task 4 |
| Module structure + mock + tests                           | Tasks 1–4                 |
| No handlerExportCommon change                             | Global Constraints        |
| Enums per spec (no 4/8 in types)                          | Task 1                    |

No placeholders left. Types/function names consistent across tasks (`fetchDownloadCenterList`, `downloadExportFile`, `DownloadCenterQuery`, `EXPORT_STATUS_SUCCESS`).
