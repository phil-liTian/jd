export default [
  {
    url: '/api-mock/hui/Promotion/GetPromotionCategoryList',
    method: 'post',
    response: ({ body }) => {
      const { mallID, usedForType } = body;
      
      // 模拟分类数据
      const mockCategories = [
        {
          ID: 1,
          Name: '餐饮美食',
          Level: 1,
          ParentID: 0,
          Sort: 1
        },
        {
          ID: 11,
          Name: '中餐',
          Level: 2,
          ParentID: 1,
          Sort: 1
        },
        {
          ID: 12,
          Name: '西餐',
          Level: 2,
          ParentID: 1,
          Sort: 2
        },
        {
          ID: 13,
          Name: '日韩料理',
          Level: 2,
          ParentID: 1,
          Sort: 3
        },
        {
          ID: 2,
          Name: '休闲娱乐',
          Level: 1,
          ParentID: 0,
          Sort: 2
        },
        {
          ID: 21,
          Name: '电影院',
          Level: 2,
          ParentID: 2,
          Sort: 1
        },
        {
          ID: 22,
          Name: 'KTV',
          Level: 2,
          ParentID: 2,
          Sort: 2
        },
        {
          ID: 3,
          Name: '购物百货',
          Level: 1,
          ParentID: 0,
          Sort: 3
        },
        {
          ID: 31,
          Name: '服装',
          Level: 2,
          ParentID: 3,
          Sort: 1
        },
        {
          ID: 32,
          Name: '鞋包',
          Level: 2,
          ParentID: 3,
          Sort: 2
        }
      ];

      return {
        success: true,
        data: mockCategories,
        err: ''
      };
    }
  }
];