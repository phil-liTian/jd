import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api/tuan/TuanEditInit',
    method: 'get',
    response: () => {
      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          // 团购基本信息
          tuanOffer: {
            ID: 1,
            Name: 'phil测试',
            Type: 1, // 1:团购, 2:拼团, 3:秒杀
            CategoryId: 0,
            Category: '',
            Stock: 0,
            BuyLimit: 0,
            MarketPrice: 0,
            Price: 0,
            BeginTime: '',
            EndTime: '',
            BigImage: '',
            SmallImage: '',
            Detail: '',
            Readme: '',
            ShowBeginTime: '',
            ShowEndTime: '',
            PreSaled: 0,
            Weight: 0,
            SharePicture: '',
            ShareTitle: '',
            ShareContent: '',
            CanRefund: true,
            GroupPeopleNumber: 2,
            GroupExpire: 1440, // 24小时 = 1440分钟
            IsFormedAtMaturity: false,
            ShelfStatus: 1, // 1:上架, 0:下架
            Version: 0,
            MallId: 10008,
            EnableShareProfit: false,
            IsAllowDynamicDeduct: false,
            ShopIDList: [],
            PaidMembersOnly: false,
            Remarks: []
          },
          
          // 团购详情信息
          tuanDetail: {
            ID: 0,
            TuanId: 0,
            Detail: '',
            Readme: '',
            ShareTitle: '',
            ShareContent: '',
            SharePicture: ''
          },
          
          // 商品信息列表
          goodsInfoList: [],
          
          // 分类列表
          categoryList: [],
          
          // 会员卡列表
          cardList: [],
          
          // 全局配置信息
          globalConfigInfo: {
            ID: 0,
            MallId: 0,
            CanMixedPay: false,
            IsOpenBuyerMsg: true,
            SharingConfig: {
              EnableShareProfit: false,
              MallCommissionMchId: 0
            }
          },
          
          // 是否开启会员专属服务
          isOpenMembershipOnlyService: false,
          
          // 是否开启付费拼团服务
          isOpenPaiedGroupService: false,
          
          // 付费会员等级列表
          paidMembercardLevelList: [],
          
          // 团购日志列表
          tuanLogList: [],
          
          // 链接地址
          linkUrl: '',
          
          // 是否是复制团购
          isCopyTuan: false,
          
          // 按钮字典
          tuaningBuutonDict: {}
        }
      };
    }
  }
] as MockMethod[];