/*
 * @Author: phil
 * @Date: 2026-02-28 10:17:42
 */
import { MockMethod } from 'vite-plugin-mock';
export default [
  {
    url: '/api/get',
    method: 'get',
    response: () => {
      return {
        code: 0,
        data: {
          name: 'phil',
        },
      };
    },
  },
] as MockMethod[];