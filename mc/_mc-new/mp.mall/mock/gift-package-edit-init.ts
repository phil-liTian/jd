import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/mp/User/GiftPackageEditInit',
    method: 'get',
    response: ({ query }) => {
      const { mallID = 10296, giftPackageType = 1 } = query;
      
      // 模拟礼包数据
      const mockGiftPackage = {
        ID: 0,
        MallID: Number(mallID),
        PID: 0,
        IsOpenPackage: false,
        StartDate: '',
        StartDateHH: '',
        EndDate: '',
        EndDateHH: '',
        GetCondition: 1,
        GetDays: 7,
        GiftPackageType: Number(giftPackageType)
      };
      
      // 模拟已存在的礼包数据（如果有）
      const existingPackages: Record<string, any> = {
        '10296-1': {
          ID: 1,
          MallID: 10296,
          PID: 100,
          IsOpenPackage: true,
          StartDate: '2025-01-01',
          StartDateHH: '00:00:00',
          EndDate: '2025-12-31',
          EndDateHH: '23:59:59',
          GetCondition: 1,
          GetDays: 7,
          GiftPackageType: 1
        },
        '10296-2': {
          ID: 2,
          MallID: 10296,
          PID: 101,
          IsOpenPackage: true,
          StartDate: '2025-01-01',
          StartDateHH: '00:00:00',
          EndDate: '2025-12-31',
          EndDateHH: '23:59:59',
          GetCondition: 0,
          GetDays: 30,
          GiftPackageType: 2
        }
      };
      
      const key = `${mallID}-${giftPackageType}`;
      if (existingPackages[key]) {
        Object.assign(mockGiftPackage, existingPackages[key]);
      }
      
      // 模拟关联的优惠数据
      let mockPromotion: any = null;
      if (mockGiftPackage.PID > 0) {
        mockPromotion = {
          ID: mockGiftPackage.PID,
          Name: '新人专享优惠券',
          StartTime: mockGiftPackage.StartDate,
          EndTime: mockGiftPackage.EndDate,
          Status: 1,
          StatusName: '正常',
          MemberLimitInfo: ''
        };
      }
      
      return {
        m: 1,
        e: '',
        d: {
          mallID: Number(mallID),
          giftPackageType: Number(giftPackageType),
          giftPackage: mockGiftPackage,
          promotion: mockPromotion
        }
      };
    },
  },
  {
    url: '/api-mock/mp/User/DoGiftPackageEdit',
    method: 'post',
    response: ({ body }) => {
      return {
        success: true,
        err: ''
      };
    },
  },
  {
    url: '/api-mock/mp/User/PromotionListView',
    method: 'post',
    response: ({ body }) => {
      const { mallId, keyword, pageIndex = 1, pageSize = 10 } = body || {};
      
      // 模拟优惠列表数据，与PromotionListView.cshtml字段一致
      const allPromotions = [
        { ID: 100, Name: '新人专享优惠券', StartTime: '2025-01-01', EndTime: '2025-12-31', PublishStartTime: '2025-01-01', PublishEndTime: '2025-12-31', UpdateTime: '2025-01-15 10:30', Updator: '管理员', Status: 1, MemberLimitInfo: '' },
        { ID: 101, Name: '开卡礼包', StartTime: '2025-01-01', EndTime: '2025-06-30', PublishStartTime: '2025-01-01', PublishEndTime: '2025-06-30', UpdateTime: '2025-01-10 14:20', Updator: '管理员', Status: 1, MemberLimitInfo: '' },
        { ID: 102, Name: '会员专享优惠', StartTime: '2025-02-01', EndTime: '2025-11-30', PublishStartTime: '2025-02-01', PublishEndTime: '2025-11-30', UpdateTime: '2025-02-05 09:15', Updator: '管理员', Status: 1, MemberLimitInfo: '金卡会员' },
        { ID: 103, Name: '春节特惠', StartTime: '2025-01-20', EndTime: '2025-02-20', PublishStartTime: '2025-01-20', PublishEndTime: '2025-02-20', UpdateTime: '2025-01-18 16:00', Updator: '管理员', Status: 0, MemberLimitInfo: '' },
        { ID: 104, Name: '五一促销', StartTime: '2025-04-01', EndTime: '2025-05-05', PublishStartTime: '2025-04-01', PublishEndTime: '2025-05-05', UpdateTime: '2025-03-20 11:30', Updator: '管理员', Status: 1, MemberLimitInfo: '' },
        { ID: 105, Name: '生日礼包', StartTime: '2025-01-01', EndTime: '2025-12-31', PublishStartTime: '2025-01-01', PublishEndTime: '2025-12-31', UpdateTime: '2025-01-01 08:00', Updator: '管理员', Status: 1, MemberLimitInfo: '' },
      ];
      
      // 过滤
      let filteredPromotions = allPromotions;
      if (keyword) {
        filteredPromotions = allPromotions.filter(p => p.Name.includes(keyword));
      }
      
      // 分页
      const start = (Number(pageIndex) - 1) * Number(pageSize);
      const end = start + Number(pageSize);
      const pageData = filteredPromotions.slice(start, end);
      
      return {
        m: 1,
        e: '',
        d: {
          data: pageData,
          totalCount: filteredPromotions.length,
          page: Number(pageIndex),
          pageSize: Number(pageSize)
        }
      };
    },
  },
] as MockMethod[];