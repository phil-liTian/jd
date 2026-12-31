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
