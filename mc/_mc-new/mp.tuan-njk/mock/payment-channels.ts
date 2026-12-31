import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/a/tuan/Order/GetPaymentChannels',
    method: 'post',
    response: ({ query, body }) => {
      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: [
            {
              channel: 'alipay',
              channelName: '支付宝'
            },
            {
              channel: 'wechat',
              channelName: '微信支付'
            },
            {
              channel: 'bankcard',
              channelName: '银行卡'
            },
            {
              channel: 'applepay',
              channelName: 'Apple Pay'
            },
            {
              channel: 'unionpay',
              channelName: '银联支付'
            },
            {
              channel: 'paypal',
              channelName: 'PayPal'
            }
          ],
          totalCount: 6,
          page: 1,
          pageSize: 10,
        },
      };
    },
  },
] as MockMethod[];