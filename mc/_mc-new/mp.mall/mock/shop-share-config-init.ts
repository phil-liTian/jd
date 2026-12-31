import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Shop/ShopShareConfigInit',
    method: 'get',
    response: ({ query }) => {
      const { mallID, shopID } = query;

      // 模拟分享设置数据
      const shopShareConfig = {
        mallID: mallID || 10296,
        shopID: shopID || 0,
        WeixinRelay: {
          Photo: 'https://i0.mallcoo.cn/n/1/10296/share_default.jpg',
          Title: '欢迎来到我们的店铺',
          Content: '这里有最优质的服务和产品，期待您的光临！'
        }
      };

      return {
        m: 1,
        e: '',
        d: shopShareConfig
      };
    }
  },
  {
    url: '/api-mock/mp/Shop/DoShopShareConfig',
    method: 'post',
    response: ({ query, body }) => {
      const { mallID, shopID, Photo, Title, Content } = body;
      return {
        success: true,
        err: ''
      };
    }
  }
] as MockMethod[];