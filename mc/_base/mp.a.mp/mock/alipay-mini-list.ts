import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/AlipayMini/ListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10, mallID } = body;
      
      // 模拟数据 - 字段大小写与MVC保持一致
      const mockData = [
        {
          AuthAppId: '2024XXXXXXXX0001',
          UpdateTime: '2024-01-15 14:30:25',
          Updator: '管理员',
        },
        {
          AuthAppId: '2024XXXXXXXX0002',
          UpdateTime: '2024-01-16 09:15:42',
          Updator: '张三',
        },
        {
          AuthAppId: '2024XXXXXXXX0003',
          UpdateTime: '2024-01-17 16:45:18',
          Updator: '李四',
        },
      ];
      
      // 分页处理
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = mockData.slice(startIndex, endIndex);
      
      return {
        m: 1,
        e: '',
        d: {
          data: pageData,
          totalCount: mockData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
        },
      };
    },
  },
] as MockMethod[];