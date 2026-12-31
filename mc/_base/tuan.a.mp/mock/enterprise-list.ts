import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api/enterprise/list',
    method: 'post',
    response: ({ body }) => {
      const { pageIndex = 1, pageSize = 10, name = '', status = '' } = body;

      // 模拟数据
      const mockData = [
        {
          ID: 1,
          Name: '企微配置1',
          PeriodType: 1, // 1=长期有效, 2=固定期限
          ShowBeginTime: '2024-01-01 00:00',
          ShowEndTime: '2024-12-31 23:59',
          Status: 1, // 1=启用, 0=禁用, -1=删除
          StatusDesc: '启用',
          Updator: 'admin',
          UpdateTime: '2024-03-20 14:30'
        },
        {
          ID: 2,
          Name: '企微配置2',
          PeriodType: 2,
          ShowBeginTime: '2024-02-01 00:00',
          ShowEndTime: '2024-06-30 23:59',
          Status: 0,
          StatusDesc: '禁用',
          Updator: 'user1',
          UpdateTime: '2024-03-19 10:15'
        },
        {
          ID: 3,
          Name: '测试配置',
          PeriodType: 1,
          ShowBeginTime: '2024-01-15 00:00',
          ShowEndTime: '2024-12-31 23:59',
          Status: 1,
          StatusDesc: '启用',
          Updator: 'admin',
          UpdateTime: '2024-03-18 16:45'
        }
      ];

      // 根据搜索条件过滤数据
      let filteredData = mockData.filter(item => {
        const nameMatch = !name || item.Name.includes(name);
        const statusMatch = status === '' || item.Status.toString() === status;
        return nameMatch && statusMatch;
      });

      // 分页处理
      const totalCount = filteredData.length;
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = filteredData.slice(startIndex, endIndex);

      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: pageData,
          totalCount: totalCount,
          page: Number(pageIndex),
          pageSize: Number(pageSize)
        }
      };
    }
  }
] as MockMethod[];