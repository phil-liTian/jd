import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/a/tuan/Enterprise/EditInit',
    method: 'post',
    response: ({ body }) => {
      // 模拟企业配置编辑初始化数据
      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          config: {
            id: 0,
            mallId: 10296,
            name: '',
            mainTitle: '添加企微群，享受专属优惠',
            subTitle: '长按识别下方二维码，添加团购企微客户群',
            showBeginTime: '',
            showEndTime: '',
            periodType: 1, // 1-定期，2-长期
            businessConfigId: 0,
            type: 1, // 1-指定团购，2-全部团购
            status: 0,
            allowShowPages: [1, 2], // 1-订单详情页，2-支付结果页
            version: 0
          },
          mallId: 10296,
          enterpriseBusinessCode: 'ENTERPRISE_WECHAT_CONFIG'
        }
      };
    }
  }
] as MockMethod[];