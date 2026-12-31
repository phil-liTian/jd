import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/MallCategory/Export',
    method: 'post',
    response: ({ query, body }) => {
      const { mallID, name, level1, status, categorylevel } = body;
      
      // 模拟导出任务创建成功
      return {
        m: 1,
        e: '',
        Message: '导出任务创建成功，请稍后至下载列表页查看',
        d: {
          taskId: Date.now(),
          status: 'processing',
          fileName: `业态列表_${new Date().toISOString().slice(0, 10)}.xlsx`
        },
      };
    },
  },
] as MockMethod[];