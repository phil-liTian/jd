import { describe, expect, it } from 'vitest';
import {
  CODE_SOURCE_MAP,
  CODE_SOURCE_OPTIONS,
  COUPON_STATUS_MAP,
  COUPON_STATUS_OPTIONS,
  COUPON_TYPE_MAP,
  COUPON_TYPE_OPTIONS,
  USE_STATUS_MAP,
  USE_STATUS_OPTIONS,
  VERIFY_BUSINESS_OPTIONS,
} from '../constants';

describe('constants', () => {
  describe('CODE_SOURCE_MAP', () => {
    it('内部券映射正确', () => {
      expect(CODE_SOURCE_MAP.internal).toBe('内部券');
    });

    it('三方券映射正确', () => {
      expect(CODE_SOURCE_MAP.thirdParty).toBe('三方券');
    });
  });

  describe('COUPON_TYPE_MAP', () => {
    it('代金券映射正确', () => {
      expect(COUPON_TYPE_MAP.cash).toBe('代金券');
    });

    it('折扣券映射正确', () => {
      expect(COUPON_TYPE_MAP.discount).toBe('折扣券');
    });

    it('停车券映射正确', () => {
      expect(COUPON_TYPE_MAP.parking).toBe('停车券');
    });

    it('兑换券映射正确', () => {
      expect(COUPON_TYPE_MAP.exchange).toBe('兑换券');
    });

    it('入场券映射正确', () => {
      expect(COUPON_TYPE_MAP.entrance).toBe('入场券');
    });
  });

  describe('COUPON_STATUS_MAP', () => {
    it('正常状态映射正确', () => {
      expect(COUPON_STATUS_MAP.normal).toEqual({ label: '正常', tagType: 'success' });
    });

    it('失效状态映射正确', () => {
      expect(COUPON_STATUS_MAP.invalid).toEqual({ label: '失效', tagType: 'info' });
    });

    it('冻结状态映射正确', () => {
      expect(COUPON_STATUS_MAP.frozen).toEqual({ label: '冻结', tagType: 'warning' });
    });
  });

  describe('USE_STATUS_MAP', () => {
    it('未使用状态映射正确', () => {
      expect(USE_STATUS_MAP.unused).toEqual({ label: '未使用', tagType: 'info' });
    });

    it('已使用状态映射正确', () => {
      expect(USE_STATUS_MAP.used).toEqual({ label: '已使用', tagType: 'success' });
    });

    it('已过期状态映射正确', () => {
      expect(USE_STATUS_MAP.expired).toEqual({ label: '已过期', tagType: 'warning' });
    });
  });

  describe('COUPON_TYPE_OPTIONS', () => {
    it('包含全部 5 种券类型', () => {
      expect(COUPON_TYPE_OPTIONS).toHaveLength(5);
    });

    it('每个选项均有 value 和 label', () => {
      COUPON_TYPE_OPTIONS.forEach(opt => {
        expect(opt).toHaveProperty('value');
        expect(opt).toHaveProperty('label');
      });
    });

    it('label 与 COUPON_TYPE_MAP 一致', () => {
      COUPON_TYPE_OPTIONS.forEach(opt => {
        expect(opt.label).toBe(COUPON_TYPE_MAP[opt.value]);
      });
    });
  });

  describe('COUPON_STATUS_OPTIONS', () => {
    it('包含全部 3 种券状态', () => {
      expect(COUPON_STATUS_OPTIONS).toHaveLength(3);
    });

    it('label 与 COUPON_STATUS_MAP 一致', () => {
      COUPON_STATUS_OPTIONS.forEach(opt => {
        expect(opt.label).toBe(COUPON_STATUS_MAP[opt.value].label);
      });
    });
  });

  describe('USE_STATUS_OPTIONS', () => {
    it('包含全部 3 种使用状态', () => {
      expect(USE_STATUS_OPTIONS).toHaveLength(3);
    });

    it('label 与 USE_STATUS_MAP 一致', () => {
      USE_STATUS_OPTIONS.forEach(opt => {
        expect(opt.label).toBe(USE_STATUS_MAP[opt.value].label);
      });
    });
  });

  describe('CODE_SOURCE_OPTIONS', () => {
    it('包含全部 2 种券码来源', () => {
      expect(CODE_SOURCE_OPTIONS).toHaveLength(2);
    });

    it('label 与 CODE_SOURCE_MAP 一致', () => {
      CODE_SOURCE_OPTIONS.forEach(opt => {
        expect(opt.label).toBe(CODE_SOURCE_MAP[opt.value]);
      });
    });
  });

  describe('VERIFY_BUSINESS_OPTIONS', () => {
    it('包含 5 种核销业务选项', () => {
      expect(VERIFY_BUSINESS_OPTIONS).toHaveLength(5);
    });

    it('每个选项均有 value 和 label', () => {
      VERIFY_BUSINESS_OPTIONS.forEach(opt => {
        expect(opt).toHaveProperty('value');
        expect(opt).toHaveProperty('label');
      });
    });

    it('包含停车减免核销选项', () => {
      expect(VERIFY_BUSINESS_OPTIONS.some(opt => opt.value === '停车减免核销')).toBe(true);
    });
  });
});
