import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/MallCategory/ChangeEnabledStatus',
    method: 'post',
    response: ({ query, body }) => {
      const { id } = body;
      
      return {
        m: 1,
        e: '',
        d: {
          success: true
        },
      };
    },
  },
  {
    url: '/api-mock/mp/MallCategory/ChangeDisabledStatus',
    method: 'post',
    response: ({ query, body }) => {
      const { id } = body;
      
      return {
        m: 1,
        e: '',
        d: {
          success: true
        },
      };
    },
  },
  {
    url: '/api-mock/mp/MallCategory/DeleteMallCategory',
    method: 'post',
    response: ({ query, body }) => {
      const { id } = body;
      
      return {
        m: 1,
        e: '',
        d: {
          success: true
        },
      };
    },
  },
  {
    url: '/api-mock/mp/MallCategory/ChangeStatus',
    method: 'post',
    response: ({ query, body }) => {
      const { id, status } = body;
      
      return {
        m: 1,
        e: '',
        d: {
          success: true
        },
      };
    },
  },
] as MockMethod[];