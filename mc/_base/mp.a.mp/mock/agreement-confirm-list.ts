import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Agreement/AgreementConfirmListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10, mallID, userID, userAgreementID } = body;
      
      // 模拟数据 - 字段大小写与MVC保持一致
      const mockData = [
        {
          ID: 1,
          UserID: 10001,
          UserAgreementID: 2024001,
          AgreementVersionName: '用户协议Ver1.01',
          AgreementType: 2,
          CreateTime: '2024-01-15 14:30:25'
        },
        {
          ID: 2,
          UserID: 10002,
          UserAgreementID: 2024001,
          AgreementVersionName: '用户协议Ver1.01',
          AgreementType: 1,
          CreateTime: '2024-01-16 09:15:42'
        },
        {
          ID: 3,
          UserID: 10003,
          UserAgreementID: 2024002,
          AgreementVersionName: '用户协议Ver1.02',
          AgreementType: 2,
          CreateTime: '2024-01-17 16:45:18'
        },
        {
          ID: 4,
          UserID: 10004,
          UserAgreementID: 2024002,
          AgreementVersionName: '用户协议Ver1.02',
          AgreementType: 1,
          CreateTime: '2024-01-18 11:20:33'
        },
        {
          ID: 5,
          UserID: 10005,
          UserAgreementID: 2024003,
          AgreementVersionName: '用户协议Ver1.03',
          AgreementType: 2,
          CreateTime: '2024-01-19 13:55:47'
        }
      ];
      
      // 根据搜索条件过滤数据
      let filteredData = mockData;
      if (userID) {
        filteredData = filteredData.filter(item => item.UserID.toString().includes(userID));
      }
      if (userAgreementID) {
        filteredData = filteredData.filter(item => item.UserAgreementID.toString().includes(userAgreementID));
      }
      
      // 分页处理
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = filteredData.slice(startIndex, endIndex);
      
      return {
        m: 1,
        e: '',
        d: {
          data: pageData,
          totalCount: filteredData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
        },
      };
    },
  },
] as MockMethod[];