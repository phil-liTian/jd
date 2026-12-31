import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Map/DoSaveFacilitySort',
    method: 'post',
    response: ({ query, body }) => {
      const { sortData, mallID } = body;
      
      // 模拟保存排序操作
      console.log('保存设施排序:', {
        sortData: sortData || [],
        mallID
      });
      
      // 模拟保存成功
      return {
        m: 1,
        e: '',
        d: {
          success: true,
          message: '排序保存成功'
        },
      };
    },
  },
] as MockMethod[];