import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Service/GetStatusDict',
    method: 'post',
    response: ({ query, body }) => {
      // 模拟状态字典数据
      const statusDict = [
        { key: 1, value: '正常' },
        { key: 0, value: '冻结' },
        { key: -1, value: '删除' }
      ];
      
      return {
        m: 1,
        e: '',
        d: {
          data: statusDict,
          totalCount: statusDict.length,
          page: 1,
          pageSize: 10,
        },
      };
    },
  },
] as MockMethod[];