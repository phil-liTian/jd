import { beforeEach, describe, expect, it, vi } from 'vitest';
import { checkCouponCode, fetchVerifyList } from '../index';

// mock @/apis/index 的 defHttp
vi.mock('@/apis/index', () => ({
  defHttp: {
    get: vi.fn(),
  },
}));

import { defHttp } from '@/apis/index';

describe('apis/coupon-verify', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  describe('checkCouponCode', () => {
    it('券码有效时返回 valid=true 及 message', async () => {
      vi.mocked(defHttp.get).mockResolvedValue({
        m: 0,
        e: '',
        d: { valid: true, message: '券码有效' },
      });

      const result = await checkCouponCode('123');

      expect(defHttp.get).toHaveBeenCalledWith({
        url: '/api/coupon-verify/check',
        params: { couponCode: '123' },
      });
      expect(result).toEqual({ valid: true, message: '券码有效' });
    });

    it('券码无效时返回 valid=false 及 message', async () => {
      vi.mocked(defHttp.get).mockResolvedValue({
        m: 0,
        e: '',
        d: { valid: false, message: '券码不存在' },
      });

      const result = await checkCouponCode('invalid');

      expect(result).toEqual({ valid: false, message: '券码不存在' });
    });

    it('接口响应缺少 d 时返回默认值', async () => {
      vi.mocked(defHttp.get).mockResolvedValue(null);

      const result = await checkCouponCode('123');

      expect(result).toEqual({ valid: false, message: '' });
    });

    it('接口响应 d 为空对象时使用默认值', async () => {
      vi.mocked(defHttp.get).mockResolvedValue({ m: 0, e: '', d: {} });

      const result = await checkCouponCode('123');

      expect(result.valid).toBe(false);
      expect(result.message).toBe('');
    });
  });

  describe('fetchVerifyList', () => {
    const baseQuery = {
      page: 1,
      pageSize: 20,
    };

    it('正常返回 list 和 total', async () => {
      const mockList = [
        {
          id: '1',
          couponCode: 'CODE001',
          couponName: '测试券',
          templateNo: 'T001',
          codeSource: 'internal' as const,
          templateCreator: '系统',
          thirdPartyName: '',
          couponType: 'cash' as const,
          couponStatus: 'normal' as const,
          validStart: '2026-01-01',
          validEnd: '2026-12-31',
          userNickname: '测试用户',
          mobile: '13800138000',
          uid: 'U001',
          useStatus: 'used' as const,
          verifierType: '商户',
          verifierSubject: '商户A',
          verifyBusiness: '优惠核销',
          verifyTime: '2026-07-01 10:00:00',
          verifyAccount: 'admin',
        },
      ];

      vi.mocked(defHttp.get).mockResolvedValue({
        m: 0,
        e: '',
        d: { list: mockList, total: 1 },
      });

      const result = await fetchVerifyList(baseQuery);

      expect(defHttp.get).toHaveBeenCalledWith({
        url: '/api/coupon-verify/list',
        params: {
          page: 1,
          pageSize: 20,
          templateNo: undefined,
          couponName: undefined,
          couponCode: undefined,
          userNickname: undefined,
          mobile: undefined,
          uid: undefined,
          couponType: undefined,
          couponStatus: undefined,
          useStatus: undefined,
          codeSource: undefined,
          verifyBusiness: undefined,
          verifyAccount: undefined,
          verifyTimeStart: undefined,
          verifyTimeEnd: undefined,
        },
      });
      expect(result.list).toHaveLength(1);
      expect(result.total).toBe(1);
    });

    it('接口响应缺少 d 时返回空 list 和 total=0', async () => {
      vi.mocked(defHttp.get).mockResolvedValue(null);

      const result = await fetchVerifyList(baseQuery);

      expect(result).toEqual({ list: [], total: 0 });
    });
  });

  describe('UI 入参 → API 入参转换', () => {
    it('verifyTimeRange 拆分为 verifyTimeStart / verifyTimeEnd', async () => {
      vi.mocked(defHttp.get).mockResolvedValue({
        m: 0,
        e: '',
        d: { list: [], total: 0 },
      });

      await fetchVerifyList({
        page: 1,
        pageSize: 20,
        verifyTimeRange: ['2026-07-01', '2026-07-31'],
      });

      const callArg = vi.mocked(defHttp.get).mock.calls[0][0];
      expect(callArg.params.verifyTimeStart).toBe('2026-07-01');
      expect(callArg.params.verifyTimeEnd).toBe('2026-07-31');
    });

    it('空字符串枚举字段转 undefined 不传给后端', async () => {
      vi.mocked(defHttp.get).mockResolvedValue({
        m: 0,
        e: '',
        d: { list: [], total: 0 },
      });

      await fetchVerifyList({
        page: 1,
        pageSize: 20,
        couponType: '',
        couponStatus: '',
        useStatus: '',
        codeSource: '',
      });

      const callArg = vi.mocked(defHttp.get).mock.calls[0][0];
      expect(callArg.params.couponType).toBeUndefined();
      expect(callArg.params.couponStatus).toBeUndefined();
      expect(callArg.params.useStatus).toBeUndefined();
      expect(callArg.params.codeSource).toBeUndefined();
    });

    it('非空字符串字段保留原值', async () => {
      vi.mocked(defHttp.get).mockResolvedValue({
        m: 0,
        e: '',
        d: { list: [], total: 0 },
      });

      await fetchVerifyList({
        page: 1,
        pageSize: 20,
        couponType: 'cash',
        templateNo: 'T001',
      });

      const callArg = vi.mocked(defHttp.get).mock.calls[0][0];
      expect(callArg.params.couponType).toBe('cash');
      expect(callArg.params.templateNo).toBe('T001');
    });
  });
});
