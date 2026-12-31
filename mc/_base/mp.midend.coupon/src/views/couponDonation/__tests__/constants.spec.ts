import { describe, expect, it } from 'vitest';
import {
  DONATION_STATE_MAP,
  DONATION_STATE_OPTIONS,
  GROUP_HEADER_COLORS,
  SEND_NODE_TYPE_MAP,
  VOUCHER_TYPE_MAP,
} from '../constants';

describe('couponDonation constants', () => {
  it('maps donation state 1/2 to 待领取/已领取', () => {
    expect(DONATION_STATE_MAP[1]?.label).toBe('待领取');
    expect(DONATION_STATE_MAP[2]?.label).toBe('已领取');
    expect(DONATION_STATE_OPTIONS.map(o => o.value)).toEqual([1, 2]);
  });

  it('defines grouped table header colors for 券基础信息/发券信息/转赠信息', () => {
    expect(GROUP_HEADER_COLORS['券基础信息']).toBeDefined();
    expect(GROUP_HEADER_COLORS['发券信息']).toBeDefined();
    expect(GROUP_HEADER_COLORS['转赠信息']).toBeDefined();
  });

  it('maps voucher types consistent with coupon detail', () => {
    expect(VOUCHER_TYPE_MAP[1]).toBe('代金券');
    expect(VOUCHER_TYPE_MAP[7]).toBe('入场券');
  });

  it('maps send node types', () => {
    expect(SEND_NODE_TYPE_MAP[3]).toBe('项目');
  });
});
