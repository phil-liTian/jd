import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/a1/tuan/TuanSetting/Index',
    method: 'get',
    response: () => {
      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          id: 1,
          usePayCenter: true,
          useOldPayMalls: [12345, 67890]
        }
      };
    }
  }
] as MockMethod[];