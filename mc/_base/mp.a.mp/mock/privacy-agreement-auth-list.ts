import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Agreement/PrivacyAgreementAuthListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10, mallID, userID, lightUserID, userAgreementID, dataSource } = body;
      
      // 模拟数据 - 字段大小写与MVC保持一致
      const mockData = [
        {
          ID: 1,
          LightUserID: 20001,
          UserID: 10001,
          UserAgreementID: 2024001,
          AgreementVersionName: '用户协议Ver1.01',
          DataSource: 1,
          DataSourceName: '微信小程序',
          CreateTime: '2024-01-15 14:30:25'
        },
        {
          ID: 2,
          LightUserID: 20002,
          UserID: 10002,
          UserAgreementID: 2024001,
          AgreementVersionName: '用户协议Ver1.01',
          DataSource: 2,
          DataSourceName: '支付宝小程序',
          CreateTime: '2024-01-16 09:15:42'
        },
        {
          ID: 3,
          LightUserID: 20003,
          UserID: 10003,
          UserAgreementID: 2024002,
          AgreementVersionName: '用户协议Ver1.02',
          DataSource: 3,
          DataSourceName: 'H5页面',
          CreateTime: '2024-01-17 16:45:18'
        },
        {
          ID: 4,
          LightUserID: 20004,
          UserID: 10004,
          UserAgreementID: 2024002,
          AgreementVersionName: '用户协议Ver1.02',
          DataSource: 1,
          DataSourceName: '微信小程序',
          CreateTime: '2024-01-18 11:20:33'
        },
        {
          ID: 5,
          LightUserID: 20005,
          UserID: 10005,
          UserAgreementID: 2024003,
          AgreementVersionName: '用户协议Ver1.03',
          DataSource: 4,
          DataSourceName: 'APP',
          CreateTime: '2024-01-19 13:55:47'
        }
      ];
      
      // 根据搜索条件过滤数据
      let filteredData = mockData;
      if (userID) {
        filteredData = filteredData.filter(item => item.UserID.toString().includes(userID));
      }
      if (lightUserID) {
        filteredData = filteredData.filter(item => item.LightUserID.toString().includes(lightUserID));
      }
      if (userAgreementID) {
        filteredData = filteredData.filter(item => item.UserAgreementID.toString().includes(userAgreementID));
      }
      if (dataSource) {
        filteredData = filteredData.filter(item => item.DataSource === parseInt(dataSource));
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
  {
    url: '/api-mock/mp/Agreement/GetAgreementAuthSourceDict',
    method: 'post',
    response: ({ query, body }) => {
      // 授权多端环境字典数据
      const authSourceDict = [
        { Value: 1, Name: '微信小程序' },
        { Value: 2, Name: '支付宝小程序' },
        { Value: 3, Name: 'H5页面' },
        { Value: 4, Name: 'APP' },
        { Value: 5, Name: '百度小程序' }
      ];
      
      return {
        m: 1,
        e: '',
        d: {
          data: authSourceDict
        },
      };
    },
  },
] as MockMethod[];