import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api/hui/PpreferentialConfig/CouponDeductionInit',
    method: 'get',
    response: () => {
      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          title: '券抵扣',
          mallID: 0
        }
      };
    }
  },
  {
    url: '/api/hui/PpreferentialConfig/GetCouponConfig',
    method: 'post',
    response: ({ body }) => {
      const { mallID } = body;
      
      if (mallID > 1) {
        return {
          code: 1,
          data: {
            ID: 0,
            MallID: mallID,
            CouponType: 1,
            IsIntellegent: false,
            CouponLimitType: 0,
            LimitByTicket: 0,
            LimitByDay: 0,
            CreateTime: new Date().toISOString(),
            CreateUserID: 0,
            CreateUserName: '',
            UpdateTime: new Date().toISOString(),
            UpdateUserID: 0,
            UpdateUserName: ''
          }
        };
      } else {
        return {
          code: 0,
          mess: '请传入项目ID'
        };
      }
    }
  },
  {
    url: '/api/hui/PpreferentialConfig/EditCouponRightsSet',
    method: 'post',
    response: ({ body }) => {
      if (!body) {
        return {
          code: -1,
          mess: '参数错误'
        };
      }
      
      return {
        code: 1,
        mess: '保存成功'
      };
    }
  }
] as MockMethod[];