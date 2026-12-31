import { describe, expect, it } from 'vitest';
import { formatRuleOptionLabel, VOUCHER_TYPE_OPTIONS } from '../constants';

describe('putInCoupon/constants', () => {
  it('formatRuleOptionLabel 拼出 ruleNo[name]', () => {
    expect(formatRuleOptionLabel('CV001', '代金券')).toBe('CV001[代金券]');
  });

  it('券类型选项与映射一致', () => {
    expect(VOUCHER_TYPE_OPTIONS.length).toBeGreaterThan(0);
    VOUCHER_TYPE_OPTIONS.forEach(opt => {
      expect(opt.label).toBeTruthy();
      expect(typeof opt.value).toBe('number');
    });
  });
});
