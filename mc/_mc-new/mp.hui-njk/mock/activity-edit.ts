import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api/page/activity-edit',
    method: 'post',
    response: ({ query, body }) => {
      const { id, mallID } = body;
      
      // 模拟 ViewBag 数据
      const mockData = {
        success: true,
        code: 0,
        message: 'success',
        data: {
          title: id && id > 0 ? '编辑活动' : '新增活动',
          isCopy: false,
          flagId: 'flag_' + Date.now(),
          mallID: mallID || 123,
          mallName: '测试项目',
          usedForType: 1, // PromotionUsedForType.Activity
          __its: '1',
          isShowIsAntiBrushing: 0,
          isEffect: 0,
          commpage: 'https://commpage.mallcoo.com',
          commpageSceneId: 'scene_123',
          commpageBusiTypeActivity: 'activity_type',
          category: {
            id: 1,
            name: '活动分类',
            photoWidth: 750,
            photoHeight: 420,
            midPhotoForListWidth: 375,
            midPhotoForListHeight: 210,
            isAntiBrushing: false
          },
          promotion: {
            id: id || 0,
            name: id && id > 0 ? '测试活动' : '',
            subTitle: id && id > 0 ? '测试副标题' : '',
            startTime: id && id > 0 ? '2024-03-01 10:00:00' : '',
            endTime: id && id > 0 ? '2024-03-31 18:00:00' : '',
            showStartTime: id && id > 0 ? '2024-02-28 00:00:00' : '',
            showEndTime: id && id > 0 ? '2024-04-01 23:59:59' : '',
            rank: id && id > 0 ? 100 : 0,
            notShowInList: false,
            status: id && id > 0 ? 1 : 0,
            version: 5,
            couponSysType: 1,
            scopeType: 1,
            pSingleFieldList: []
          },
          bonusScaler: 100,
          amountScaler: '1.00',
          groupID: 'group_123',
          siteDomain: 'https://app.mallcoo.com/mall/',
          environmentDomainFlag: '',
          groupCouponSite: 'https://coupon.mallcoo.com',
          couponCofnig: 1,
          cycleItems: '[]',
          rewardPlanList: [
            {
              id: 1,
              available: 1,
              startDay: 0,
              endDay: 30,
              cardVoucherID: 123,
              useNumber: 100,
              balanceUseNumber: 50,
              perDayLimite: 10,
              balancePerDayLimite: 5,
              cardVoucherTypeID: 1,
              refID: 456,
              rewardType: 'Coupon',
              perLimit: 1
            }
          ],
          actSession: {
            id: 1,
            promotionID: id || 0,
            sessionType: 1,
            startTime: '2024-03-01 10:00:00',
            endTime: '2024-03-31 18:00:00',
            sessionStartTime: '10:00',
            sessionEndTime: '18:00',
            enterStartTime: '09:30',
            enterEndTime: '18:30',
            totalCount: 100,
            remainCount: 85,
            sessionStartDate: '2024-03-01',
            sessionEndDate: '2024-03-31'
          },
          actInfo: {
            id: 1,
            actID: id || 0,
            description: '活动详情描述',
            richText: '<p>活动富文本内容</p>',
            actLabelList: [
              {
                title: '超低价',
                sort: 1
              },
              {
                title: '限时优惠',
                sort: 2
              }
            ]
          },
          hasEdit: true,
          isShowCycle: true,
          isCanEdit: true,
          isSessionCycle: false,
          isCanEditSession: true,
          pSingleFieldList: [],
          // 分享设置数据
          appletRelay: {
            photo: 'https://example.com/applet-photo.jpg',
            title: '小程序分享标题',
            content: '小程序分享内容描述'
          },
          weixinRelay: {
            photo: 'https://example.com/weixin-photo.jpg',
            title: '微信分享标题',
            content: '微信分享内容描述'
          },
          defaultSrcApplet: 'https://res.mallcoo.net/img/default/applet-default.png',
          defaultSrcWeixin: 'https://res.mallcoo.net/img/default/weixin-default.png',
          defaultSrcWeixin1: 'https://res.mallcoo.net/img/default/icon-default.png',
          currentDate: new Date().toISOString().split('T')[0],
          // 更多字段
          commpageUrl: 'https://commpage.mallcoo.com/activity/core'
        }
      };

      return mockData;
    }
  }
] as MockMethod[];