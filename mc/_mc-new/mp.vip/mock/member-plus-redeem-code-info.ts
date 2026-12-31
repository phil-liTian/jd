import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/vip/MemberPlusRedeemCode/Info',
    method: 'post',
    response: ({ body }) => {
      const { mallID, id } = body;

      // 模拟兑换码详情数据
      const mockInfoData = {
        ID: id || 1001,
        Title: 'VIP会员兑换码批量生成',
        Releaser: '张三',
        Count: 100,
        ExpireTime: '2024-12-31 23:59:59',
        MallID: mallID || 10296
      };

      // 模拟价格规格数据
      const mockPriceSpec = {
        ID: 101,
        PriceSpecName: '月度VIP',
        ValidDate: { 
          Year: 0, 
          Quarter: 0, 
          Month: 1 
        }
      };

      // 模拟卡级数据
      const mockCardLevel = {
        ID: 1,
        CardLevelName: '白银会员'
      };

      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          model: mockInfoData,
          priceSpec: mockPriceSpec,
          cardLevel: mockCardLevel,
          mallID: mallID || 10296
        }
      };
    }
  }
] as MockMethod[];