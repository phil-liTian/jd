import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/a/tuan/Enterprise/TuanListView',
    method: 'post',
    response: ({ body }) => {
      const { mallID, id } = body;

      // 模拟团购数据，匹配TuanListView.cshtml的数据结构
      const mockTuanList = [
        {
          id: 1,
          name: '春季美食团购',
          categoryId: 1,
          type: 1, // 1-普通团购，2-拼团
          price: 99.00,
          groupPrice: 79.00,
          stock: 100,
          beginTime: '2024-03-01 10:00',
          endTime: '2024-03-31 23:59',
          status: 1, // 1-启用，0-禁用，-1-删除
          shelfStatus: 1, // 1-上架，0-下架
          statusDesc: '启用',
          shelfStatusDesc: '已上架',
          typeName: '普通团购',
          categoryName: '美食餐饮'
        },
        {
          id: 2,
          name: '夏日饮品特惠',
          categoryId: 2,
          type: 2,
          price: 59.00,
          groupPrice: 45.00,
          stock: 200,
          beginTime: '2024-04-01 00:00',
          endTime: '2024-04-30 23:59',
          status: 1,
          shelfStatus: 1,
          statusDesc: '启用',
          shelfStatusDesc: '已上架',
          typeName: '拼团',
          categoryName: '饮品甜品'
        },
        {
          id: 3,
          name: '秋季养生套餐',
          categoryId: 3,
          type: 1,
          price: 128.00,
          groupPrice: 98.00,
          stock: 50,
          beginTime: '2024-09-01 08:00',
          endTime: '2024-09-30 22:00',
          status: 0,
          shelfStatus: 0,
          statusDesc: '禁用',
          shelfStatusDesc: '已下架',
          typeName: '普通团购',
          categoryName: '保健养生'
        }
      ];

      // 模拟分类数据
      const mockCategoryList = [
        { id: 1, name: '美食餐饮' },
        { id: 2, name: '饮品甜品' },
        { id: 3, name: '保健养生' }
      ];

      // 根据id过滤数据（模拟已选择的团购）
      let filteredTuanList = mockTuanList;
      if (id && id > 0) {
        // 模拟已配置的团购，返回前2个
        filteredTuanList = mockTuanList.slice(0, 2);
      }

      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: filteredTuanList,
          categoryList: mockCategoryList,
          totalCount: filteredTuanList.length,
          page: 1,
          pageSize: 10
        }
      };
    }
  }
] as MockMethod[];