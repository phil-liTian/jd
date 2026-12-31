import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/vip/MemberPlusRedeemCodeDetail/ListView',
    method: 'post',
    response: ({ body }) => {
      const { pageIndex = 1, pageSize = 10, mallID = 0, redeemCodeID } = body;

      // 模拟数据
      const mockData = [
        {
          ID: 1,
          RedeemCodeID: 1001,
          RedeemCode: 'VIP202403260001',
          SkuID: 101,
          CardNo: 'VIP888888',
          Mobile: '13800138000',
          RedeemTime: '2024-03-26 10:30:00',
          ExpireTime: '2025-03-26 23:59:59',
          EnableTime: '2024-03-26 00:00:00',
          RedeemCodeStatus: 1,
          RedeemCodeStatusName: '已兑换'
        },
        {
          ID: 2,
          RedeemCodeID: 1001,
          RedeemCode: 'VIP202403260002',
          SkuID: 102,
          CardNo: 'VIP888889',
          Mobile: '13800138001',
          RedeemTime: '2024-03-25 14:20:00',
          ExpireTime: '2025-03-25 23:59:59',
          EnableTime: '2024-03-25 00:00:00',
          RedeemCodeStatus: 1,
          RedeemCodeStatusName: '已兑换'
        },
        {
          ID: 3,
          RedeemCodeID: 1002,
          RedeemCode: 'VIP202403260003',
          SkuID: 101,
          CardNo: null,
          Mobile: null,
          RedeemTime: null,
          ExpireTime: '2025-03-26 23:59:59',
          EnableTime: '2024-03-26 00:00:00',
          RedeemCodeStatus: 0,
          RedeemCodeStatusName: '未兑换'
        }
      ];

      // 模拟关联数据
      const redeemCodeList = [
        {
          ID: 1001,
          Title: '春季会员特惠活动',
          Releaser: '管理员'
        },
        {
          ID: 1002,
          Title: '新用户专享礼包',
          Releaser: '系统发放'
        }
      ];

      const priceSpecList = [
        {
          ID: 101,
          PriceSpecName: '月度会员',
          CardLevelID: 201,
          IndateType: 1,
          ValidDate: 30,
          FixedDateBegin: null,
          FixedDateEnd: null
        },
        {
          ID: 102,
          PriceSpecName: '年度会员',
          CardLevelID: 202,
          IndateType: 1,
          ValidDate: 365,
          FixedDateBegin: null,
          FixedDateEnd: null
        }
      ];

      const cardLevelList = [
        {
          ID: 201,
          CardLevelName: '黄金会员'
        },
        {
          ID: 202,
          CardLevelName: '钻石会员'
        }
      ];

      const validDateDesc = {
        1: '天',
        2: '月',
        3: '年'
      };

      // 分页处理
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = mockData.slice(startIndex, endIndex);

      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: pageData,
          totalCount: mockData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
          redeemCodeList,
          priceSpecList,
          cardLevelList,
          validDateDesc,
          pager: '<div class="pagination-container"><ul class="pagination"><li class="active"><span>1</span></li></ul></div>'
        }
      };
    }
  }
] as MockMethod[];