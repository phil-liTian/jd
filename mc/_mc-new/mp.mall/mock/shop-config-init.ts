import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Shop/ShopConfigInit',
    method: 'get',
    response: ({ query }) => {
      const { mallID } = query;

      // 模拟商户配置数据
      const mallConfig = {
        IsBranWallEnable: true,
        BranWallPhoto: 'sp_mall/64/g5/qf/ba-bfff-46d5-b96a-718819bed1b5.png',
        RecommendShopList: [1001, 1002],
        ShopListDisplayType: 1,
        ShopCollateList: [
          { ShopSort: 0, Name: '默认排序', IsChecked: true },
          { ShopSort: 1, Name: '点赞最多', IsChecked: true },
          { ShopSort: 2, Name: '优惠优先', IsChecked: true },
          { ShopSort: 3, Name: '团购优先', IsChecked: false },
          { ShopSort: 4, Name: '活动优先', IsChecked: false },
          { ShopSort: 5, Name: '名称A~Z', IsChecked: true },
          { ShopSort: 6, Name: '名称Z~A', IsChecked: false }
        ]
      };

      // 模拟商户列表数据
      const shopList = [
        { ID: 1001, Name: '星巴克咖啡' },
        { ID: 1002, Name: '优衣库' },
        { ID: 1003, Name: '海底捞火锅' },
        { ID: 1004, Name: '苹果专卖店' },
        { ID: 1005, Name: 'Nike运动' }
      ];

      const defaultSrc = 'https://i1.mallcoo.cn//sp_mall/65hbdc31-2305-4afa-9466-a9df1d4cf867_300x1_3_0_0.png';

      return {
        m: 1,
        e: '',
        d: {
          mallConfig: mallConfig,
          shopList: shopList,
          defaultSrc: defaultSrc,
          mallID: mallID || 10296
        }
      };
    }
  },
  {
    url: '/api-mock/mp/Shop/DoShopConfig',
    method: 'post',
    response: ({ query, body }) => {
      const { mallID, IsRecommendShop, Photo, shopList, ShopListStyle, ShopCollateList } = body;
      return {
        success: true,
        err: ''
      };
    }
  }
] as MockMethod[];