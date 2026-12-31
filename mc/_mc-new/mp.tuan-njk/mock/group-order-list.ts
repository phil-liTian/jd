import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api/GroupApi/GetGroupOrderList',
    method: 'post',
    response: ({ body }) => {
      const { PageIndex = 1, PageSize = 10 } = body;
      
      // 模拟数据
      const mockData = [
        {
          ID: 1,
          GroupOrderId: 'PT000001',
          OpenGroupTime: '2024-03-20 10:30:00',
          FoundGroupSuccessTime: '2024-03-20 12:00:00',
          TuanId: 12345,
          GoodsName: '美味套餐A',
          NickName: '张三',
          Mobile: '138****8888',
          GroupPeopleNumber: 5,
          OfferedNumber: 5,
          HasMasterPriceDesc: '是',
          FoundGroupWayDesc: '系统自动成团',
          GroupStatusDesc: '拼单成功',
          MallId: 10296
        },
        {
          ID: 2,
          GroupOrderId: 'PT000002',
          OpenGroupTime: '2024-03-19 15:20:00',
          FoundGroupSuccessTime: '',
          TuanId: 12346,
          GoodsName: '特色料理B',
          NickName: '李四',
          Mobile: '139****9999',
          GroupPeopleNumber: 3,
          OfferedNumber: 2,
          HasMasterPriceDesc: '否',
          FoundGroupWayDesc: '主动参与',
          GroupStatusDesc: '待拼单',
          MallId: 10296
        },
        {
          ID: 3,
          GroupOrderId: 'PT000003',
          OpenGroupTime: '2024-03-18 09:15:00',
          FoundGroupSuccessTime: '',
          TuanId: 12347,
          GoodsName: '精选套餐C',
          NickName: '王五',
          Mobile: '137****7777',
          GroupPeopleNumber: 4,
          OfferedNumber: 1,
          HasMasterPriceDesc: '是',
          FoundGroupWayDesc: '系统自动成团',
          GroupStatusDesc: '拼单失败',
          MallId: 10296
        }
      ];

      const totalCount = mockData.length;
      const startIndex = (PageIndex - 1) * PageSize;
      const endIndex = startIndex + PageSize;
      const pageData = mockData.slice(startIndex, endIndex);

      return {
        code: 0,
        message: 'success',
        success: true,
        d: pageData,
        totalCount: totalCount,
        page: PageIndex,
        pageSize: PageSize
      };
    },
  },
  {
    url: '/a/tuan/Order/GroupOrderExport',
    method: 'post',
    response: ({ body }) => {
      return {
        code: 0,
        message: 'success',
        success: true,
        Code: 1,
        Message: '导出任务创建成功'
      };
    },
  },
] as MockMethod[];