import type { MockMethod } from 'vite-plugin-mock';

const NAMES = [
  '3',
  '型动计划',
  '宜家务系统',
  '停车缴费加购',
  '电商（抖音）',
  '星河-提货卡',
  '定制发券',
  '支付宝专用金',
  '企业微信',
  '成都天府大悦城-定制新人礼',
];

function mockRecord(index: number) {
  const id = 63 - index;
  const channelType = index % 3 === 0 ? 1 : 2;
  const state = index === 1 ? 2 : 3;
  const date = new Date(2026, 3, 29 - index);
  const dateStr = `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')} ${String(Math.floor(Math.random() * 24)).padStart(2, '0')}:${String(Math.floor(Math.random() * 60)).padStart(2, '0')}:${String(Math.floor(Math.random() * 60)).padStart(2, '0')}`;
  const channelNo = `QD${date.getFullYear()}${String(date.getMonth() + 1).padStart(2, '0')}${String(date.getDate()).padStart(2, '0')}${String(index + 1).padStart(4, '0')}`;

  return {
    id,
    channelNo,
    name: NAMES[index % NAMES.length],
    channelEnumValue: 10 + index,
    channelType,
    mallIDList: null,
    nodeIDList:
      channelType === 2
        ? [
            { name: '项目组A', id: '10008' },
            { name: '项目组B', id: '10232' },
            { name: '项目组C', id: '10296' },
          ].slice(0, (index % 3) + 1)
        : null,
    desc: '',
    state,
    createID: 1000,
    createName: 'admin',
    createTime: dateStr,
    updateID: 1001,
    updateName: index % 2 === 0 ? 'ext.zhaopengcheng9@jd.com' : `mc_nxd610344`,
    updateTime: dateStr,
  };
}

function wrapBiz<T>(data: T) {
  return { m: 1, e: '', d: { bizCode: 1, msg: null, data } };
}

export default [
  {
    url: '/api/mpv-coupon/Channel/PutInChannelListView',
    method: 'post',
    response: ({ body }: { body: Record<string, unknown> }) => {
      const pageIndex = Number(body?.pageIndex ?? 1);
      const pageSize = Number(body?.pageSize ?? 10);
      const channelNo = (body?.channelNo as string) || '';
      const name = (body?.name as string) || '';
      const state = body?.state as number | undefined;

      const total = 63;
      const allRecords = Array.from({ length: total }, (_, i) => mockRecord(i));
      const filtered = allRecords.filter(r => {
        if (channelNo && !r.channelNo.includes(channelNo)) return false;
        if (name && !r.name.includes(name)) return false;
        if (state !== undefined && r.state !== state) return false;
        return true;
      });
      const start = (pageIndex - 1) * pageSize;
      const list = filtered.slice(start, start + pageSize);
      return wrapBiz({ list, total: filtered.length });
    },
  },
  {
    url: '/api/mpv-coupon/Channel/PutInChannelEdit',
    method: 'get',
    response: ({ query }: { query: Record<string, string> }) => {
      const picid = Number(query.picid ?? 0);
      if (picid > 0) {
        return wrapBiz({ Title: '编辑', picModel: mockRecord(63 - picid) });
      }
      return wrapBiz({ Title: '新增', picModel: null });
    },
  },
  {
    url: '/api/mpv-coupon/Channel/PostPutInChannelEdit',
    method: 'post',
    response: () => wrapBiz(null),
  },
  {
    url: '/api/mpv-coupon/Channel/PutInChannelDisable',
    method: 'post',
    response: () => wrapBiz(null),
  },
] as MockMethod[];
