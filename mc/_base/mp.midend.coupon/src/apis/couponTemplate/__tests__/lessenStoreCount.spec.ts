import { beforeEach, describe, expect, it, vi } from 'vitest';

vi.mock('@/apis/index', () => ({
  defHttp: { post: vi.fn() },
}));

import { defHttp } from '@/apis/index';
import { lessenThirdVCodeStoreCount } from '../index';

describe('lessenThirdVCodeStoreCount', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('POST CardVoucher/V2/lessenstorecount with ruleNo and count', async () => {
    vi.mocked(defHttp.post).mockResolvedValue({
      d: { bizCode: 1, msg: null, data: 5 },
    });

    const result = await lessenThirdVCodeStoreCount({ ruleNo: 'R001', count: 3 });

    expect(defHttp.post).toHaveBeenCalledWith({
      url: '/api/mpv-coupon/CardVoucher/V2/lessenstorecount',
      data: { ruleNo: 'R001', count: 3 },
    });
    expect(result).toBe(5);
  });

  it('bizCode !== 1 throws with msg', async () => {
    vi.mocked(defHttp.post).mockResolvedValue({
      d: { bizCode: 0, msg: '搴撳瓨涓嶈冻', data: null },
    });
    await expect(lessenThirdVCodeStoreCount({ ruleNo: 'R001', count: 99 })).rejects.toThrow(
      '搴撳瓨涓嶈冻'
    );
  });
});
