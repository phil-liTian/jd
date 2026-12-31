/*
 * @Author: phil
 * @Date: 2025-11-13 14:54:14
 */
import { MockMethod } from 'vite-plugin-mock';
export default [
  {
    url: '/api/get',
    method: 'get',
    response: () => {
      return {
        m: 1,
        e: '',
        d: {
          name: 'phil',
        },
      };
    },
  },
] as MockMethod[];
