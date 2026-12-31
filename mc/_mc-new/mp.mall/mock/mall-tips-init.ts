import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/Mall/MallTipsInit',
    method: 'get',
    response: ({ query }) => {
      const mallID = query.mallID || 0;

      // 模拟维保状态类型
      // mallType: 0-正常, 1-已停用, 2-已过期未紧急延期, 3-已紧急延期, 4-维保开始时间未到
      const mallType = 2;

      // 模拟维保开始时间（仅mallType==4时使用）
      const startTime = '2026-05-01 00:00:00';

      return {
        m: 1,
        e: '',
        d: {
          MallType: mallType,
          StartTime: startTime,
        },
      };
    },
  },
] as MockMethod[];