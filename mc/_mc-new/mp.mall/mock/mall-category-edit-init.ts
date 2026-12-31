import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/MallCategory/EditInit',
    method: 'get',
    response: ({ query }) => {
      const { mallID, id } = query;
      
      // 模拟父业态列表
      const parentMallCategoryList = [
        { ID: 1, Name: '餐饮美食', Code: 100, ParentID: 0, Status: 1 },
        { ID: 2, Name: '时尚购物', Code: 120, ParentID: 0, Status: 1 },
        { ID: 3, Name: '休闲娱乐', Code: 140, ParentID: 0, Status: 1 },
        { ID: 4, Name: '生活服务', Code: 160, ParentID: 0, Status: 1 },
      ];

      // 模拟业态数据
      let mallCategory = {};
      
      if (id) {
        // 编辑模式
        mallCategory = {
          ID: Number(id),
          Name: '川菜火锅',
          Code: 101,
          ParentID: 100,
          Order: 1,
          Color: '#FF6B6B',
          Icon: '/upload/mallcategory/icon_123.jpg',
          CategoryType: 1,
          Status: 1,
          CreateTime: '2024-01-15 10:30:00',
          UpdateTime: '2024-01-20 14:25:30',
          Creator: 'admin',
          Updator: 'admin'
        };
      } else {
        // 新增模式
        mallCategory = {
          ID: 0,
          Name: '',
          Code: 0,
          ParentID: 0,
          Order: 1,
          Color: '#FFFFFF',
          Icon: '',
          CategoryType: 0,
          Status: 1
        };
      }

      return {
        m: 1,
        e: '',
        d: {
          mallID: Number(mallID),
          mallName: '测试项目',
          mallCategory: mallCategory,
          parentMallCategoryList: parentMallCategoryList,
          defaultSrc: '/assets/img/default_category.png',
          src: mallCategory.Icon || '/assets/img/default_category.png'
        }
      };
    },
  },
] as MockMethod[];