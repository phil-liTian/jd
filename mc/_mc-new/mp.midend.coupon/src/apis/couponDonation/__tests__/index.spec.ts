import { beforeEach, describe, expect, it, vi } from 'vitest';
import { listCouponDonations, exportCouponDonations } from '../index';

const postMock = vi.fn();

vi.mock('@/apis/index', () => ({
  defHttp: {
    post: (...args: unknown[]) => postMock(...args),
  },
}));

describe('couponDonation api', () => {
  beforeEach(() => {
    postMock.mockReset();
  });

  it('POST CouponDonation/V2/getList with PascalCase body and maps response', async () => {
    postMock.mockResolvedValue({
      d: {
        bizCode: 1,
        msg: null,
        data: {
          total: 1,
          list: [
            {
              ID: 1,
              CVRNo: 'QM001',
              CVIName: '测试券',
              VCode: 'CODE001',
              Type: 1,
              TypeDesc: '代金券',
              DonationState: 2,
              DonationStateDesc: '已领取',
              BestowUserID: 100,
              BestowMobile: '13900000001',
              AcceptUserID: 200,
              AcceptMobile: '13900010001',
              CreateTime: '2026-04-09T09:20:11',
              AcceptTime: '2026-04-09T09:24:38',
              IssueTime: '2026-04-09T08:55:40',
              SendNodeType: 3,
              SendNodeTypeDesc: '项目',
              SendNodeName: '上海静安项目',
              SendBusinessDesc: '活动',
              ThirdPartyChannelID1: 'ISS-1001',
            },
          ],
        },
      },
    });

    const res = await listCouponDonations({
      pageIndex: 1,
      pageSize: 20,
      cvrNo: 'QM001',
      bestowMobile: '139',
    });

    expect(postMock).toHaveBeenCalledWith({
      url: '/api/mpv-coupon/CouponDonation/V2/getList',
      data: {
        PageIndex: 1,
        PageSize: 20,
        CVRNo: 'QM001',
        BestowMobile: '139',
      },
    });
    expect(res.total).toBe(1);
    expect(res.list[0]).toMatchObject({
      id: 1,
      cvrNo: 'QM001',
      cviName: '测试券',
      vCode: 'CODE001',
      donationStateDesc: '已领取',
      sendBusinessDesc: '活动',
    });
  });

  it('POST CouponDonation/V2/RequestExport returns BizResult', async () => {
    postMock.mockResolvedValue({
      d: { bizCode: 1, msg: null, data: 'task-123' },
    });

    const res = await exportCouponDonations({ pageIndex: 1, pageSize: 20, cviName: '券' });

    expect(postMock).toHaveBeenCalledWith({
      url: '/api/mpv-coupon/CouponDonation/V2/RequestExport',
      data: { PageIndex: 1, PageSize: 20, CVIName: '券' },
    });
    expect(res.bizCode).toBe(1);
  });

  it('throws when bizCode !== 1', async () => {
    postMock.mockResolvedValue({
      d: { bizCode: 0, msg: '查询失败', data: null },
    });

    await expect(listCouponDonations({ pageIndex: 1, pageSize: 20 })).rejects.toThrow('查询失败');
  });
});
