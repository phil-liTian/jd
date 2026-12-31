import { MockMethod } from 'vite-plugin-mock';

export default [
  // 集团隐私授权记录列表
  {
    url: '/api-mock/mp/GroupAgreement/GroupPrivacyAgreementAuthListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 20, mgroupID, userID, userAgreementID, lightUserID, authTimeStart, authTimeEnd, authDataSource } = body;

      const mockData = [
        {
          ID: 2001,
          GroupID: parseInt(mgroupID) || 1001,
          UserID: 3001,
          UserName: '张三',
          LightUserID: 'LIGHT001',
          CreateTime: '2024-01-15 14:30:25',
          DataSource: 1,
          DataSourceDesc: 'APP',
          UserAgreementID: 'Ver1.01',
          AgreementVersionName: '集团用户协议Ver1.01'
        },
        {
          ID: 2002,
          GroupID: parseInt(mgroupID) || 1001,
          UserID: 3002,
          UserName: '李四',
          LightUserID: 'LIGHT002',
          CreateTime: '2024-01-14 10:15:42',
          DataSource: 2,
          DataSourceDesc: '小程序',
          UserAgreementID: 'Ver1.01',
          AgreementVersionName: '集团用户协议Ver1.01'
        },
        {
          ID: 2003,
          GroupID: parseInt(mgroupID) || 1001,
          UserID: 3003,
          UserName: '王五',
          LightUserID: 'LIGHT003',
          CreateTime: '2024-01-13 16:45:18',
          DataSource: 3,
          DataSourceDesc: 'H5',
          UserAgreementID: 'Ver1.00',
          AgreementVersionName: '集团用户协议Ver1.00'
        },
        {
          ID: 2004,
          GroupID: parseInt(mgroupID) || 1001,
          UserID: 3004,
          UserName: '赵六',
          LightUserID: 'LIGHT004',
          CreateTime: '2024-01-12 09:20:30',
          DataSource: 1,
          DataSourceDesc: 'APP',
          UserAgreementID: 'Ver1.00',
          AgreementVersionName: '集团用户协议Ver1.00'
        },
        {
          ID: 2005,
          GroupID: parseInt(mgroupID) || 1001,
          UserID: 3005,
          UserName: '孙七',
          LightUserID: 'LIGHT005',
          CreateTime: '2024-01-11 11:05:55',
          DataSource: 2,
          DataSourceDesc: '小程序',
          UserAgreementID: 'Ver1.00',
          AgreementVersionName: '集团用户协议Ver1.00'
        }
      ];

      // 根据搜索条件过滤
      let filteredData = mockData;
      if (userID) {
        filteredData = filteredData.filter(item => item.UserID.toString() === userID.toString());
      }
      if (userAgreementID) {
        filteredData = filteredData.filter(item => item.UserAgreementID.includes(userAgreementID) || item.AgreementVersionName.includes(userAgreementID));
      }
      if (lightUserID) {
        filteredData = filteredData.filter(item => item.LightUserID.includes(lightUserID));
      }
      if (authDataSource) {
        filteredData = filteredData.filter(item => item.DataSource.toString() === authDataSource.toString());
      }
      if (authTimeStart && authTimeEnd) {
        filteredData = filteredData.filter(item => {
          const authTime = new Date(item.CreateTime);
          const startTime = new Date(authTimeStart);
          const endTime = new Date(authTimeEnd);
          return authTime >= startTime && authTime <= endTime;
        });
      }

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