import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Agreement/UserAgreementListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10, mallID } = body;
      
      // 模拟用户协议列表数据 - 字段大小写与MVC保持一致
      const mockData = [
        {
          ID: 2024001,
          MallID: parseInt(mallID),
          AgreementVersionName: '用户协议Ver1.01',
          AgreementName: '项目用户协议',
          AgreementContent: '欢迎使用本项目服务，请仔细阅读以下用户协议内容...',
          PrivacyAgreementName: '用户隐私政策',
          PrivacyAgreementContent: '我们非常重视您的隐私保护，请阅读隐私政策...',
          IsEnable: true,
          AgreementShowType: 0,
          IsForcedConfirmation: false,
          IsDefultChecked: true,
          IsPrivacy: true,
          PrivacyTipsContent: '亲爱的用户，感谢您的信任与使用...',
          Updator: 'admin',
          UpdateTime: '2024-01-15 14:30:25'
        },
        {
          ID: 2024002,
          MallID: parseInt(mallID),
          AgreementVersionName: '用户协议Ver1.02',
          AgreementName: '项目用户协议更新版',
          AgreementContent: '欢迎使用本项目服务，请仔细阅读以下用户协议内容。本协议是用户与项目之间关于使用项目服务的法律协议...',
          PrivacyAgreementName: '用户隐私政策',
          PrivacyAgreementContent: '我们非常重视您的隐私保护，请阅读隐私政策。我们会按照相关法律法规的要求保护您的个人信息...',
          IsEnable: false,
          AgreementShowType: 1,
          IsForcedConfirmation: true,
          IsDefultChecked: false,
          IsPrivacy: true,
          PrivacyTipsContent: '亲爱的用户，感谢您的信任与使用，我们将按相关法律法规的要求，尽力保护您的个人信息安全可控...',
          Updator: 'zhangsan',
          UpdateTime: '2024-01-10 09:15:42'
        },
        {
          ID: 2024003,
          MallID: parseInt(mallID),
          AgreementVersionName: '用户协议Ver1.03',
          AgreementName: '项目用户协议最新版',
          AgreementContent: '欢迎使用本项目服务，请仔细阅读以下用户协议内容。本协议是用户与项目之间关于使用项目服务的法律协议...',
          PrivacyAgreementName: '用户隐私政策',
          PrivacyAgreementContent: '我们非常重视您的隐私保护，请阅读隐私政策。我们会按照相关法律法规的要求保护您的个人信息...',
          IsEnable: false,
          AgreementShowType: 2,
          IsForcedConfirmation: false,
          IsDefultChecked: true,
          IsPrivacy: false,
          PrivacyTipsContent: '',
          Updator: '',
          UpdateTime: '2024-01-05 16:45:18'
        }
      ];
      
      // 分页处理
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = mockData.slice(startIndex, endIndex);
      
      return {
        m: 1,
        e: '',
        d: {
          data: pageData,
          totalCount: mockData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
        },
      };
    },
  },
] as MockMethod[];