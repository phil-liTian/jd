import type { MockMethod } from 'vite-plugin-mock';

const VOUCHER_TYPES = [1, 2, 3, 4, 5, 7] as const;
const COUPON_STATES = [2, 3] as const;
const USE_STATES = [1, 2, 3, 5] as const;
const NODE_TYPES = [1, 2, 3, 4] as const;
const BIZ_CODES = [1, 2, 3, 6, 25, 26] as const;
const NAMES = ['满100减20券', '8折优惠券', '停车2小时券', '兑换礼品券', '景区门票券', '入场券'];

function randomItem<T>(arr: readonly T[]): T {
  return arr[Math.floor(Math.random() * arr.length)];
}

function mockRecord(index: number) {
  const type = randomItem(VOUCHER_TYPES);
  const useState = randomItem(USE_STATES);
  const used = useState === 1;
  return {
    ID: 10000 + index,
    RuleNo: `QM${String(202603270001 + index)}`,
    IsThirdVCode: index % 3 === 0,
    CreateNodeType: randomItem(NODE_TYPES),
    CreateNodeID: (index % 7) + 1,
    ThirdPartyName: index % 3 === 0 ? '京东商城' : '',
    Type: type,
    Name: NAMES[VOUCHER_TYPES.indexOf(type)] ?? '测试券',
    VCode: `KQ${String(1000000000 + index)}`,
    State: randomItem(COUPON_STATES),
    EnableTime: '2026-03-30 00:00:00',
    OverdueTime: '2026-12-31 23:59:59',
    AvailableTime: '周一至周日 00:00-23:59',
    SingleCosts: 20,
    Subsidy: 10,
    Mobile: `138${String(10000000 + index).slice(-8)}`,
    UserID: 166223000 + index,
    NickName: `用户${index + 1}`,
    UseInfo: '单笔消费满100元可用',
    VerificationSource: randomItem(BIZ_CODES),
    CreateTime: '2026-03-30 17:48:07',
    SendNodeType: 3,
    SendNodeID: 4,
    SendNodeName: '上海旗舰店',
    SendSource: 2,
    ThirdPartyChannelID1: '',
    ThirdPartyChannelID2: '',
    ThirdPartyChannelID3: '',
    ThirdPartyChannelID4: '',
    IsDonation: false,
    DonationCount: 0,
    UseState: useState,
    UseNodeType: randomItem(NODE_TYPES),
    UseNodeID: 4,
    UseNodeName: used ? '上海旗舰店' : '',
    OperatorTime: used ? `2026-07-${String((index % 28) + 1).padStart(2, '0')} 10:00:00` : '',
    OperatorName: used ? `operator${(index % 5) + 1}` : '',
    UseSource: used ? randomItem(BIZ_CODES) : 0,
    UseChannelID1: '',
    UseChannelID2: '',
    UseChannelID3: '',
    UseChannelID4: '',
    UseChannels: [],
    SendChannels: [],
    SendOrgs: [],
    VerifyOrgs: [],
  };
}

function wrapBiz<T>(data: T) {
  return {
    m: 1,
    e: '',
    d: {
      bizCode: 1,
      msg: null,
      data,
    },
  };
}

export default [
  {
    url: '/api/mpv-coupon/couponverf/v2/list',
    method: 'post',
    response: ({ body }: { body: Record<string, unknown> }) => {
      const pageIndex = Number(body?.pageIndex ?? 1);
      const pageSize = Number(body?.pageSize ?? 20);
      const total = 86;
      const start = (pageIndex - 1) * pageSize;
      const list = Array.from({ length: Math.min(pageSize, Math.max(0, total - start)) }, (_, i) =>
        mockRecord(start + i)
      );
      return wrapBiz({ list, total });
    },
  },
  {
    url: '/api/mpv-coupon/couponverf/v2/export',
    method: 'post',
    response: () => wrapBiz(null),
  },
  {
    url: '/api/mpv-coupon-verify/check',
    method: 'get',
    response: ({ query }: { query: Record<string, string> }) => {
      const valid = query.couponCode === '123';
      return {
        m: 1,
        e: '',
        d: {
          valid,
          message: valid ? '券码有效，可核销' : '券码无效或已使用',
        },
      };
    },
  },
] as MockMethod[];
