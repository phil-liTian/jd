import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/vip/MemberPlusRedeemCode/EditInit',
    method: 'post',
    response: () => {
      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          CardLevels: [
            {
              ID: 1,
              CardLevelName: '月度会员'
            },
            {
              ID: 2,
              CardLevelName: '季度会员'
            },
            {
              ID: 3,
              CardLevelName: '年度会员'
            }
          ],
          hasEdit: true
        }
      };
    },
  },
] as MockMethod[];