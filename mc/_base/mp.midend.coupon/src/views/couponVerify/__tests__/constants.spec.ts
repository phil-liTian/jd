import { describe, expect, it } from 'vitest';
import {
  CODE_SOURCE_OPTIONS,
  COUPON_STATE_MAP,
  COUPON_STATE_OPTIONS,
  CREATE_NODE_TYPE_MAP,
  CREATE_NODE_TYPE_OPTIONS,
  USE_STATE_MAP,
  USE_STATE_OPTIONS,
  VERIFY_BIZ_MAP,
  VERIFY_BIZ_OPTIONS,
  VOUCHER_TYPE_MAP,
  VOUCHER_TYPE_OPTIONS,
} from '../constants';

describe('coupon-verify/constants', () => {
  it('券类型选项与映射一致', () => {
    expect(VOUCHER_TYPE_OPTIONS).toHaveLength(6);
    VOUCHER_TYPE_OPTIONS.forEach(opt => {
      expect(VOUCHER_TYPE_MAP[opt.value]).toBe(opt.label);
    });
  });

  it('券状态筛选项仅含正常/冻结', () => {
    expect(COUPON_STATE_OPTIONS.map(o => o.value)).toEqual([3, 2]);
    expect(COUPON_STATE_MAP[3]!.label).toBe('正常');
    expect(COUPON_STATE_MAP[2]!.label).toBe('冻结');
  });

  it('使用状态筛选项与映射一致', () => {
    USE_STATE_OPTIONS.forEach(opt => {
      expect(USE_STATE_MAP[opt.value]!.label).toBe(opt.label);
    });
  });

  it('券码来源为 boolean 选项', () => {
    expect(CODE_SOURCE_OPTIONS).toEqual([
      { value: false, label: '内部券' },
      { value: true, label: '三方券' },
    ]);
  });

  it('组织节点类型映射完整', () => {
    expect(CREATE_NODE_TYPE_OPTIONS).toHaveLength(4);
    CREATE_NODE_TYPE_OPTIONS.forEach(opt => {
      expect(CREATE_NODE_TYPE_MAP[opt.value]).toBe(opt.label);
    });
  });

  it('核销业务选项可映射到中文', () => {
    expect(VERIFY_BIZ_OPTIONS.length).toBeGreaterThan(0);
    VERIFY_BIZ_OPTIONS.forEach(opt => {
      expect(VERIFY_BIZ_MAP[Number(opt.value)]).toBe(opt.label);
    });
  });
});
