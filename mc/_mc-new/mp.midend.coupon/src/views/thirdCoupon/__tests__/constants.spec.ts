import { describe, expect, it } from 'vitest';
import { STATUS_OPTIONS, STATUS_LABEL, STATUS_TAG, USE_STATUS_TAG } from '../constants';

describe('thirdCoupon constants', () => {
  describe('STATUS_OPTIONS（后端 State 码：正常=3 / 删除=1）', () => {
    it('仅包含 正常 / 删除 两项', () => {
      expect(STATUS_OPTIONS).toHaveLength(2);
      const values = STATUS_OPTIONS.map(o => o.value).sort();
      expect(values).toEqual([1, 3]);
    });

    it('label 与 STATUS_LABEL 一致', () => {
      STATUS_OPTIONS.forEach(opt => {
        expect(opt.label).toBe(STATUS_LABEL[opt.value]);
      });
    });

    it('正常=3 / 删除=1 文案正确', () => {
      expect(STATUS_LABEL[3]).toBe('正常');
      expect(STATUS_LABEL[1]).toBe('删除');
    });
  });

  describe('STATUS_TAG', () => {
    it('正常=success / 删除=danger', () => {
      expect(STATUS_TAG[3]).toBe('success');
      expect(STATUS_TAG[1]).toBe('danger');
    });
  });

  describe('USE_STATUS_TAG（后端 UseCouponState 码：已使用=1 / 未使用=3）', () => {
    it('已使用=success / 未使用=info', () => {
      expect(USE_STATUS_TAG[1]).toBe('success');
      expect(USE_STATUS_TAG[3]).toBe('info');
    });
  });
});
