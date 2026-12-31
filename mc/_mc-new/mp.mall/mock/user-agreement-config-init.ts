import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Agreement/UserAgreementConfigInit',
    method: 'get',
    response: ({ query, body }) => {
      const { mallID } = body;
      
      // 模拟用户协议配置数据 - 字段大小写与MVC保持一致
      return {
        m: 1,
        e: '',
        d: {
          MallID: parseInt(mallID),
          GroupID: 1001,
          UserAgreementConfig: {
            ID: 1,
            MallID: parseInt(mallID),
            IsOpenUserAgreement: true,
            IsUseGroupUserAgreement: false,
            CreateTime: '2024-01-01 10:00:00',
            UpdateTime: '2024-01-15 14:30:25'
          },
          CurUserAgreement: {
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
            CreateTime: '2024-01-01 10:00:00',
            UpdateTime: '2024-01-15 14:30:25'
          },
          IsHas: true,
          IsHasAgreementConfirmList: true,
          IsHasPrivacyAuthList: true,
          SiteDomain_MP: 'https://mp-t.mallcoo.cn'
        },
      };
    },
  },
] as MockMethod[];