import { MockMethod } from 'vite-plugin-mock';

export default [
  // 集团用户协议配置初始化
  {
    url: '/api-mock/mp/GroupAgreement/GroupUserAgreementConfigInit',
    method: 'post',
    response: ({ query, body }) => {
      const { mgroupID } = body;

      return {
        m: 1,
        e: '',
        d: {
          mgroupID: parseInt(mgroupID) || 1001,
          userAgreementConfig: {
            id: 1,
            groupID: parseInt(mgroupID) || 1001,
            isOpenUserAgreement: true,
            createTime: '2024-01-01 10:00:00',
            updateTime: '2024-01-15 14:30:25'
          },
          curUserAgreement: {
            id: 2024001,
            groupID: parseInt(mgroupID) || 1001,
            agreementVersionName: '集团用户协议Ver1.01',
            agreementName: '集团用户协议',
            agreementContent: '欢迎使用本集团服务，请仔细阅读以下用户协议内容...',
            privacyAgreementName: '用户隐私政策',
            privacyAgreementContent: '我们非常重视您的隐私保护，请阅读隐私政策...',
            isEnable: true,
            agreementShowType: 0,
            isForcedConfirmation: false,
            isDefultChecked: true,
            agreementDiyContent: '',
            createTime: '2024-01-01 10:00:00',
            updateTime: '2024-01-15 14:30:25'
          },
          isHas: true,
          isHasAgreementConfirmList: true,
          isHasPrivacyAuthList: true,
          siteDomain_MP: 'https://mp-t.mallcoo.cn'
        },
      };
    },
  },
  // 集团用户协议列表
  {
    url: '/api-mock/mp/GroupAgreement/GroupUserAgreementListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10, mgroupID } = body;

      const mockData = [
        {
          id: 2024001,
          groupID: parseInt(mgroupID) || 1001,
          agreementVersionName: '集团用户协议Ver1.01',
          agreementName: '集团用户协议',
          agreementContent: '欢迎使用本集团服务，请仔细阅读以下用户协议内容...',
          privacyAgreementName: '用户隐私政策',
          privacyAgreementContent: '我们非常重视您的隐私保护，请阅读隐私政策...',
          isEnable: true,
          agreementShowType: 0,
          isForcedConfirmation: false,
          isDefultChecked: true,
          agreementDiyContent: '',
          updator: 'admin',
          updateTime: '2024-01-15 14:30:25'
        },
        {
          id: 2024002,
          groupID: parseInt(mgroupID) || 1001,
          agreementVersionName: '集团用户协议Ver1.02',
          agreementName: '集团用户协议更新版',
          agreementContent: '欢迎使用本集团服务，本协议是用户与集团之间关于使用服务的法律协议...',
          privacyAgreementName: '用户隐私政策',
          privacyAgreementContent: '我们非常重视您的隐私保护，我们会按照相关法律法规要求保护您的个人信息...',
          isEnable: false,
          agreementShowType: 1,
          isForcedConfirmation: true,
          isDefultChecked: false,
          agreementDiyContent: '我已阅读并同意<a href="#">集团用户协议</a>及<a href="#">隐私政策</a>',
          updator: 'zhangsan',
          updateTime: '2024-01-10 09:15:42'
        },
        {
          id: 2024003,
          groupID: parseInt(mgroupID) || 1001,
          agreementVersionName: '集团用户协议Ver1.03',
          agreementName: '集团用户协议最新版',
          agreementContent: '欢迎使用本集团服务，请仔细阅读以下用户协议内容...',
          privacyAgreementName: '用户隐私政策',
          privacyAgreementContent: '我们非常重视您的隐私保护...',
          isEnable: false,
          agreementShowType: 0,
          isForcedConfirmation: false,
          isDefultChecked: true,
          agreementDiyContent: '',
          updator: '',
          updateTime: '2024-01-05 16:45:18'
        }
      ];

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
  // 保存集团用户协议配置（开关）
  {
    url: '/api-mock/mp/GroupAgreement/DoUserAgreementConfigSave',
    method: 'post',
    response: ({ query, body }) => {
      return {
        m: 1,
        e: '',
        d: {
          success: true,
          message: '保存成功'
        },
      };
    },
  },
  // 保存集团用户协议（弹窗编辑）
  {
    url: '/api-mock/mp/GroupAgreement/DoUserAgreementSave',
    method: 'post',
    response: ({ query, body }) => {
      return {
        m: 1,
        e: '',
        d: {
          success: true,
          message: '保存成功',
          id: 2024004
        },
      };
    },
  },
] as MockMethod[];