import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/a/tuan/Tuan/TuanListView',
    method: 'post',
    response: ({ body }) => {
      const { pageIndex = 1, pageSize = 10, mallID, keyword, id, category, type, enableShareProfit, beginTime, endTime, showBeginTime, showEndTime } = body;

      // 模拟数据
      const mockTuanList = [
        {
          id: 1,
          name: '自助餐团购',
          weight: 100,
          categoryId: 1,
          type: 1, // 1: 团购, 2: 优惠券
          groupPrice: 99.00,
          price: 199.00,
          isAllowScoreDeduct: true,
          enableShareProfit: true,
          stock: 50,
          showBeginTime: '2024-01-01 00:00',
          showEndTime: '2024-12-31 23:59',
          beginTime: '2024-01-01 00:00',
          endTime: '2024-12-31 23:59',
          status: 1, // 1: 正常, 0: 冻结, -1: 删除
          shelfStatus: 1, // 1: 上架, 0: 下架
          isNotShow: false,
          version: 1,
          mallId: mallID || 10008
        },
        {
          id: 2,
          name: '火锅套餐',
          weight: 90,
          categoryId: 2,
          type: 2,
          groupPrice: 0,
          price: 168.00,
          isAllowScoreDeduct: false,
          enableShareProfit: false,
          stock: 30,
          showBeginTime: '2024-02-01 00:00',
          showEndTime: '2024-11-30 23:59',
          beginTime: '2024-02-01 00:00',
          endTime: '2024-11-30 23:59',
          status: 1,
          shelfStatus: 0,
          isNotShow: false,
          version: 1,
          mallId: mallID || 10008
        },
        {
          id: 3,
          name: '海鲜大餐',
          weight: 80,
          categoryId: 1,
          type: 1,
          groupPrice: 299.00,
          price: 599.00,
          isAllowScoreDeduct: true,
          enableShareProfit: true,
          stock: 20,
          showBeginTime: '2024-03-01 00:00',
          showEndTime: '2024-10-31 23:59',
          beginTime: '2024-03-01 00:00',
          endTime: '2024-10-31 23:59',
          status: 0,
          shelfStatus: 1,
          isNotShow: false,
          version: 1,
          mallId: mallID || 10008
        }
      ];

      // 模拟分类数据
      const mockCategoryList = [
        { id: 1, name: '美食餐饮' },
        { id: 2, name: '休闲娱乐' },
        { id: 3, name: '生活服务' }
      ];

      // 过滤逻辑
      let filteredList = [...mockTuanList];
      
      if (keyword) {
        filteredList = filteredList.filter(item => 
          item.name.toLowerCase().includes(keyword.toLowerCase())
        );
      }
      
      if (id) {
        filteredList = filteredList.filter(item => 
          item.id.toString() === id
        );
      }
      
      if (category) {
        filteredList = filteredList.filter(item => 
          item.categoryId.toString() === category
        );
      }
      
      if (type) {
        filteredList = filteredList.filter(item => 
          item.type.toString() === type
        );
      }
      
      if (enableShareProfit !== undefined && enableShareProfit !== '') {
        const shareProfitValue = enableShareProfit === 'true';
        filteredList = filteredList.filter(item => 
          item.enableShareProfit === shareProfitValue
        );
      }

      const totalCount = filteredList.length;
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = filteredList.slice(startIndex, endIndex);

      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: pageData,
          totalCount: totalCount,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
          categoryList: mockCategoryList
        }
      };
    }
  }
] as MockMethod[];