import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/vip/MemberPlusRedeemCode/ListView',
    method: 'post',
    response: ({ body }) => {
      const { mallID, keyword, startenableTime, endenableTime, cardLevelID, skuID, autoSkuID, pageIndex = 1, pageSize = 20 } = body;

      // 模拟数据
      const mockData = [
        {
          ID: 1001,
          Title: 'VIP会员兑换码批量生成',
          Releaser: '张三',
          SkuID: 101,
          Count: 100,
          ExpireTime: { Value: '2024-12-31 23:59:59' },
          EnableTime: { Value: '2024-01-01 10:00:00' },
          CreateDetailStatus: 2,
          CreateDetailStatusName: '生成成功',
          Updator: 'admin',
          MallID: mallID,
          IsExpired: false
        },
        {
          ID: 1002,
          Title: '年度会员兑换码',
          Releaser: '李四',
          SkuID: 102,
          Count: 50,
          ExpireTime: { Value: '2024-06-30 23:59:59' },
          EnableTime: { Value: '2024-02-15 14:30:00' },
          CreateDetailStatus: 0,
          CreateDetailStatusName: '未生成',
          Updator: 'admin',
          MallID: mallID,
          IsExpired: false
        },
        {
          ID: 1003,
          Title: '季度会员兑换码',
          Releaser: '王五',
          SkuID: 103,
          Count: 200,
          ExpireTime: { Value: '2024-03-31 23:59:59' },
          EnableTime: { Value: '2024-01-20 09:15:00' },
          CreateDetailStatus: 1,
          CreateDetailStatusName: '生成中',
          Updator: 'admin',
          MallID: mallID,
          IsExpired: true
        }
      ];

      // 根据搜索条件过滤数据
      let filteredData = mockData;
      
      if (keyword) {
        filteredData = filteredData.filter(item => 
          item.ID.toString().includes(keyword) || 
          item.Title.includes(keyword) || 
          item.Releaser.includes(keyword)
        );
      }

      if (skuID) {
        filteredData = filteredData.filter(item => item.SkuID == skuID);
      }

      // 分页处理
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = filteredData.slice(startIndex, endIndex);

      // 价格规格列表数据
      const priceSpecList = [
        {
          ID: 101,
          PriceSpecName: '月度VIP',
          ValidDate: { Year: 0, Quarter: 0, Month: 1 },
          CardLevelID: 1
        },
        {
          ID: 102,
          PriceSpecName: '年度VIP',
          ValidDate: { Year: 1, Quarter: 0, Month: 0 },
          CardLevelID: 2
        },
        {
          ID: 103,
          PriceSpecName: '季度VIP',
          ValidDate: { Year: 0, Quarter: 1, Month: 0 },
          CardLevelID: 3
        }
      ];

      // 卡级列表数据
      const cardLevels = [
        {
          ID: 1,
          CardLevelName: '白银会员'
        },
        {
          ID: 2,
          CardLevelName: '黄金会员'
        },
        {
          ID: 3,
          CardLevelName: '钻石会员'
        }
      ];

      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: pageData,
          totalCount: filteredData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
          priceSpecList: priceSpecList,
          cardLevels: cardLevels,
          hasEdit: true
        }
      };
    }
  }
] as MockMethod[];