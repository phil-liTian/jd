import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/vip/MemberPlusInfoInit',
    method: 'get',
    response: () => {
      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          model: {
            ID: 418,
            UserID: '4840332',
            CardNo: 'MP20240329001',
            Mobile: '13800138000',
            RealName: '张三',
            IDNumber: '110101199001011234',
            CardLevelID: 1,
            Status: 1,
            EnableTime: '2024-03-01 10:00:00',
            ExpireTime: '2025-03-01 10:00:00',
            FirstBuyTime: '2024-03-01 10:00:00',
            MallID: 10296,
            GroupID: 0
          },
          cardLevelName: '白银会员',
          extStatus: '生效',
          MallID: 10296,
          GroupID: 0
        }
      };
    },
  },
] as MockMethod[];