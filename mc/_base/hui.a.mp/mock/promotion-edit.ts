import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api/promotion/edit/init',
    method: 'post',
    response: ({ body }) => {
      const { id, mallID, groupID } = body;
      
      // 模拟页面初始化数据
      return {
        success: true,
        err: '',
        data: {
          // 页面标题和数据
          title: id ? '编辑优惠' : '新增优惠',
          isEdit: !!id,
          
          // 基础数据
          mallID: mallID || 123,
          mallName: '测试项目',
          groupID: groupID || 456,
          usedForType: 2, // PromotionUsedForType.Promotion
          isNew: false,
          isEffect: 1,
          
          // 配置信息
          commpage: 'https://commpage.example.com',
          commpageSceneID: 'scene123',
          commpageBusiType: 'busiType456',
          siteDomainSPLappHui: 'https://lapp.example.com/',
          siteDomainExtCoupon: 'https://coupon.example.com',
          environmentDomainFlag: '-dev',
          couponCofnig: 1,
          
          // 权限控制
          hasPermissionDiscountEdit: true,
          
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
          
          // 优惠数据
          promotion: id ? {
            ID: id,
            Name: '测试优惠名称',
            SubTitle: '测试副标题',
            UsedForType: 2,
            WeixinRelay: null,
            AppletRelay: null
          } : {
            ID: 0,
            Name: '',
            SubTitle: '',
            UsedForType: 2,
            WeixinRelay: null,
            AppletRelay: null
          },
          
          // 奖励计划列表
          rewardPlanList: id ? [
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
            }
          ] : []
        }
      };
    }
  },
  
  {
    url: '/api/promotion/edit/save',
    method: 'post',
    response: ({ body }) => {
      const { formData } = body;
      
      // 模拟保存操作
      return {
        success: true,
        err: '保存成功',
        data: {
          id: Math.floor(Math.random() * 1000000),
          message: '优惠保存成功'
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
  },
  {
    url: '/api/promotion/detail',
    method: 'post',
    response: ({ body }) => {
      const { id, mallID } = body;
      
      // 模拟根据ID查询优惠详情数据
      return {
        success: true,
        err: '',
        data: {
          id: id || 123456,
          name: '测试优惠名称',
          subTitle: '测试优惠副标题',
          description: '这是一个测试优惠的详细描述',
          startTime: '2026-01-01 00:00:00',
          endTime: '2026-12-31 23:59:59',
          status: 1, // 1-正常，0-禁用
          statusName: '正常',
          mallID: mallID || 123,
          mallName: '测试项目',
          categoryID: 1,
          categoryName: '测试分类',
          usedForType: 2, // PromotionUsedForType.Promotion
          weixinRelay: null,
          appletRelay: null,
          createTime: '2026-01-01 10:00:00',
          updateTime: '2026-01-01 10:00:00',
          creator: 'admin',
          modifier: 'admin',
          
          // 奖励计划详情
          rewardPlans: [
            {
              id: 1,
              promotionID: id || 123456,
              rewardTitle: '测试优惠券',
              rewardType: 'Coupon',
              cardVoucherID: 101,
              cardVoucherTypeID: 1,
              useNumber: 100,
              balanceUseNumber: 50,
              perDayLimite: 10,
              balancePerDayLimite: 5,
              perLimit: 1,
              startDay: 0,
              endDay: 30,
              available: 1,
              createTime: '2026-01-01 10:00:00'
            }
          ],
          
          // 扩展信息
          extInfo: {
            photoUrl: 'https://example.com/photo.jpg',
            shareTitle: '分享标题',
            shareDesc: '分享描述',
            shareIcon: 'https://example.com/share-icon.jpg',
            ruleDesc: '使用规则说明',
            useCondition: '使用条件说明'
          }
        }
      };
    }
  }
] as MockMethod[];