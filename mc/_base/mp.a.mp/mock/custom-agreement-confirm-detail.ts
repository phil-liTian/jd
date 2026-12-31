import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Agreement/CustomAgreementConfirmDetail',
    method: 'post',
    response: ({ query, body }) => {
      const { userAgreementCID } = body;
      
      // 模拟自定义协议确认详情数据 - 字段大小写与MVC保持一致
      const mockData = [
        {
          ID: 1,
          TipsCopywriting: '我已阅读并同意《隐私政策》',
          IsForcedConfirmation: true,
          IsConfirmation: true
        },
        {
          ID: 2,
          TipsCopywriting: '我已阅读并同意《服务条款》',
          IsForcedConfirmation: false,
          IsConfirmation: true
        },
        {
          ID: 3,
          TipsCopywriting: '我已阅读并同意《用户协议》',
          IsForcedConfirmation: true,
          IsConfirmation: false
        },
        {
          ID: 4,
          TipsCopywriting: '我已阅读并同意《支付协议》',
          IsForcedConfirmation: false,
          IsConfirmation: true
        }
      ];
      
      return {
        m: 1,
        e: '',
        d: {
          CustomAgreementList: mockData,
          Pager: ''
        },
      };
    },
  },
] as MockMethod[];