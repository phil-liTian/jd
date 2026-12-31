import type { MockMethod } from 'vite-plugin-mock';

const TYPE_DESC: Record<number, string> = {
  1: '代金券',
  2: '折扣券',
  3: '兑换券',
  4: '优惠券',
  5: '停车券',
  7: '入场券',
};

const SEND_NODE_TYPE_DESC: Record<number, string> = {
  1: '集团',
  2: '项目组',
  3: '项目',
  4: '项目子节点',
};

const DONATION_STATE_DESC: Record<number, string> = {
  1: '待领取',
  2: '已领取',
};

function mockRecord(index: number): Record<string, unknown> {
  const type = [1, 2, 3, 5, 7][index % 5];
  const donationState = (index % 2) + 1;
  const day = (index % 28) + 1;
  const pad = (n: number) => String(n).padStart(2, '0');
  return {
    ID: index + 1,
    CVRID: 1000 + index,
    CVRNo: `QM20260402000${index + 4}`,
    CVIID: 2000 + index,
    CVIName: `示例券名称${index + 1}`,
    VCode: `KQ1008020260409000${index + 1}`,
    Type: type,
    TypeDesc: TYPE_DESC[type],
    UseState: 3,
    UseStateDesc: '未使用',
    DonationNo: `DN${index + 1}`,
    BestowUserID: 188000000 + index,
    BestowMobile: `1390000000${index}`,
    AcceptUserID: 288000000 + index,
    AcceptMobile: `1390001000${index}`,
    AcceptTime: donationState === 2 ? `2026-04-${pad(day)}T09:24:38` : '',
    DonationState: donationState,
    DonationStateDesc: DONATION_STATE_DESC[donationState],
    PlatformType: 1,
    PlatformTypeDesc: '猫酷券',
    CreateTime: `2026-04-${pad(day)}T09:20:11`,
    IssueTime: `2026-04-${pad(day)}T08:55:40`,
    SendNodeType: 3,
    SendNodeTypeDesc: SEND_NODE_TYPE_DESC[3],
    SendNodeName: '上海静安项目',
    SendChannel: 1,
    SendBusinessDesc: ['活动', '团购', '游戏', '后台导出券码'][index % 4],
    ThirdPartyChannelID1: `ISS-${1000 + index}`,
    ThirdPartyChannelID2: `ISS-${1000 + index}-01`,
    ThirdPartyChannelID3: `ISS-${1000 + index}-01-01`,
    ThirdPartyChannelID4: `ISS-${1000 + index}-01-01-01`,
  };
}

const TOTAL = 35;
const ALL = Array.from({ length: TOTAL }, (_, i) => mockRecord(i));

function wrapBiz<T>(data: T) {
  return { m: 1, e: '', d: { bizCode: 1, msg: null, data } };
}

export default [
  {
    url: '/api/mpv-coupon/CouponDonation/V2/getList',
    method: 'post',
    response: ({ body }: { body: Record<string, unknown> }) => {
      let list = ALL.slice();
      const cvrNo = body?.CVRNo ? String(body.CVRNo) : '';
      const cviName = body?.CVIName ? String(body.CVIName) : '';
      const vCode = body?.VCode ? String(body.VCode) : '';
      const type = body?.Type;
      const donationState = body?.DonationState;
      const bestowMobile = body?.BestowMobile ? String(body.BestowMobile) : '';
      const acceptMobile = body?.AcceptMobile ? String(body.AcceptMobile) : '';

      if (cvrNo) list = list.filter(r => String(r.CVRNo).includes(cvrNo));
      if (cviName) list = list.filter(r => String(r.CVIName).includes(cviName));
      if (vCode) list = list.filter(r => String(r.VCode).includes(vCode));
      if (type) list = list.filter(r => r.Type === Number(type));
      if (donationState) list = list.filter(r => r.DonationState === Number(donationState));
      if (bestowMobile) list = list.filter(r => String(r.BestowMobile).includes(bestowMobile));
      if (acceptMobile) list = list.filter(r => String(r.AcceptMobile).includes(acceptMobile));

      const pageIndex = Number(body?.PageIndex ?? 1);
      const pageSize = Number(body?.PageSize ?? 20);
      const start = (pageIndex - 1) * pageSize;
      return wrapBiz({ list: list.slice(start, start + pageSize), total: list.length });
    },
  },
  {
    url: '/api/mpv-coupon/CouponDonation/V2/RequestExport',
    method: 'post',
    response: () => wrapBiz('export-task-id-17'),
  },
] as MockMethod[];
