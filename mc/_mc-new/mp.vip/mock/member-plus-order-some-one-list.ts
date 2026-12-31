import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/vip/MemberPlusOrder/SomeOneListView',
    method: 'post',
    response: () => {
      // 返回标准格式数据
      var mockData = {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: [
            {
              OrderNo: 'ORD20240329001',
              CardLevelID: 1,
              CardLevelName: '白银会员',
              OperateType: 1,
              OperateTypeDesc: '新购',
              SkuID: 'SKU001',
              ValidDate: {
                Year: 1,
                Quarter: 0,
                Month: 0,
                Day: 0
              },
              TimePer: '1年',
              MarketPrice: 99.00,
              BuyTheWayType: 1,
              BuyWayDesc: '微信支付',
              TotalPrice: 99.00,
              EnableTime: '2024-03-01 10:00:00',
              ExpireTime: '2025-03-01 10:00:00',
              CreateTime: '2024-03-01 09:30:00',
              OrderStatus: 1,
              OrderStatusDesc: '已完成'
            },
            {
              OrderNo: 'ORD20240215002',
              CardLevelID: 2,
              CardLevelName: '黄金会员',
              OperateType: 1,
              OperateTypeDesc: '新购',
              SkuID: 'SKU002',
              ValidDate: {
                Year: 0,
                Quarter: 1,
                Month: 3,
                Day: 0
              },
              TimePer: '1个季度3个月',
              MarketPrice: 199.00,
              BuyTheWayType: 2,
              BuyWayDesc: '支付宝',
              TotalPrice: 199.00,
              EnableTime: '2024-02-15 14:00:00',
              ExpireTime: '2025-05-15 14:00:00',
              CreateTime: '2024-02-15 13:45:00',
              OrderStatus: 1,
              OrderStatusDesc: '已完成'
            }
          ],
          totalCount: 2,
          page: 1,
          pageSize: 10
        }
      };
      
      return mockData;
    },
  },
] as MockMethod[];