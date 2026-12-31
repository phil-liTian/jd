import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/MallCategory/GetParentCategoryList',
    method: 'post',
    response: ({ query, body }) => {
      const { mallID } = body;

      // 模拟一级业态数据（父业态）
      const mockParentData = [
        {
          ID: 1,
          Code: 100,
          Name: '美食餐饮',
          MallID: mallID || 123,
          Level: 1,
          ParentID: 0,
          Status: 1
        },
        {
          ID: 4,
          Code: 200,
          Name: '时尚购物',
          MallID: mallID || 123,
          Level: 1,
          ParentID: 0,
          Status: 1
        },
        {
          ID: 6,
          Code: 300,
          Name: '休闲娱乐',
          MallID: mallID || 123,
          Level: 1,
          ParentID: 0,
          Status: 1
        },
        {
          ID: 7,
          Code: 400,
          Name: '生活服务',
          MallID: mallID || 123,
          Level: 1,
          ParentID: 0,
          Status: 1
        },
        {
          ID: 8,
          Code: 500,
          Name: '数码家电',
          MallID: mallID || 123,
          Level: 1,
          ParentID: 0,
          Status: 1
        }
      ];

      return {
        m: 1,
        e: '',
        d: {
          data: mockParentData,
          totalCount: mockParentData.length,
          page: 1,
          pageSize: 50,
        },
      };
    },
  },
  {
    url: '/api-mock/mp/MallCategory/ParentList',
    method: 'post',
    response: ({ query, body }) => {
      const { mallID } = body;

      // 模拟一级业态数据（父业态）
      const mockParentData = [
        {
          ID: 1,
          Code: 100,
          Name: '美食餐饮',
          MallID: mallID || 123,
          Level: 1,
          ParentID: 0,
          Status: 1
        },
        {
          ID: 4,
          Code: 200,
          Name: '时尚购物',
          MallID: mallID || 123,
          Level: 1,
          ParentID: 0,
          Status: 1
        },
        {
          ID: 6,
          Code: 300,
          Name: '休闲娱乐',
          MallID: mallID || 123,
          Level: 1,
          ParentID: 0,
          Status: 1
        },
        {
          ID: 7,
          Code: 400,
          Name: '生活服务',
          MallID: mallID || 123,
          Level: 1,
          ParentID: 0,
          Status: 1
        },
        {
          ID: 8,
          Code: 500,
          Name: '数码家电',
          MallID: mallID || 123,
          Level: 1,
          ParentID: 0,
          Status: 1
        }
      ];

      return {
        m: 1,
        e: '',
        d: {
          data: mockParentData,
          totalCount: mockParentData.length,
          page: 1,
          pageSize: 50,
        },
      };
    },
  },
] as MockMethod[];