import type { MockMethod } from 'vite-plugin-mock';

/**
 * 第三方券列表 mock
 * @description 对齐后端 /thirdpartycoupon/v2/list 真实报文:
 *   1) POST,从 body 读 pageIndex/pageSize + 过滤条件(V2 字段名/int 码)
 *   2) 列表项为 V2 形态(PascalCase + int 码),供 apis 层 transformItem 真实路径验证
 *   3) 外层 {m,e,d},内层 BizResult{bizCode,msg,data}(与 mock/couponVerify 一致)
 */

const COUPON_TYPES = [1, 2, 3, 5, 7]; // 1代金券 2折扣券 3兑换券 5停车券 7入场券
const USE_STATES = [1, 3, 4, 6]; // 1已使用 3未使用 4转赠 6废弃
const STATES = [1, 2, 3]; // 1删除 2冻结 3正常
const COUPON_NAME_BY_TYPE: Record<number, string> = {
  1: '满100减20券',
  2: '8折优惠券',
  3: '兑换礼品券',
  5: '停车2小时券',
  7: '景区入场券',
};

function randomItem<T>(arr: readonly T[]): T {
  return arr[Math.floor(Math.random() * arr.length)];
}

function pad(n: number, len = 2): string {
  return String(n).padStart(len, '0');
}

function mockRecord(index: number): Record<string, unknown> {
  const type = randomItem(COUPON_TYPES);
  const useState = randomItem(USE_STATES);
  const state = randomItem(STATES);
  const day = Math.floor(Math.random() * 24) + 1;
  return {
    ID: index + 1,
    RuleNo: `TPL${pad(10000 + index, 6)}`,
    IsThirdVCode: true,
    Type: type,
    Name: COUPON_NAME_BY_TYPE[type],
    VCode: `C${pad(Math.floor(Math.random() * 9000000 + 1000000), 7)}`,
    UseState: useState,
    CreateTime: `2026-07-${pad(day)}T10:00:00`,
    State: state,
  };
}

// 预生成固定数据,保证分页稳定
const TOTAL = 86;
const ALL_RECORDS = Array.from({ length: TOTAL }, (_, i) => mockRecord(i));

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
    url: '/api/mpv-coupon/thirdpartycoupon/v2/list',
    method: 'post',
    response: ({ body }: { body: Record<string, unknown> }) => {
      const pageIndex = Number(body?.pageIndex ?? 1);
      const pageSize = Number(body?.pageSize ?? 20);
      const start = (pageIndex - 1) * pageSize;
      const list = ALL_RECORDS.slice(start, start + pageSize);
      return wrapBiz({ list, total: TOTAL });
    },
  },
] as MockMethod[];
