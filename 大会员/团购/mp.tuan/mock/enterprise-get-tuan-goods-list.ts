import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/a/tuan/Enterprise/GetTuanGoodsList',
    method: 'post',
    response: ({ body }) => {
      const { name, type, id, pageIndex = 1, pageSize = 10 } = body;

      // 模拟可选择的团购商品列表数据
      const mockTuanGoodsList = [
        {
          id: 1,
          name: '春季美食团购',
          categoryId: 1,
          type: 1,
          price: 99.00,
          groupPrice: 79.00,
          stock: 100,
          beginTime: '2024-03-01 10:00',
          endTime: '2024-03-31 23:59',
          status: 1,
          shelfStatus: 1,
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
        },
        {
          id: 4,
          name: '冬季暖心火锅',
          categoryId: 1,
          type: 2,
          price: 168.00,
          groupPrice: 128.00,
          stock: 80,
          beginTime: '2024-11-01 00:00',
          endTime: '2024-11-30 23:59',
          status: 1,
          shelfStatus: 1,
          statusDesc: '启用',
          shelfStatusDesc: '已上架',
          typeName: '拼团',
          categoryName: '美食餐饮'
        },
        {
          id: 5,
          name: '精品咖啡套餐',
          categoryId: 2,
          type: 1,
          price: 88.00,
          groupPrice: 68.00,
          stock: 150,
          beginTime: '2024-05-01 08:00',
          endTime: '2024-05-31 22:00',
          status: 1,
          shelfStatus: 1,
          statusDesc: '启用',
          shelfStatusDesc: '已上架',
          typeName: '普通团购',
          categoryName: '饮品甜品'
        }
      ];

      // 模拟分类数据
      const mockCategoryList = [
        { id: 1, name: '美食餐饮' },
        { id: 2, name: '饮品甜品' },
        { id: 3, name: '保健养生' }
      ];

      // 根据名称关键字过滤
      let filteredList = mockTuanGoodsList;
      if (name && name.trim()) {
        filteredList = filteredList.filter(item => 
          item.name.toLowerCase().includes(name.toLowerCase())
        );
      }

      // 模拟分页
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pagedList = filteredList.slice(startIndex, endIndex);

      return {
        m: 1, // 成功状态码
        d: pagedList,
        totalCount: filteredList.length,
        page: pageIndex,
        pageSize: pageSize
      };
    }
  }
] as MockMethod[];