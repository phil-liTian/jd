import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api/promotion/detail',
    method: 'post',
    response: ({ body }) => {
      const { id, mallID } = body;
      
      // 模拟优惠详情数据
      return {
        success: true,
        err: '',
        data: {
          // 基本信息
          ID: id || 12345,
          Name: '春季新品发布会',
          SubTitle: '限时优惠活动',
          MallID: mallID || 123,
          ShopID: 456,
          ShopName: '时尚品牌旗舰店',
          CategoryID: 1,
          CategoryName: '时尚',
          SubCategoryID: 2,
          SubCategoryName: '服装',
          
          // 时间信息
          StartTime: '2024-03-15 10:00:00',
          EndTime: '2024-03-20 18:00:00',
          ShowStartTime: '2024-03-10 00:00:00',
          ShowEndTime: '2024-03-25 23:59:59',
          SignStartTime: '2024-03-01 00:00:00',
          SignEndTime: '2024-03-14 23:59:59',
          NoPassTime: '2024-03-13 23:59:59',
          
          // 报名相关
          IsNeedSign: true,
          IsAudit: true,
          IsNeedFee: false,
          PayType: 0, // 0-免费, 1-全积分, 2-全金额, 3-混合
          TotalCountLimit: 100,
          Version: 2,
          IsDeductionBonus: false,
          
          // 状态信息
          Status: 1, // 1-正常, 2-暂停, 3-结束
          IsEnabled: true,
          NotShowInList: false,
          
          // 展示设置
          Rank: 100,
          SessionType: 1, // 1-单场次, 2-多场次, 3-周期性
          IsNeedRealName: true,
          IsNeedPhone: true,
          MaxSignCount: 1,
          
          // 内容信息
          Photo: 'https://example.com/images/promotion.jpg',
          Description: '春季新品发布会，限时优惠，快来参加！',
          Rule: '1. 每人限报一次\n2. 需要实名认证\n3. 活动最终解释权归商家所有',
          
          // 奖励计划
          RewardPlanList: [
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
              RewardTitle: '8折优惠券'
            }
          ],
          
          // 统计信息
          SignCount: 45,
          AuditYesCount: 30,
          AuditNoCount: 5,
          EffectiveCount: 25,
          ConsumeCount: 20,
          
          // 扩展信息
          ActRemark: '100人，剩余名额55人，有效名额25人',
          Creator: '管理员',
          CreateTime: '2024-03-01 10:00:00',
          Updator: '管理员',
          UpdateTime: '2024-03-10 14:30:00',
          
          // 其他字段
          WeixinRelay: null,
          AppletRelay: null,
          UsedForType: 1, // 1-活动, 2-优惠
          IsShowInApplet: true,
          IsShowInWeixin: true,
          IsCanShare: true,
          ShareTitle: '春季新品发布会限时优惠',
          ShareDescription: '快来参加我们的春季新品发布会，享受限时优惠！',
          SharePhoto: 'https://example.com/images/share.jpg'
        }
      };
    }
  }
] as MockMethod[];