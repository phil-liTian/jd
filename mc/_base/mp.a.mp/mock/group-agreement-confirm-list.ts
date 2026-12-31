import { MockMethod } from 'vite-plugin-mock';

export default [
  // 集团授权记录列表
  {
    url: '/api-mock/mp/GroupAgreement/GroupAgreementConfirmListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 20, mgroupID, userID } = body;

      const mockData = [
        {
          ID: 1001,
          UserID: 2001,
          UserAgreementID: 3001,
          AgreementVersionName: '集团用户协议Ver1.01',
          CreateTime: '2024-01-15 14:30:25',
          AgreementType: 2
        },
        {
          ID: 1002,
          UserID: 2002,
          UserAgreementID: 3002,
          AgreementVersionName: '集团用户协议Ver1.01',
          CreateTime: '2024-01-14 10:15:42',
          AgreementType: 1
        },
        {
          ID: 1003,
          UserID: 2003,
          UserAgreementID: 3003,
          AgreementVersionName: '集团用户协议Ver1.00',
          CreateTime: '2024-01-13 16:45:18',
          AgreementType: 2
        },
        {
          ID: 1004,
          UserID: 2004,
          UserAgreementID: 3004,
          AgreementVersionName: '集团用户协议Ver1.00',
          CreateTime: '2024-01-12 09:20:30',
          AgreementType: 1
        },
        {
          ID: 1005,
          UserID: 2005,
          UserAgreementID: 3005,
          AgreementVersionName: '集团用户协议Ver1.00',
          CreateTime: '2024-01-11 11:05:55',
          AgreementType: 2
        }
      ];

      // 根据userID过滤
      let filteredData = mockData;
      if (userID) {
        filteredData = mockData.filter(item => item.UserID.toString() === userID.toString());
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
  // 自定义协议确认详情
  {
    url: '/api-mock/mp/GroupAgreement/CustomAgreementConfirmDetail',
    method: 'post',
    response: ({ query, body }) => {
      const { userAgreementCID } = body;

      return {
        m: 1,
        e: '',
        d: {
          data: [
            {
              ID: 1,
              TipsCopywriting: '服务内容说明',
              IsForcedConfirmation: true,
              IsConfirmation: true
            },
            {
              ID: 2,
              TipsCopywriting: '用户信息保密条款',
              IsForcedConfirmation: true,
              IsConfirmation: true
            },
            {
              ID: 3,
              TipsCopywriting: '用户权利声明',
              IsForcedConfirmation: false,
              IsConfirmation: false
            },
            {
              ID: 4,
              TipsCopywriting: '用户义务条款',
              IsForcedConfirmation: true,
              IsConfirmation: true
            },
            {
              ID: 5,
              TipsCopywriting: '知识产权声明',
              IsForcedConfirmation: false,
              IsConfirmation: false
            }
          ]
        },
      };
    },
  },
] as MockMethod[];