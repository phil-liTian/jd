import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/vip/MemberPlusPrivilegeEditInit',
    method: 'get',
    response: () => {
      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          model: {
            id: 0,
            name: '',
            subName: '',
            rank: 0,
            photo: '',
            privilegeType: 0,
            pageType: 0,
            thirdPageUrl: '',
            autoMarketingRules: [],
            progressBarVisible: false,
            progressBarCount: 0,
            content: '',
            bottomMenuVisible: false,
            bottomMenuName: '',
            bottomMenuUrl: '',
            del: false,
            status: 0
          },
          mallID: 10296,
          rulesJson: '[]',
          cardLevelList: [
            {
              id: 1,
              cardLevelName: '月度会员'
            },
            {
              id: 2,
              cardLevelName: '季度会员'
            },
            {
              id: 3,
              cardLevelName: '年度会员'
            }
          ],
          supportCardLevelList: [],
          privilegeTypeDict: [
            {
              key: 1,
              value: '智能营销'
            },
            {
              key: 2,
              value: '只展示'
            },
            {
              key: 3,
              value: '第三方权益'
            }
          ]
        }
      };
    },
  },
] as MockMethod[];