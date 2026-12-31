import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Agreement/UserAgreementEditInit',
    method: 'get',
    response: ({ query, body }) => {
      const { mallID, id } = query;
      
      // 模拟用户协议编辑数据 - 字段大小写与MVC保持一致
      const isNew = id === '0';
      
      return {
        m: 1,
        e: '',
        d: {
          MallID: parseInt(mallID),
          GroupID: 1001,
          ID: isNew ? 0 : parseInt(id),
          UserAgreement: isNew ? {
            ID: 0,
            MallID: parseInt(mallID),
            AgreementVersionName: '',
            AgreementName: '',
            AgreementContent: '',
            PrivacyAgreementName: '',
            PrivacyAgreementContent: '',
            AgreementDiyContent: '',
            IsEnable: false,
            AgreementShowType: 0,
            IsForcedConfirmation: false,
            IsDefultChecked: true,
            IsPrivacy: false,
            PrivacyTipsContent: '亲爱的用户，感谢您的信任与使用，我们将按相关法律法规的要求，尽力保护您的个人信息安全可控。请您在点击同意之前仔细阅读并充分理解以下相关协议以及个人信息处理规则。',
            CreateTime: '',
            UpdateTime: ''
          } : {
            ID: parseInt(id),
            MallID: parseInt(mallID),
            AgreementVersionName: '用户协议Ver1.02',
            AgreementName: '项目用户协议更新版',
            AgreementContent: '欢迎使用本项目服务，请仔细阅读以下用户协议内容。本协议是用户与项目之间关于使用项目服务的法律协议...',
            PrivacyAgreementName: '用户隐私政策',
            PrivacyAgreementContent: '我们非常重视您的隐私保护，请阅读隐私政策。我们会按照相关法律法规的要求保护您的个人信息...',
            AgreementDiyContent: '',
            IsEnable: true,
            AgreementShowType: 0,
            IsForcedConfirmation: false,
            IsDefultChecked: true,
            IsPrivacy: true,
            PrivacyTipsContent: '亲爱的用户，感谢您的信任与使用，我们将按相关法律法规的要求，尽力保护您的个人信息安全可控。请您在点击同意之前仔细阅读并充分理解以下相关协议以及个人信息处理规则。',
            CreateTime: '2024-01-01 10:00:00',
            UpdateTime: '2024-01-20 16:30:25'
          },
          IsHas: true,
          IsHasAgreementConfirmList: true,
          CustomAgreementList: isNew ? [] : [
            {
              ID: 1,
              AgreementName: '隐私政策',
              TipsCopywritingPrefix: '我已阅读并同意《隐私政策》',
              IsForcedConfirmation: true,
              Weight: 100,
              Creator: 'admin',
              CreateTime: '2024-01-15 14:30:25'
            },
            {
              ID: 2,
              AgreementName: '服务条款',
              TipsCopywritingPrefix: '我已阅读并同意《服务条款》',
              IsForcedConfirmation: false,
              Weight: 90,
              Creator: 'admin',
              CreateTime: '2024-01-16 09:15:42'
            }
          ],
          HandleUser: 'admin'
        },
      };
    },
  },
] as MockMethod[];