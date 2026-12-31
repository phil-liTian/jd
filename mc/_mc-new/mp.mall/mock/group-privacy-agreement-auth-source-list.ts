import { MockMethod } from 'vite-plugin-mock';

export default [
  // 集团隐私协议授权多端环境枚举列表
  {
    url: '/api-mock/mp/GroupAgreement/GetDataSourceEnumList',
    method: 'get',
    response: () => {
      return {
        m: 1,
        e: '',
        d: [
          { Code: 1, Desc: 'APP' },
          { Code: 2, Desc: '小程序' },
          { Code: 3, Desc: 'H5' },
          { Code: 4, Desc: 'PC端' }
        ],
      };
    },
  },
] as MockMethod[];