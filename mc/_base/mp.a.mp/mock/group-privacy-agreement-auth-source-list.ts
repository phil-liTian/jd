import { MockMethod } from 'vite-plugin-mock';

export default [
  // 集团隐私协议授权多端环境枚举列表
  {
    url: '/api-mock/mp/Agreement/GetDataSourceEnumList',
    method: 'get',
    response: () => {
      return {
        m: 1,
        e: '',
        d: [
          { code: 1, desc: '安卓' },
          { code: 2, desc: '苹果' },
          { code: 3, desc: '网站' },
          { code: 4, desc: '商家设备' },
          { code: 5, desc: '微信接口' },
          { code: 6, desc: 'Portal' },
          { code: 7, desc: '支付宝App' },
          { code: 8, desc: '车场成万定制' },
          { code: 9, desc: '平安付' },
          { code: 10, desc: '新美大' },
          { code: 11, desc: '微信小程序' },
          { code: 12, desc: '微信会员卡' },
          { code: 13, desc: '美味' },
          { code: 14, desc: '及刻快应用' },
          { code: 15, desc: '淘宝' },
          { code: 16, desc: '招商银行' },
          { code: 17, desc: '管理后台' },
          { code: 18, desc: 'Pos' },
          { code: 19, desc: '智慧大屏' },
          { code: 20, desc: '智慧大屏至移动端' },
          { code: 21, desc: '支付宝小程序' },
          { code: 22, desc: '云闪付' },
          { code: 23, desc: '抖店' },
          { code: 24, desc: '抖音小程序' }
        ],
      };
    },
  },
] as MockMethod[];
