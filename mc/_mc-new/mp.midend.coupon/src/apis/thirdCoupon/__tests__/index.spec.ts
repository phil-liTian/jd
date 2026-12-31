import { beforeEach, describe, expect, it, vi } from 'vitest';
import { fetchThirdPartyCouponList, exportThirdPartyCoupon } from '../index';

// mock @/apis/index 的 defHttp(仅 post)
vi.mock('@/apis/index', () => ({
  defHttp: {
    post: vi.fn(),
  },
}));

import { defHttp } from '@/apis/index';

function wrapData<T>(data: T) {
  return { d: { bizCode: 1, msg: null, data } };
}

describe('apis/thirdCoupon', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  describe('fetchThirdPartyCouponList', () => {
    const baseQuery = { page: 1, pageSize: 20 };

    it('POST thirdpartycoupon/v2/list 并保留后端 int 码（枚举值即后端码）', async () => {
      vi.mocked(defHttp.post).mockResolvedValue(
        wrapData({
          total: 1,
          list: [
            {
              ID: 9,
              RuleNo: 'TPL000001',
              IsThirdVCode: true,
              Type: 1, // 代金券
              Name: '满100减20券',
              VCode: 'C1234567',
              UseState: 1, // 已使用
              State: 3, // 正常
              ThirdPartyName: '三方A',
              TprNo: 'TP001',
              TprCustomParam: '{"key":"value"}',
            },
          ],
        })
      );

      const result = await fetchThirdPartyCouponList(baseQuery);

      expect(defHttp.post).toHaveBeenCalledWith({
        url: '/api/mpv-coupon/thirdpartycoupon/v2/list',
        data: { pageIndex: 1, pageSize: 20, isThirdVCode: true },
      });
      expect(result.total).toBe(1);
      expect(result.list).toHaveLength(1);
      expect(result.list[0]).toEqual({
        id: '9',
        templateNo: 'TPL000001',
        couponType: 1,
        couponName: '满100减20券',
        couponCode: 'C1234567',
        useStatus: 1,
        status: 3,
        thirdPartyName: '三方A',
        thirdRuleNo: 'TP001',
        thirdBusinessParam: '{"key":"value"}',
      });
    });

    it('bizCode !== 1 时抛错', async () => {
      vi.mocked(defHttp.post).mockResolvedValue({
        d: { bizCode: 0, msg: '失败', data: null },
      });
      await expect(fetchThirdPartyCouponList(baseQuery)).rejects.toThrow('失败');
    });

    it('list 为 null 时返回空数组', async () => {
      vi.mocked(defHttp.post).mockResolvedValue(wrapData({ list: null, total: 0 }));
      const result = await fetchThirdPartyCouponList(baseQuery);
      expect(result).toEqual({ list: [], total: 0 });
    });
  });

  describe('UI 入参 → API 入参转换', () => {
    it('未选的枚举字段不传给后端,分页映射为 pageIndex/pageSize', async () => {
      vi.mocked(defHttp.post).mockResolvedValue(wrapData({ list: [], total: 0 }));

      await fetchThirdPartyCouponList({
        page: 1,
        pageSize: 20,
        couponType: undefined,
        useStatus: undefined,
        status: undefined,
      });

      const callArg = vi.mocked(defHttp.post).mock.calls[0][0];
      expect(callArg.data).toEqual({
        pageIndex: 1,
        pageSize: 20,
        isThirdVCode: true,
      });
    });

    it('枚举值即后端码直接透传,字段名映射为 V2(ruleNo/name/vCode/tprNo/thirdPartyName/type/useState/state)', async () => {
      vi.mocked(defHttp.post).mockResolvedValue(wrapData({ list: [], total: 0 }));

      await fetchThirdPartyCouponList({
        page: 2,
        pageSize: 50,
        couponType: 1, // 代金券
        useStatus: 3, // 未使用
        status: 3, // 正常
        templateNo: 'TPL000001',
        couponName: '满100减20券',
        couponCode: 'C1234567',
        thirdRuleNo: 'TP001',
        thirdPartyName: '三方A',
      });

      const callArg = vi.mocked(defHttp.post).mock.calls[0][0];
      expect(callArg.data).toEqual({
        pageIndex: 2,
        pageSize: 50,
        isThirdVCode: true,
        ruleNo: 'TPL000001',
        name: '满100减20券',
        vCode: 'C1234567',
        tprNo: 'TP001',
        thirdPartyName: '三方A',
        type: 1,
        useState: 3,
        state: 3,
      });
    });
  });

  describe('exportThirdPartyCoupon', () => {
    it('POST thirdpartycoupon/v2/export 并返回内层 BizResult（不解 data）', async () => {
      vi.mocked(defHttp.post).mockResolvedValue({
        d: { bizCode: 1, msg: null, data: { taskId: 99 } },
      });

      const res = await exportThirdPartyCoupon({
        page: 1,
        pageSize: 20,
        templateNo: 'TPL000001',
      });

      expect(defHttp.post).toHaveBeenCalledWith({
        url: '/api/mpv-coupon/thirdpartycoupon/v2/export',
        data: { pageIndex: 1, pageSize: 20, isThirdVCode: true, ruleNo: 'TPL000001' },
      });
      expect(res).toEqual({ bizCode: 1, msg: null, data: { taskId: 99 } });
    });

    it('bizCode !== 1 时也原样返回（交由统一导出方法处理）', async () => {
      vi.mocked(defHttp.post).mockResolvedValue({
        d: { bizCode: 2000, msg: '任务过于频繁', data: null },
      });
      const res = await exportThirdPartyCoupon({ page: 1, pageSize: 20 });
      expect(res.bizCode).toBe(2000);
    });
  });
});
