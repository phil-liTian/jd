import { MockMethod } from 'vite-plugin-mock';

export default [
  // 集团隐私授权记录列表
  {
    url: '/api-mock/mp/GroupAgreement/GroupPrivacyAgreementAuthListView',
    method: 'get',
    response: ({ query }) => {
      const params = query as Record<string, string>;
      const pageIndex = Number(params.pageIndex || 1);
      const pageSize = Number(params.pageSize || 20);
      const { mgroupId, userId, userAgreementId, lightUserId, authTimeStart, authTimeEnd, authDataSource } = params;

      const mockData = [
        {
          id: 2005,
          groupId: Number(mgroupId) || 1001,
          userId: 3005,
          userAgreementId: 1,
          agreementVersionName: '集团用户协议Ver1.01',
          lightUserId: 'LIGHT005',
          dataSource: 11,
          dataSourceDesc: '微信小程序',
          createTime: '2024-01-15 14:30:25'
        },
        {
          id: 2004,
          groupId: Number(mgroupId) || 1001,
          userId: 3004,
          userAgreementId: 1,
          agreementVersionName: '集团用户协议Ver1.01',
          lightUserId: 'LIGHT004',
          dataSource: 2,
          dataSourceDesc: '苹果',
          createTime: '2024-01-14 10:15:42'
        },
        {
          id: 2003,
          groupId: Number(mgroupId) || 1001,
          userId: 3003,
          userAgreementId: 2,
          agreementVersionName: '集团用户协议Ver1.00',
          lightUserId: 'LIGHT003',
          dataSource: 3,
          dataSourceDesc: '网站',
          createTime: '2024-01-13 16:45:18'
        },
        {
          id: 2002,
          groupId: Number(mgroupId) || 1001,
          userId: 3002,
          userAgreementId: 2,
          agreementVersionName: '集团用户协议Ver1.00',
          lightUserId: 'LIGHT002',
          dataSource: 5,
          dataSourceDesc: '微信接口',
          createTime: '2024-01-12 09:20:30'
        },
        {
          id: 2001,
          groupId: Number(mgroupId) || 1001,
          userId: 3001,
          userAgreementId: 2,
          agreementVersionName: '集团用户协议Ver1.00',
          lightUserId: 'LIGHT001',
          dataSource: 1,
          dataSourceDesc: '安卓',
          createTime: '2024-01-11 11:05:55'
        }
      ];

      // 根据搜索条件过滤
      let filteredData = mockData;
      if (userId) {
        filteredData = filteredData.filter(item => item.userId.toString() === userId.toString());
      }
      if (userAgreementId) {
        filteredData = filteredData.filter(item => item.userAgreementId.toString() === userAgreementId.toString());
      }
      if (lightUserId) {
        filteredData = filteredData.filter(item => item.lightUserId === lightUserId);
      }
      if (authDataSource) {
        filteredData = filteredData.filter(item => item.dataSource.toString() === authDataSource.toString());
      }
      if (authTimeStart && authTimeEnd) {
        const startTime = new Date(authTimeStart.replace(/-/g, '/'));
        const endTime = new Date(authTimeEnd.replace(/-/g, '/'));
        endTime.setHours(23, 59, 59, 999);
        filteredData = filteredData.filter(item => {
          const authTime = new Date(item.createTime.replace(/-/g, '/'));
          return authTime >= startTime && authTime <= endTime;
        });
      }

      // 与后端仓储保持一致：按 ID 倒序
      filteredData = filteredData.slice().sort((a, b) => b.id - a.id);

      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = filteredData.slice(startIndex, endIndex);

      return {
        m: 1,
        e: '',
        d: {
          data: pageData,
          totalCount: filteredData.length,
          pageIndex,
          pageSize
        },
      };
    },
  },
] as MockMethod[];
