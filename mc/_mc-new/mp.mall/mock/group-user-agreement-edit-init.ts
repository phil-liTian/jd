import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/GroupAgreement/GroupUserAgreementEditInit',
    method: 'post',
    response: ({ body }) => {
      const { id, isCopy } = body;
      const isNew = !id || id === '0';

      return {
        m: 1,
        e: '',
        d: {
          MgroupID: parseInt(mgroupID) || 1001,
          UserAgreement: {
            ID: 0,
            GroupID: parseInt(mgroupID) || 1001,
            AgreementVersionName: '',
            AgreementName: '',
            AgreementContent: '',
            PrivacyAgreementName: '',
            PrivacyAgreementContent: '',
            PrivacyTipsContent: '亲爱的用户，感谢您的信任与使用，我们将按相关法律法规的要求，尽力保护您的个人信息安全可控。请您在点击同意之前仔细阅读并充分理解以下相关协议以及个人信息处理规则。',
            AgreementShowType: 0,
            IsForcedConfirmation: false,
            IsDefultChecked: false,
            IsPrivacy: false
          },
          CustomAgreementList: [
            {
              ID: 1,
              GroupID: parseInt(mgroupID) || 1001,
              AgreementVersionID: '集团用户协议Ver1.01',
              AgreementName: '集团用户协议',
              AgreementContent: '项目所提供的各项服务的所有权和运作权均归上海艾逛信息技术有限公司所有。',
              TipsCopywritingPrefix: '我已阅读并同意',
              IsAgreementContent: true,
              IsForcedConfirmation: false,
              IsDefultChecked: false,
              IsPrivacy: false,
              Weight: 100,
              Creator: 'admin',
              CreateTime: '2024-01-15 14:30:25'
            },
            {
              ID: 2,
              GroupID: parseInt(mgroupID) || 1001,
              AgreementVersionID: '集团用户协议Ver1.00',
              AgreementName: '集团用户协议旧版',
              AgreementContent: '项目所提供的各项服务的所有权和运作权均归上海艾逛信息技术有限公司所有。',
              TipsCopywritingPrefix: '我已阅读并同意',
              IsAgreementContent: true,
              IsForcedConfirmation: true,
              IsDefultChecked: true,
              IsPrivacy: false,
              Weight: 90,
              Creator: 'zhangsan',
              CreateTime: '2024-01-10 09:15:42'
            },
            {
              ID: 3,
              GroupID: parseInt(mgroupID) || 1001,
              AgreementVersionID: '集团用户协议Ver0.99',
              AgreementName: '集团用户协议更旧版',
              AgreementContent: '项目所提供的各项服务的所有权和运作权均归上海艾逛信息技术有限公司所有。',
              TipsCopywritingPrefix: '我已阅读并同意',
              IsAgreementContent: false,
              IsForcedConfirmation: false,
              IsDefultChecked: false,
              IsPrivacy: true,
              Weight: 80,
              Creator: 'lisi',
              CreateTime: '2024-01-05 16:45:18'
            }
          ],
          HandleUser: '',
          IsHas: true,
          IsHasAgreementConfirmList: true
        },
      };
    },
  },
  {
    url: '/api-mock/mp/GroupAgreement/DoUserAgreementSave',
    method: 'post',
    response: () => {
      return {
        m: 1,
        e: '',
        d: null,
      };
    },
  },
] as MockMethod[];