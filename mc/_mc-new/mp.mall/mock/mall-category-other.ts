import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/MallCategory/Check',
    method: 'post',
    response: ({ query, body }) => {
      const { mallID } = body;
      
      return {
        m: 1,
        e: '',
        d: {
          hasData: false // 模拟没有数据，触发复制提示
        },
      };
    },
  },
  {
    url: '/api-mock/mp/MallCategory/Copy',
    method: 'post',
    response: ({ query, body }) => {
      const { mallID, isDelete } = body;
      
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
    url: '/api-mock/mp/MallCategory/EditAllIcon',
    method: 'post',
    response: ({ query, body }) => {
      const { mallID } = body;
      
      return {
        m: 1,
        e: '',
        d: {
          theAllCategory: {
            ID: 999,
            Name: '全部',
            Icon: '/assets/img/category-all.png'
          },
          iconUrl: '/assets/img/category-all.png'
        },
      };
    },
  },
  {
    url: '/api-mock/mp/MallCategory/DoEditAllIcon',
    method: 'post',
    response: ({ query, body }) => {
      const { mallID, ID, Name, Icon } = body;
      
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
    url: '/api-mock/mp/MallCategory/ChangeRank',
    method: 'post',
    response: ({ query, body }) => {
      const { id, rank } = body;
      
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