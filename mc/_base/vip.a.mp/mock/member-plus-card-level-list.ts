import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/vip/MemberPlusCardLevel/ListView',
    method: 'post',
    response: ({ body }) => {
      const { pageIndex = 1, pageSize = 10 } = body || {};
      
      // 模拟数据
      const mockData = [
        {
          ID: 1,
          CardLevelName: '月度会员',
          Weight: 100,
          UpdateTime: '2024-01-15 14:30:00',
          Updator: 'admin',
          Status: 1,
          Del: false,
          StatusCss: 'label-success'
        },
        {
          ID: 2,
          CardLevelName: '季度会员',
          Weight: 200,
          UpdateTime: '2024-01-14 10:20:00',
          Updator: 'admin',
          Status: 1,
          Del: false,
          StatusCss: 'label-success'
        },
        {
          ID: 3,
          CardLevelName: '年度会员',
          Weight: 300,
          UpdateTime: '2024-01-13 16:45:00',
          Updator: 'admin',
          Status: 0,
          Del: false,
          StatusCss: 'label-warning'
        },
        {
          ID: 4,
          CardLevelName: '终身会员',
          Weight: 500,
          UpdateTime: '2024-01-12 09:15:00',
          Updator: 'admin',
          Status: 1,
          Del: false,
          StatusCss: 'label-success'
        }
      ];

      // 生成状态字典
      const extStatusDict = {};
      mockData.forEach(item => {
        if (item.Del) {
          extStatusDict[item.ID] = '已删除';
        } else if (item.Status === 1) {
          extStatusDict[item.ID] = '正常';
        } else if (item.Status === 0) {
          extStatusDict[item.ID] = '已禁用';
        }
      });

      // 分页处理
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = mockData.slice(startIndex, endIndex);

      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: pageData,
          totalCount: mockData.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
          extStatusDict: extStatusDict
        }
      };
    }
  }
] as MockMethod[];