import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/MallCategory/ListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10, mallID, name, level1, status, categorylevel } = body;
      
      // 模拟业态数据
      const mockData = [
        {
          ID: 1,
          Code: 100,
          Name: '美食餐饮',
          ParentID: 0,
          ParentName: '',
          ParentCode: 0,
          Icon: '/assets/img/category-food.png',
          Order: 100,
          CategoryType: 1,
          CreateTime: '2024-01-15 10:30:00',
          UpdateTime: '2024-01-15 10:30:00',
          Creator: 'admin',
          Updator: 'admin',
          Status: 1,
          StatusName: '正常',
          StatusCss: 'label-success',
          MallID: mallID || 123
        },
        {
          ID: 2,
          Code: 101,
          Name: '中餐',
          ParentID: 100,
          ParentName: '美食餐饮',
          ParentCode: 100,
          Icon: '/assets/img/category-chinese.png',
          Order: 90,
          CategoryType: 1,
          CreateTime: '2024-01-16 14:20:00',
          UpdateTime: '2024-01-16 14:20:00',
          Creator: 'admin',
          Updator: 'admin',
          Status: 1,
          StatusName: '正常',
          StatusCss: 'label-success',
          MallID: mallID || 123
        },
        {
          ID: 3,
          Code: 102,
          Name: '西餐',
          ParentID: 100,
          ParentName: '美食餐饮',
          ParentCode: 100,
          Icon: '/assets/img/category-western.png',
          Order: 80,
          CategoryType: 1,
          CreateTime: '2024-01-17 09:15:00',
          UpdateTime: '2024-01-17 09:15:00',
          Creator: 'admin',
          Updator: 'admin',
          Status: 1,
          StatusName: '正常',
          StatusCss: 'label-success',
          MallID: mallID || 123
        },
        {
          ID: 4,
          Code: 200,
          Name: '时尚购物',
          ParentID: 0,
          ParentName: '',
          ParentCode: 0,
          Icon: '/assets/img/category-fashion.png',
          Order: 95,
          CategoryType: 0,
          CreateTime: '2024-01-18 16:45:00',
          UpdateTime: '2024-01-18 16:45:00',
          Creator: 'admin',
          Updator: 'admin',
          Status: 1,
          StatusName: '正常',
          StatusCss: 'label-success',
          MallID: mallID || 123
        },
        {
          ID: 5,
          Code: 201,
          Name: '服装',
          ParentID: 200,
          ParentName: '时尚购物',
          ParentCode: 200,
          Icon: '/assets/img/category-clothing.png',
          Order: 85,
          CategoryType: 0,
          CreateTime: '2024-01-19 11:30:00',
          UpdateTime: '2024-01-19 11:30:00',
          Creator: 'admin',
          Updator: 'admin',
          Status: 0,
          StatusName: '冻结',
          StatusCss: 'label-warning',
          MallID: mallID || 123
        },
        {
          ID: 6,
          Code: 300,
          Name: '休闲娱乐',
          ParentID: 0,
          ParentName: '',
          ParentCode: 0,
          Icon: '/assets/img/category-entertainment.png',
          Order: 75,
          CategoryType: 0,
          CreateTime: '2024-01-20 13:20:00',
          UpdateTime: '2024-01-20 13:20:00',
          Creator: 'admin',
          Updator: 'admin',
          Status: -1,
          StatusName: '删除',
          StatusCss: 'label-danger',
          MallID: mallID || 123
        }
      ];
      
      // 根据搜索条件过滤数据
      let filteredData = mockData;
      
      if (name) {
        filteredData = filteredData.filter(item => 
          item.name.toLowerCase().includes(name.toLowerCase())
        );
      }
      
      if (status !== undefined && status !== '') {
        filteredData = filteredData.filter(item => item.status === parseInt(status));
      }
      
      if (categorylevel) {
        const level = parseInt(categorylevel);
        if (level === 1) {
          filteredData = filteredData.filter(item => item.parentID === 0);
        } else if (level === 2) {
          filteredData = filteredData.filter(item => item.parentID > 0);
        }
      }
      
      if (level1) {
        const parentCode = parseInt(level1);
        filteredData = filteredData.filter(item => item.parentCode === parentCode);
      }
      
      // 分页处理
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = filteredData.slice(startIndex, endIndex);
      
      return {
        m: 1,
        e: '',
        d: {
          data: pageData,
          totalCount: filteredData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
        },
      };
    },
  },
] as MockMethod[];