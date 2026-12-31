import { beforeEach, describe, expect, it, vi } from 'vitest';
import { checkCouponRevokeV2, resetCouponRevokeV2 } from '../index';

vi.mock('@/apis/index', () => ({
  defHttp: {
    post: vi.fn(),
  },
}));

import { defHttp } from '@/apis/index';

describe('apis/couponRevoke', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  describe('checkCouponRevokeV2', () => {
    it('校验成功返回 detail', async () => {
      vi.mocked(defHttp.post).mockResolvedValue({
        d: {
          bizCode: 0,
          msg: null,
          data: {
            Name: '测试券',
            VCode: '123',
            UserID: 1001,
            UseNodeTypeName: '项目',
            UseNodeName: '上海旗舰店',
            UseSourceName: '优惠核销',
            OperatorTimeDesc: '2026-04-09 10:47:20',
            NickName: '张三',
            Mobile: '13800138000',
          },
        },
      });

      const result = await checkCouponRevokeV2('123');
      expect(defHttp.post).toHaveBeenCalledWith({
        url: '/api/mpv-coupon/Cancellation/V2/checkcoupon',
        data: { VCode: '123' },
      });
      expect(result.valid).toBe(true);
      expect(result.detail).toMatchObject({
        Name: '测试券',
        VCode: '123',
        UserID: 1001,
        UseNodeName: '上海旗舰店',
      });
    });

    it('校验失败返回 valid=false', async () => {
      vi.mocked(defHttp.post).mockResolvedValue({
        d: { bizCode: 2, msg: '券码不存在', data: null },
      });
      const result = await checkCouponRevokeV2('invalid');
      expect(result).toEqual({ valid: false, message: '券码不存在' });
    });
  });

  describe('resetCouponRevokeV2', () => {
    it('POST 撤销核销接口', async () => {
      vi.mocked(defHttp.post).mockResolvedValue({
        d: { bizCode: 0, msg: null, data: {} },
      });
      await resetCouponRevokeV2({
        VCode: '123',
        UserID: 1001,
        CancelTypeList: [2, 1],
        CancelDesc: '其他说明',
      });
      expect(defHttp.post).toHaveBeenCalledWith({
        url: '/api/mpv-coupon/Cancellation/V2/resetcoupon',
        data: {
          VCode: '123',
          UserID: 1001,
          CancelTypeList: [2, 1],
          CancelDesc: '其他说明',
        },
      });
    });
  });
});
