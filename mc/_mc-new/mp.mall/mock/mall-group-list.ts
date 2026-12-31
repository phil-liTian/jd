import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/MallGroup/GetGroupList',
    method: 'post',
    response: ({ query, body }) => {
      // 模拟集团数据
      const mockData = [
        {
          ID: 1,
          Name: '集团A',
          UpdateTime: '2024-01-15 10:30:00',
          Updator: 'admin'
        },
        {
          ID: 2,
          Name: '集团B',
          UpdateTime: '2024-01-14 15:20:00',
          Updator: 'user1'
        },
        {
          ID: 3,
          Name: '集团C',
          UpdateTime: '2024-01-13 09:15:00',
          Updator: 'user2'
        },
      ];
      
      return {
        m: 1,
        e: '',
        d: {
          data: mockData,
          totalCount: mockData.length,
          page: 1,
          pageSize: 10
        },
      };
    },
  },
  {
    url: '/api-mock/mp/MallGroup/ListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10 } = body;
      
      // 模拟集团列表数据
      const mockData = [
        {
          ID: 1,
          Name: '集团A',
          UpdateTime: '2024-01-15 10:30:00',
          Updator: 'admin'
        },
        {
          ID: 2,
          Name: '集团B',
          UpdateTime: '2024-01-14 15:20:00',
          Updator: 'user1'
        },
        {
          ID: 3,
          Name: '集团C',
          UpdateTime: '2024-01-13 09:15:00',
          Updator: 'user2'
        },
        {
          ID: 4,
          Name: '集团D',
          UpdateTime: '2024-01-12 14:45:00',
          Updator: 'user3'
        },
        {
          ID: 5,
          Name: '集团E',
          UpdateTime: '2024-01-11 11:30:00',
          Updator: 'user4'
        },
      ];
      
      return {
        m: 1,
        e: '',
        d: {
          data: mockData,
          totalCount: mockData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
        },
      };
    },
  },
] as MockMethod[];