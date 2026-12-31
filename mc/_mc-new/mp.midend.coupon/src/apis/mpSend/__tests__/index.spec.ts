import { beforeEach, describe, expect, it, vi } from 'vitest';
import { getMpSendRule, importMpSendRecipients, listMpSends } from '../index';

vi.mock('@/apis/index', () => ({
  defHttp: {
    post: vi.fn(),
  },
}));

import { defHttp } from '@/apis/index';

describe('apis/mpSend', () => {
  beforeEach(() => vi.clearAllMocks());

  it('请求任务分页接口并兼容 PascalCase 响应字段', async () => {
    vi.mocked(defHttp.post).mockResolvedValue({
      d: {
        bizCode: 1,
        msg: null,
        data: {
          Count: 1,
          List: [
            {
              ID: 9,
              Title: '补发券',
              SendNodeName: '上海项目',
              PutInState: 2,
              TargetCount: 20,
              CouponCount: 1,
              PutInTimeBegin: '2026-07-24 10:00:00',
              SuccessCount: 18,
              FailCount: 2,
            },
          ],
        },
      },
    });

    const result = await listMpSends({ pageIndex: 1, pageSize: 20, Title: '补发券' });

    expect(defHttp.post).toHaveBeenCalledWith({
      url: '/api/mpv-coupon/MPPutInCoupon/v2/GetMPPutInCouponRulePageList',
      data: { pageIndex: 1, pageSize: 20, Title: '补发券' },
    });
    expect(result).toEqual({
      total: 1,
      list: [
        expect.objectContaining({
          id: 9,
          title: '补发券',
          sendNodeName: '上海项目',
          targetCount: 20,
          successCount: 18,
        }),
      ],
    });
  });

  it('规则详情按文档映射 epMaxGet 与 orgVerifyList', async () => {
    vi.mocked(defHttp.post).mockResolvedValue({
      d: {
        bizCode: 1,
        msg: null,
        data: {
          title: '查看任务',
          desc: '备注',
          isUpdate: false,
          putInCouponInfoList: [
            {
              typeName: '代金券',
              ruleNo: 'CVR001',
              name: '测试券',
              epMaxGet: 3,
              storeCount: 100,
              storeOverCount: 50,
              putInStoreCount: 10,
              verification: 2,
              isPwdForVerify: false,
              picmid: 11,
              cvrid: 101,
              orgVerifyList: [
                {
                  nodeType: 3,
                  nodeId: 2,
                  parentId: 1,
                  nodeName: '上海项目',
                  selected: true,
                },
              ],
            },
          ],
        },
      },
    });

    const result = await getMpSendRule(1);

    expect(defHttp.post).toHaveBeenCalledWith({
      url: '/api/mpv-coupon/MPPutInCoupon/v2/GetMPPutInCouponRule',
      data: { MPPICRID: 1 },
    });
    expect(result).toEqual({
      title: '查看任务',
      desc: '备注',
      isUpdate: false,
      coupons: [
        {
          PICMID: 11,
          CVRID: 101,
          CVRName: '测试券',
          CVRRuleNo: 'CVR001',
          StoreCount: 100,
          EPMaxGet: 3,
          typeName: '代金券',
          storeOverCount: 50,
          putInStoreCount: 10,
          orgVerifyList: [
            {
              nodeType: 3,
              nodeId: 2,
              parentId: 1,
              nodeName: '上海项目',
              selected: true,
            },
          ],
        },
      ],
    });
  });

  it('导入投放对象时传递发券方作为 nodeid 并转换响应数据', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue({
        ok: true,
        json: async () => ({
          Code: 0,
          Message: '',
          Data: [{ userID: 1001, phoneNumber: '13800000000', cardNumber: 'CARD-001' }],
        }),
      })
    );

    const result = await importMpSendRecipients({
      title: '测试发券',
      nodeid: 2,
      mppicrID: 3,
      file: new File(['test'], 'recipients.xlsx'),
    });

    expect(fetch).toHaveBeenCalledWith(
      '/api/mpv-coupon/Import/ImportMPPutInCouponUserInfo?title=%E6%B5%8B%E8%AF%95%E5%8F%91%E5%88%B8&nodeid=2&mppicrID=3',
      { method: 'POST', body: expect.any(FormData) }
    );
    expect(result).toEqual([{ userID: 1001, phoneNumber: '13800000000', cardNumber: 'CARD-001' }]);
  });
});
