import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/vip/MemberPlusConfigEditPageInit',
    method: 'get',
    response: () => {
      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          model: {
            id: 0,
            isShowRedeemIndex: true,
            detailUrl: '',
            pageBuyPhoto: '',
            pageBuyUrl: '',
            isShowRedeemConfirm: true,
            isShowCardLevelOnPrivilege: false
          },
          mallID: 10296,
          groupID: 0,
          slideShowModelListJson: '[]',
          pageMenuModelListJson: '[]',
          opType: 1
        }
      };
    },
  },
] as MockMethod[];