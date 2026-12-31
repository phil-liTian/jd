import type { MockMethod } from 'vite-plugin-mock';

const COUPON_TYPES = ['cash', 'discount', 'parking', 'exchange', 'entrance'] as const;
const COUPON_STATUSES = ['normal', 'invalid', 'frozen'] as const;
const USE_STATUSES = ['unused', 'used', 'expired'] as const;
const CODE_SOURCES = ['internal', 'thirdParty'] as const;
const BUSINESSES = ['停车核销', '商城兑换', '餐饮核销', '影院票务', '零售核销'];
const CREATORS = ['商场自营', '品牌商户', '第三方平台'];
const VERIFIERS = ['收银系统', '自助终端', '手机APP'];

function randomItem<T>(arr: readonly T[]): T {
  return arr[Math.floor(Math.random() * arr.length)];
}

function mockRecord(index: number) {
  const couponType = randomItem(COUPON_TYPES);
  const useStatus = randomItem(USE_STATUSES);
  return {
    id: `${Date.now()}${index}`,
    templateNo: `TPL${String(10000 + index).padStart(6, '0')}`,
    codeSource: randomItem(CODE_SOURCES),
    templateCreator: randomItem(CREATORS),
    thirdPartyName: couponType === 'exchange' ? '京东商城' : '',
    couponType,
    couponName: `${['满100减20', '8折优惠', '停车2小时', '兑换礼品', '景区门票'][COUPON_TYPES.indexOf(couponType)]}券`,
    couponCode: `C${String(Math.floor(Math.random() * 9000000 + 1000000))}`,
    couponStatus: randomItem(COUPON_STATUSES),
    validStart: '2026-01-01',
    validEnd: '2026-12-31',
    userNickname: `用户${index + 1}`,
    mobile: `138${String(Math.floor(Math.random() * 90000000 + 10000000))}`,
    uid: `UID${String(100000 + index)}`,
    useStatus,
    verifierType: randomItem(VERIFIERS),
    verifierSubject: `${randomItem(CREATORS)}门店`,
    verifyBusiness: randomItem(BUSINESSES),
    verifyTime:
      useStatus === 'used'
        ? `2026-07-${String(Math.floor(Math.random() * 15 + 1)).padStart(2, '0')} ${String(Math.floor(Math.random() * 24)).padStart(2, '0')}:${String(Math.floor(Math.random() * 60)).padStart(2, '0')}:00`
        : '',
    verifyAccount: useStatus === 'used' ? `operator${(index % 5) + 1}@mall.com` : '',
  };
}

export default [
  {
    url: '/api/coupon-verify/list',
    method: 'get',
    response: ({ query }: { query: Record<string, string> }) => {
      const page = Number(query.page ?? 1);
      const pageSize = Number(query.pageSize ?? 20);
      const total = 86;
      const start = (page - 1) * pageSize;
      const list = Array.from({ length: Math.min(pageSize, total - start) }, (_, i) =>
        mockRecord(start + i)
      );
      return {
        m: 1,
        e: '',
        d: { list, total },
      };
    },
  },
  {
    url: '/api/coupon-verify/check',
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
