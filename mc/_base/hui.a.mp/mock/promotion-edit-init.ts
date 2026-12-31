import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/hui/Promotion/GetPromotionById',
    method: 'post',
    response: ({ body }) => {
      const { mallID, id } = body;
      
      // 模拟初始化数据
      const mockData = {
        promotion: {
          ID: id || 0,
          Name: id ? '测试优惠' : '',
          SubTitle: id ? '测试副标题' : '',
          UsedForType: 2,
          StartTime: '2024-01-01 00:00:00',
          EndTime: '2024-12-31 23:59:59',
          Photo: '',
          MidPhotoForList: '',
          Summary: '',
          Rule: '',
          ShareTitle: '',
          ShareContent: '',
          SharePhoto: '',
          WeixinRelay: {},
          AppletRelay: {},
          Status: 1,
          CreateTime: '2024-01-01 00:00:00',
          UpdateTime: '2024-01-01 00:00:00',
          Version: 1
        },
        promotionCategory: {
          PhotoWidth: 750,
          PhotoHeight: 340,
          MidPhotoForListWidth: 370,
          MidPhotoForListHeight: 230
        },
        rewardPlanList: [
          {
            ID: 1,
            Available: 1,
            StartDay: 1,
            EndDay: 30,
            CardVoucherID: 123,
            UseNumber: 100,
            BalanceUseNumber: 80,
            PerDayLimite: 5,
            BalancePerDayLimite: 3,
            CardVoucherTypeID: 1,
            RefID: 456,
            RewardType: '券',
            PerLimit: 1,
            EPEDMaxGet: 1,
            IsEDMaxGetInfinite: false,
            IsEPMaxGetInfinite: false,
            RewardTitle: '测试奖励'
          }
        ],
        hasPermissionDiscountEdit: true,
        actInfo: {},
        siteDomainSPLappHui: 'https://mp.mallcoo.cn',
        mallID: mallID || '10296',
        mallName: '测试项目',
        usedForType: 2,
        isNew: false,
        isEffect: 1,
        commpage: 'promotion',
        commpageSceneID: '123',
        commpageBusiType: 'promotion',
        commpageUrl: 'https://mp.mallcoo.cn/commpage/promotion',
        environmentDomainFlag: ''
      };

      return {
        code: 0,
        message: 'success',
        success: true,
        d: mockData
      };
    }
  }
] as MockMethod[];