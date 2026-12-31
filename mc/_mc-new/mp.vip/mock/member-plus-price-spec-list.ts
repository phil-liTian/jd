import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/MemberPlusPriceSpec/ListView',
    method: 'post',
    response: ({ body }) => {
      const { pageIndex = 1, pageSize = 10, mallID = 0 } = body;

      // 模拟数据
      const mockData = [
        {
          id: 1,
          cardLevelID: 1,
          cardLevelName: '黄金会员',
          priceSpecName: '月度会员',
          indateType: 1,
          validDate: 1,
          validDateType: 1,
          fixedDateBegin: null,
          fixedDateEnd: null,
          originalPrice: 99.00,
          isSaleOnClient: true,
          active_StartTime: '2024-01-01 00:00:00',
          active_EndTime: '2024-12-31 23:59:59',
          cashPrice: 79.00,
          event_StartTime: '2024-01-01 00:00:00',
          event_EndTime: '2024-01-31 23:59:59',
          saleCountLimit: 1,
          sumSaleLimit: 100,
          saleScopeLimits: [1, 2],
          rank: 10,
          tag: '热销',
          updateTime: '2024-01-15 14:30:00',
          updator: 'admin',
          status: 1,
          del: false
        },
        {
          id: 2,
          cardLevelID: 2,
          cardLevelName: '钻石会员',
          priceSpecName: '年度会员',
          indateType: 2,
          validDate: 12,
          validDateType: 2,
          fixedDateBegin: null,
          fixedDateEnd: null,
          originalPrice: 999.00,
          isSaleOnClient: true,
          active_StartTime: '2024-01-01 00:00:00',
          active_EndTime: '2024-12-31 23:59:59',
          cashPrice: 0,
          event_StartTime: null,
          event_EndTime: null,
          saleCountLimit: 0,
          sumSaleLimit: 0,
          saleScopeLimits: [],
          rank: 20,
          tag: '推荐',
          updateTime: '2024-01-10 10:20:00',
          updator: 'admin',
          status: 1,
          del: false
        },
        {
          id: 3,
          cardLevelID: 1,
          cardLevelName: '黄金会员',
          priceSpecName: '季度会员',
          indateType: 1,
          validDate: 3,
          validDateType: 4,
          fixedDateBegin: null,
          fixedDateEnd: null,
          originalPrice: 268.00,
          isSaleOnClient: false,
          active_StartTime: '2024-01-01 00:00:00',
          active_EndTime: '2024-06-30 23:59:59',
          cashPrice: 228.00,
          event_StartTime: '2024-02-01 00:00:00',
          event_EndTime: '2024-02-29 23:59:59',
          saleCountLimit: 2,
          sumSaleLimit: 50,
          saleScopeLimits: [1],
          rank: 15,
          tag: '特惠',
          updateTime: '2024-01-20 16:45:00',
          updator: 'admin',
          status: 0,
          del: false
        }
      ];

      // 分页处理
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = mockData.slice(startIndex, endIndex);

      // 权限数据
      const permissionList = [
        { Name: 'MemberPlusPriceSpecEdit' }
      ];

      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: pageData,
          totalCount: mockData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
          permissionList: permissionList
        }
      };
    }
  }
] as MockMethod[];