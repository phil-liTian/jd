import { beforeEach, describe, expect, it, vi } from 'vitest';
import {
  checkCouponCode,
  checkCouponCodeV2,
  exportCouponVerifies,
  listCouponVerifies,
  writeOffCouponV2,
} from '../index';

vi.mock('@/apis/index', () => ({
  defHttp: {
    post: vi.fn(),
  },
}));

import { defHttp } from '@/apis/index';

describe('apis/coupon-verify', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  describe('checkCouponCodeV2', () => {
    it('券码有效时返回 valid=true 及 detail', async () => {
      vi.mocked(defHttp.post).mockResolvedValue({
        d: {
          bizCode: 1,
          msg: null,
          data: {
            ruleNo: 'QM001',
            name: '测试券',
            state: 3,
            nodeList: [{ nodeType: 3, nodeId: 4, parentId: 2, nodeName: '上海旗舰店' }],
            relatedVCodes: ['123'],
          },
        },
      });
      const result = await checkCouponCodeV2('123');
      expect(defHttp.post).toHaveBeenCalledWith({
        url: '/api/mpv-coupon/CardVoucher/V2/checkvcode',
        data: { VCode: '123' },
      });
      expect(result.valid).toBe(true);
      expect(result.detail).toMatchObject({
        ruleNo: 'QM001',
        name: '测试券',
        state: 3,
        relatedVCodes: ['123'],
      });
    });

    it('接口失败时返回 valid=false', async () => {
      vi.mocked(defHttp.post).mockResolvedValue({
        d: { bizCode: 2, msg: '券码无效', data: null },
      });
      const result = await checkCouponCodeV2('invalid');
      expect(result).toEqual({ valid: false, message: '券码无效' });
    });

    it('兼容旧 checkCouponCode 返回结构', async () => {
      vi.mocked(defHttp.post).mockResolvedValue({
        d: { bizCode: 1, msg: null, data: { ruleNo: 'QM001' } },
      });
      const result = await checkCouponCode('123');
      expect(result).toEqual({ valid: true, message: '校验通过' });
    });
  });

  describe('listCouponVerifies', () => {
    it('POST 列表接口并转换 PascalCase 字段', async () => {
      vi.mocked(defHttp.post).mockResolvedValue({
        d: {
          bizCode: 1,
          msg: null,
          data: {
            total: 1,
            list: [
              {
                ID: 9,
                RuleNo: 'QM001',
                IsThirdVCode: false,
                CreateNodeType: 3,
                CreateNodeID: 4,
                ThirdPartyName: '',
                Type: 1,
                Name: '测试券',
                VCode: 'CODE001',
                State: 3,
                EnableTime: '2026-01-01',
                OverdueTime: '2026-12-31',
                Mobile: '13800138000',
                UserID: 1001,
                NickName: '张三',
                UseState: 1,
                UseNodeType: 3,
                UseNodeName: '上海旗舰店',
                OperatorTime: '2026-07-01 10:00:00',
                OperatorName: 'admin',
                UseSource: 2,
                UseChannels: [],
                SendChannels: [],
                SendOrgs: [],
                VerifyOrgs: [],
              },
            ],
          },
        },
      });

      const result = await listCouponVerifies({
        pageIndex: 1,
        pageSize: 20,
        nickName: '张三',
      });

      expect(defHttp.post).toHaveBeenCalledWith({
        url: '/api/mpv-coupon/couponverf/v2/list',
        data: { pageIndex: 1, pageSize: 20, nickName: '张三' },
      });
      expect(result.total).toBe(1);
      expect(result.list[0]).toMatchObject({
        id: 9,
        ruleNo: 'QM001',
        vcode: 'CODE001',
        nickName: '张三',
        useNodeName: '上海旗舰店',
      });
    });

    it('bizCode !== 1 时抛错', async () => {
      vi.mocked(defHttp.post).mockResolvedValue({
        d: { bizCode: 0, msg: '失败', data: null },
      });
      await expect(listCouponVerifies({ pageIndex: 1, pageSize: 20 })).rejects.toThrow('失败');
    });

    it('list 为 null 时返回空数组', async () => {
      vi.mocked(defHttp.post).mockResolvedValue({
        d: { bizCode: 1, msg: null, data: { list: null, total: 0 } },
      });
      const result = await listCouponVerifies({ pageIndex: 1, pageSize: 20 });
      expect(result).toEqual({ list: [], total: 0 });
    });
  });

  describe('exportCouponVerifies', () => {
    it('POST 导出接口', async () => {
      vi.mocked(defHttp.post).mockResolvedValue({
        d: { bizCode: 1, msg: null, data: null },
      });
      await exportCouponVerifies({ pageIndex: 1, pageSize: 20, ruleNo: 'QM001' });
      expect(defHttp.post).toHaveBeenCalledWith({
        url: '/api/mpv-coupon/couponverf/v2/export',
        data: { pageIndex: 1, pageSize: 20, ruleNo: 'QM001' },
      });
    });
  });

  describe('writeOffCouponV2', () => {
    it('POST 核销接口', async () => {
      vi.mocked(defHttp.post).mockResolvedValue({
        d: {
          bizCode: 0,
          msg: null,
          data: {
            RuleNo: 'QM001',
            Name: '测试券',
            TypeDesc: '代金券',
            Desc: '满100减20',
            CouponList: [],
          },
        },
      });
      await writeOffCouponV2({
        NodeID: 4,
        NodeType: 3,
        NodeName: '上海旗舰店',
        VCodeList: ['123'],
      });
      expect(defHttp.post).toHaveBeenCalledWith({
        url: '/api/mpv-coupon/CardVoucher/V2/mallverification',
        data: {
          NodeID: 4,
          NodeType: 3,
          NodeName: '上海旗舰店',
          VCodeList: ['123'],
        },
      });
    });
  });
});
