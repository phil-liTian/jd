import { describe, expect, it } from 'vitest';
import { MP_SEND_STATE, calcLocalStoreCount, canShowMpSendDetail } from '../constants';

describe('mp-send constants', () => {
  it('仅在投放成功或失败状态展示发券详情', () => {
    expect(canShowMpSendDetail(MP_SEND_STATE.Success)).toBe(true);
    expect(canShowMpSendDetail(MP_SEND_STATE.PartSuccess)).toBe(true);
    expect(canShowMpSendDetail(MP_SEND_STATE.AllFail)).toBe(true);
    expect(canShowMpSendDetail(MP_SEND_STATE.ThirdMPFail)).toBe(true);
    expect(canShowMpSendDetail(MP_SEND_STATE.Ready)).toBe(false);
    expect(canShowMpSendDetail(MP_SEND_STATE.Queue)).toBe(false);
  });

  it('本次投放量按每人领取量×投放对象数计算', () => {
    expect(calcLocalStoreCount(3, 2)).toBe(6);
    expect(calcLocalStoreCount(1, 0)).toBe(0);
    expect(calcLocalStoreCount(undefined, 5)).toBe(0);
    expect(calcLocalStoreCount(4, null)).toBe(0);
  });
});
