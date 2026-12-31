import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api/promotion/copy/init',
    method: 'post',
    response: ({ body }) => {
      const { id, mallID, groupID } = body;
      
      // 模拟页面初始化数据 - 复制功能
      return {
        success: true,
        err: '',
        data: {
          // 页面标题和数据
          title: '复制优惠',
          isEdit: true,
          isCopy: true,
          
          // 基础数据 - 对应ViewBag参数
          mallID: mallID || 123,
          mallName: '测试项目',
          groupID: groupID || 456,
          usedForType: 2, // PromotionUsedForType.Promotion
          isNew: false,
          isEffect: 1,
          IsEffect: 1, // 对应JavaScript变量
          CouponCofnig: 1, // 对应ViewBag.CouponCofnig
          
          // WebConfig配置参数
          Site_Commpage: 'https://commpage.example.com',
          Commpage_SceneID: 'scene123',
          Commpage_BusiType: 'busiType456',
          SiteDomain_Ext_Coupon: 'https://coupon.example.com',
          EnvironmentDomainFlag: '-dev',
          
          // 配置信息
          commpage: 'https://commpage.example.com',
          commpageSceneID: 'scene123',
          commpageBusiType: 'busiType456',
          siteDomainSPLappHui: 'https://lapp.example.com/',
          siteDomainExtCoupon: 'https://coupon.example.com',
          environmentDomainFlag: '-dev',
          couponCofnig: 1,
          groupCouponSite: 'https://coupon.example.com',
          couponCofnigSys: '1',
          
          // 权限控制
          hasPermissionDiscountEdit: true,
          isHas: true, // 对应原始的isHas变量
          
          // 分类数据
          category: {
            ID: 1,
            Name: '测试分类',
            PhotoWidth: 750,
            PhotoHeight: 340,
            MidPhotoForListWidth: 370,
            MidPhotoForListHeight: 230
          },
          
          // 活动信息
          actInfo: {
            ID: 0,
            MallID: mallID || 123,
            ActID: id || 0,
            ActLabelList: []
          },
          
          // 优惠数据 - 复制时加载原始数据
          promotion: {
            ID: id || 12345,
            Name: '测试优惠名称（副本）',
            SubTitle: '测试副标题',
            UsedForType: 2,
            StartTime: '2024-03-01 10:00:00',
            EndTime: '2024-03-31 18:00:00',
            ShowStartTime: '2024-02-28 00:00:00',
            ShowEndTime: '2024-04-01 23:59:59',
            Photo: '',
            MidPhotoForList: '',
            PhotoForList: '',
            Summary: '这是一个测试优惠的简介',
            Rule: '使用规则说明',
            Article: '<p>优惠详情内容</p>',
            ShareTitle: '分享标题',
            ShareContent: '分享内容',
            SharePhoto: '',
            WeixinRelay: null,
            AppletRelay: null,
            Status: 1,
            Rank: 100,
            NotShowInList: false,
            IsSupportShare: true,
            IsShowLeftCouponCount: false,
            MemberLimit: {
              IsGetLimit: false,
              LimitType: 0
            },
            ScopeType: 1,
            Pact: '优惠规则详细说明',
            Version: 4,
            CreateTime: '2024-02-20 10:00:00',
            UpdateTime: '2024-03-01 10:00:00',
            CommpageID: ''
          },
          
          // 奖励计划列表 - 复制时包含原始奖励计划
          rewardPlanList: [
            {
              ID: 1,
              Available: 1,
              StartDay: 0,
              EndDay: 30,
              CardVoucherID: 101,
              UseNumber: 100,
              BalanceUseNumber: 50,
              PerDayLimite: 10,
              BalancePerDayLimite: 5,
              CardVoucherTypeID: 1,
              RefID: 0,
              RewardType: 'Coupon',
              PerLimit: 1,
              EPEDMaxGet: 0,
              RewardTitle: '测试优惠券'
            },
            {
              ID: 2,
              Available: 1,
              StartDay: 0,
              EndDay: 15,
              CardVoucherID: 102,
              UseNumber: 50,
              BalanceUseNumber: 30,
              PerDayLimite: 5,
              BalancePerDayLimite: 3,
              CardVoucherTypeID: 2,
              RefID: 0,
              RewardType: 'Coupon',
              PerLimit: 1,
              EPEDMaxGet: 0,
              RewardTitle: '折扣券'
            }
          ]
        }
      };
    }
  },
  
  {
    url: '/api/promotion/copy/save',
    method: 'post',
    response: ({ body }) => {
      const { formData } = body;
      
      // 模拟保存复制操作
      return {
        success: true,
        err: '复制成功',
        data: {
          id: Math.floor(Math.random() * 1000000),
          message: '优惠复制成功，已创建新的优惠'
        }
      };
    }
  },
  
  {
    url: '/api/promotion/getCategoryList',
    method: 'post',
    response: ({ body }) => {
      const { mallID, usedForType } = body;
      
      // 模拟分类列表数据
      return {
        success: true,
        err: '',
        data: [
          {
            ID: 1,
            ParentID: -1,
            Name: '根分类',
            Level: 0,
            Rank: 1,
            NotShowInList: false
          },
          {
            ID: 2,
            ParentID: 1,
            Name: '一级分类A',
            Level: 1,
            Rank: 1,
            NotShowInList: false
          },
          {
            ID: 3,
            ParentID: 1,
            Name: '一级分类B',
            Level: 1,
            Rank: 2,
            NotShowInList: false
          },
          {
            ID: 4,
            ParentID: 2,
            Name: '二级分类A1',
            Level: 2,
            Rank: 1,
            NotShowInList: false
          },
          {
            ID: 5,
            ParentID: 2,
            Name: '二级分类A2',
            Level: 2,
            Rank: 2,
            NotShowInList: false
          }
        ],
        dataL1: [
          {
            ID: 2,
            ParentID: 1,
            Name: '一级分类A',
            Level: 1,
            Rank: 1,
            NotShowInList: false
          },
          {
            ID: 3,
            ParentID: 1,
            Name: '一级分类B',
            Level: 1,
            Rank: 2,
            NotShowInList: false
          }
        ],
        dataL2: [
          {
            ID: 4,
            ParentID: 2,
            Name: '二级分类A1',
            Level: 2,
            Rank: 1,
            NotShowInList: false
          },
          {
            ID: 5,
            ParentID: 2,
            Name: '二级分类A2',
            Level: 2,
            Rank: 2,
            NotShowInList: false
          }
        ]
      };
    }
  },

  {
    url: '/api-mock/promotion/getCategorySettings',
    method: 'post',
    response: ({ body }) => {
      const { mallID } = body;
      
      // 模拟根据mallID查询分类设置数据，返回单个对象
      return {
        success: true,
        err: '',
        data: {
          ID: 1,
          Name: '商品分类',
          photoWidthNum: 750,
          PhotoHeightNum: 340,
          MidPhotoForListWidth: 370,
          MidPhotoForListHeight: 230,
          mallID: mallID,
          mallName: '测试项目'
        }
      };
    }
  }
] as MockMethod[];