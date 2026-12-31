import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/MallGroup/GetMallList',
    method: 'post',
    response: ({ query, body }) => {
      // 模拟项目数据
      const mockData = [
        {
          ID: 101,
          Name: '项目A',
          SubGroupName: '子集团A',
          ENName: 'Mall A',
          City: '北京',
          Address: '北京市朝阳区xxx路123号',
          Telphone: '010-12345678',
          UpdateTime: '2024-01-15 10:30:00',
          Updator: 'admin',
          IsOnline: true,
          MallType: 1,
          Status: 1
        },
        {
          ID: 102,
          Name: '项目B',
          SubGroupName: '子集团B',
          ENName: 'Mall B',
          City: '上海',
          Address: '上海市浦东新区xxx路456号',
          Telphone: '021-87654321',
          UpdateTime: '2024-01-14 15:20:00',
          Updator: 'user1',
          IsOnline: false,
          MallType: 2,
          Status: 1
        },
        {
          ID: 103,
          Name: '项目C',
          SubGroupName: '子集团A',
          ENName: 'Mall C',
          City: '广州',
          Address: '广州市天河区xxx路789号',
          Telphone: '020-11223344',
          UpdateTime: '2024-01-13 09:15:00',
          Updator: 'user2',
          IsOnline: true,
          MallType: 1,
          Status: 0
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
    url: '/api-mock/mp/MallGroup/GetCityList',
    method: 'post',
    response: ({ query, body }) => {
      // 模拟城市列表数据
      const mockData = ['北京', '上海', '广州', '深圳', '杭州', '南京', '成都', '武汉'];
      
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
    url: '/api-mock/mp/MallGroup/MallListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10, mgroupID, mallId, city, status, onLine, mallType } = body;
      
      // 模拟项目列表数据
      const mockData = [
        {
          ID: 101,
          Name: '项目A',
          SubGroupName: '子集团A',
          ENName: 'Mall A',
          City: '北京',
          Address: '北京市朝阳区xxx路123号',
          Telphone: '010-12345678',
          UpdateTime: '2024-01-15 10:30:00',
          Updator: 'admin',
          IsOnline: true,
          MallType: 1,
          Status: 1
        },
        {
          ID: 102,
          Name: '项目B',
          SubGroupName: '子集团B',
          ENName: 'Mall B',
          City: '上海',
          Address: '上海市浦东新区xxx路456号',
          Telphone: '021-87654321',
          UpdateTime: '2024-01-14 15:20:00',
          Updator: 'user1',
          IsOnline: false,
          MallType: 2,
          Status: 1
        },
        {
          ID: 103,
          Name: '项目C',
          SubGroupName: '子集团A',
          ENName: 'Mall C',
          City: '广州',
          Address: '广州市天河区xxx路789号',
          Telphone: '020-11223344',
          UpdateTime: '2024-01-13 09:15:00',
          Updator: 'user2',
          IsOnline: true,
          MallType: 1,
          Status: 0
        },
        {
          ID: 104,
          Name: '项目D',
          SubGroupName: '子集团C',
          ENName: 'Mall D',
          City: '深圳',
          Address: '深圳市南山区xxx路321号',
          Telphone: '0755-55667788',
          UpdateTime: '2024-01-12 14:45:00',
          Updator: 'user3',
          IsOnline: true,
          MallType: 1,
          Status: 1
        },
        {
          ID: 105,
          Name: '项目E',
          SubGroupName: '子集团B',
          ENName: 'Mall E',
          City: '杭州',
          Address: '杭州市西湖区xxx路654号',
          Telphone: '0571-99887766',
          UpdateTime: '2024-01-11 11:30:00',
          Updator: 'user4',
          IsOnline: false,
          MallType: 2,
          Status: -1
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