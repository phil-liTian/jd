import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/PQR/PQRTCode/GetInterfaceData',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10, mallID, keyword } = body;
      
      // 模拟接口数据
      const mockData = [
        {
          id: 1,
          typeName: '每日抽奖',
          name: '五一欢乐抽奖活动',
          ticketTime: '2024-05-01 00:00:00 至 2024-05-07 23:59:59',
          displayTime: '2024-04-28 00:00:00 至 2024-05-07 23:59:59'
        },
        {
          id: 2,
          typeName: '节日抽奖',
          name: '端午节限时抽奖',
          ticketTime: '2024-06-10 00:00:00 至 2024-06-12 23:59:59',
          displayTime: '2024-06-08 00:00:00 至 2024-06-12 23:59:59'
        },
        {
          id: 3,
          typeName: '新人抽奖',
          name: '新用户注册有礼',
          ticketTime: '长期有效',
          displayTime: '长期有效'
        }
      ];
      
      return {
        m: 1,
        e: '',
        d: {
          list: mockData,
          pager: ''
        }
      };
    },
  },
] as MockMethod[];