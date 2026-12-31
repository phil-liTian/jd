import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/vip/MemberPlusConfig/EditEx',
    method: 'get',
    response: () => {
      // 返回编辑页初始化数据
      var mockData = {
        Code: 1,
        Data: {
          model: {
            ID: 1,
            MallID: 10296,
            IncomeVisible: true,
            IsCheckIdCard: false,
            CheckIdCardType: 1,
            AppID: '',
            AppSecret: '',
            AppCode: '',
            DelayRenewInform: false
          },
          MallID: 10296,
          GroupID: 0,
          hasEdit: true,
          hasEditCardLevel: true,
          hasEditEx: true
        }
      };
      
      return mockData;
    },
  },
] as MockMethod[];