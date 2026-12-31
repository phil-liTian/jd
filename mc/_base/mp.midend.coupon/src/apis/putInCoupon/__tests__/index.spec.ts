import { beforeEach, describe, expect, it, vi } from 'vitest';
import {
  exportPutInCouponList,
  fetchPutInCouponList,
  fetchRuleAutoComplete,
  toListParams,
} from '../index';
import type { PutInCouponQuery } from '@/types/putInCoupon';

vi.mock('@/apis/index', () => ({
  defHttp: {
    post: vi.fn(),
  },
}));

import { defHttp } from '@/apis/index';

function wrapData<T>(data: T) {
  return { d: { bizCode: 1, msg: null, data } };
}

describe('apis/putInCoupon', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  describe('toListParams', () => {
    it('空枚举与空字符串转为 undefined', () => {
      const query: PutInCouponQuery = {
        ruleNo: '',
        ruleName: '忽略',
        cardVoucherRuleID: '',
        type: '',
        putInChannelID: '',
        thirdPartyName: '',
        pageIndex: 1,
        pageSize: 20,
      };
      expect(toListParams(query)).toEqual({
        pageIndex: 1,
        pageSize: 20,
        ruleNo: undefined,
        cardVoucherRuleID: undefined,
        type: undefined,
        putInChannelID: undefined,
        thirdPartyName: undefined,
      });
    });

    it('透传已选筛选条件', () => {
      const query: PutInCouponQuery = {
        ruleNo: 'CV001',
        ruleName: '测试券',
        cardVoucherRuleID: 9,
        type: 1,
        putInChannelID: 3,
        thirdPartyName: '渠道A',
        pageIndex: 2,
        pageSize: 50,
      };
      expect(toListParams(query)).toEqual({
        pageIndex: 2,
        pageSize: 50,
        ruleNo: 'CV001',
        cardVoucherRuleID: 9,
        type: 1,
        putInChannelID: 3,
        thirdPartyName: '渠道A',
      });
    });
  });

  describe('fetchPutInCouponList', () => {
    it('POST putinpage 并映射列表字段', async () => {
      vi.mocked(defHttp.post).mockResolvedValue(
        wrapData({
          total: 1,
          list: [
            {
              id: 1,
              nodeID: 10,
              cardVoucherRuleID: 101,
              ruleNo: 'CV001',
              ruleName: '代金券A',
              type: 1,
              cardVoucherTypeName: '代金券',
              useSpanDsc: '30天',
              putInChannelID: 2,
              putInChannelName: '积分商城',
              thirdPartyID: 'T1',
              thirdPartyName: '一级A',
              storeCount: 100,
              storeOverCount: 80,
              userModifiedDesc: '2026-08-01 / admin',
              platformType: 1,
              platformTypeDesc: '猫酷券',
              CouponAttribute: '商场',
              GroupRuleNo: 'G001',
              ShopRuleNo: 'S001',
            },
          ],
        })
      );

      const result = await fetchPutInCouponList({
        ruleNo: 'CV001',
        ruleName: '',
        cardVoucherRuleID: '',
        type: '',
        putInChannelID: '',
        thirdPartyName: '',
        pageIndex: 1,
        pageSize: 20,
      });

      expect(defHttp.post).toHaveBeenCalledWith({
        url: '/api/mpv-coupon/PutInCouponManage/v2/putinpage',
        data: {
          pageIndex: 1,
          pageSize: 20,
          ruleNo: 'CV001',
          cardVoucherRuleID: undefined,
          type: undefined,
          putInChannelID: undefined,
          thirdPartyName: undefined,
        },
      });
      expect(result.total).toBe(1);
      expect(result.list[0]).toMatchObject({
        id: 1,
        ruleNo: 'CV001',
        ruleName: '代金券A',
        platformTypeDesc: '猫酷券',
        couponAttribute: '商场',
        groupRuleNo: 'G001',
        shopRuleNo: 'S001',
        putInChannelName: '积分商城',
      });
    });

    it('bizCode !== 1 时抛错', async () => {
      vi.mocked(defHttp.post).mockResolvedValue({
        d: { bizCode: 0, msg: '失败', data: null },
      });
      await expect(
        fetchPutInCouponList({
          ruleNo: '',
          ruleName: '',
          cardVoucherRuleID: '',
          type: '',
          putInChannelID: '',
          thirdPartyName: '',
          pageIndex: 1,
          pageSize: 20,
        })
      ).rejects.toThrow('失败');
    });
  });

  describe('fetchRuleAutoComplete', () => {
    it('POST autocompletesuggestforruleall', async () => {
      vi.mocked(defHttp.post).mockResolvedValue(
        wrapData([{ id: 1, ruleNo: 'CV001', name: '券A' }])
      );

      const list = await fetchRuleAutoComplete({
        fieldName: 'ruleNo',
        fieldValue: 'CV',
      });

      expect(defHttp.post).toHaveBeenCalledWith({
        url: '/api/mpv-coupon/Service/v2/autocompletesuggestforruleall',
        data: {
          fieldName: 'ruleNo',
          fieldValue: 'CV',
          maxSelectSize: 10,
        },
      });
      expect(list).toEqual([{ id: 1, ruleNo: 'CV001', name: '券A' }]);
    });
  });

  describe('exportPutInCouponList', () => {
    it('POST putinchannelexport 并返回内层 BizResult', async () => {
      vi.mocked(defHttp.post).mockResolvedValue({
        d: { bizCode: 1, msg: null, data: 'ok' },
      });

      const res = await exportPutInCouponList({
        ruleNo: 'CV001',
        ruleName: '',
        cardVoucherRuleID: '',
        type: 1,
        putInChannelID: '',
        thirdPartyName: '',
        pageIndex: 1,
        pageSize: 20,
      });

      expect(defHttp.post).toHaveBeenCalledWith({
        url: '/api/mpv-coupon/PutInCouponManage/v2/putinchannelexport',
        data: {
          pageIndex: 1,
          pageSize: 20,
          ruleNo: 'CV001',
          cardVoucherRuleID: undefined,
          type: 1,
          putInChannelID: undefined,
          thirdPartyName: undefined,
        },
      });
      expect(res).toEqual({ bizCode: 1, msg: null, data: 'ok' });
    });
  });
});
