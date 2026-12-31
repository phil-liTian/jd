import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/vip/MemberPlusCardLevel/Init',
    method: 'post',
    response: ({ body }) => {
      const { mallID } = body || {};
      
      // 模拟卡级列表数据（用于下拉选择）
      const cardLevelList = [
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
        },
        {
          ID: 4,
          CardLevelName: '终身会员'
        }
      ];

      // 模拟权限数据
      const hasEdit = true;
      const hasEditEx = true;

      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          cardLevelList: cardLevelList,
          hasEdit: hasEdit,
          hasEditEx: hasEditEx,
          mallID: mallID
        }
      };
    }
  }
] as MockMethod[];