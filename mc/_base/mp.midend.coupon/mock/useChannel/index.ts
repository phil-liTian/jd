import type { MockMethod } from 'vite-plugin-mock';

const NAMES = [
  '标准渠道-官网',
  '标准渠道-APP',
  '定制渠道-华东区',
  '定制渠道-华南区',
  '型动计划',
  '停车缴费加购',
  '电商（抖音）',
  '星河-提货卡',
  '支付宝专用金',
  '企业微信',
];

function mockRecord(index: number) {
  const id = 50 - index;
  const channelType = index % 3 === 0 ? 1 : 2;
  const date = new Date(2026, 3, 29 - index);
  const dateStr = `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')} ${String(Math.floor(Math.random() * 24)).padStart(2, '0')}:${String(Math.floor(Math.random() * 60)).padStart(2, '0')}:${String(Math.floor(Math.random() * 60)).padStart(2, '0')}`;

  return {
    id,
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
    desc: index % 2 === 0 ? '渠道描述信息' : '',
    createID: 1000,
    createName: 'admin',
    createTime: dateStr,
    updateID: 1001,
    updateName: index % 2 === 0 ? 'ext.zhaopengcheng9@jd.com' : 'mc_nxd610344',
    updateTime: dateStr,
  };
}

function wrapBiz<T>(data: T) {
  return { m: 1, e: '', d: { bizCode: 1, msg: null, data } };
}

export default [
  {
    url: '/api/mpv-coupon/Channel/UseChannelListView',
    method: 'post',
    response: ({ body }: { body: Record<string, unknown> }) => {
      const pageIndex = Number(body?.pageIndex ?? 1);
      const pageSize = Number(body?.pageSize ?? 10);
      const nameFilter = (body?.name as string) || '';

      const total = 50;
      const allRecords = Array.from({ length: total }, (_, i) => mockRecord(i));
      const filtered = nameFilter
        ? allRecords.filter(r => r.name.includes(nameFilter))
        : allRecords;
      const start = (pageIndex - 1) * pageSize;
      const list = filtered.slice(start, start + pageSize);
      return wrapBiz({ list, total: filtered.length });
    },
  },
  {
    url: '/api/mpv-coupon/Channel/UseChannelEdit',
    method: 'get',
    response: ({ query }: { query: Record<string, string> }) => {
      const ucid = Number(query.ucid ?? 0);
      if (ucid > 0) {
        return wrapBiz({ model: mockRecord(50 - ucid) });
      }
      return wrapBiz({ model: null });
    },
  },
  {
    url: '/api/mpv-coupon/Channel/PostUseChannelEdit',
    method: 'post',
    response: () => wrapBiz(null),
  },
] as MockMethod[];
