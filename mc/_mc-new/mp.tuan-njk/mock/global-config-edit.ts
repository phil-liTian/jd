import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-demo/tuan/GlobalConfigEdit',
    method: 'get',
    response: () => {
      return {
        code: 0,
        message: 'success',
        success: true,
        data: {
          title: '团购配置',
          mallID: 10008,
          defaultSrc: 'https://i1-midend-t.mallcoo.net/mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_500x1_3_0_0.jpg',
          sharePictureSrc: 'https://i1-midend-t.mallcoo.net/mc/test-share-picture.jpg',
          globalConfig: {
            id: 1,
            tuanListType: 0,
            captch: true,
            captchForFlash: false,
            captchForGroup: true,
            refundReadme: '退款说明内容示例',
            canMixedPay: true,
            minDeductScore: 100,
            minDeductAmount: 100,
            minDeductAmountDisplay: '1.00',
            showSoldout: true,
            imageShowType: 1,
            isOpenBuyerMsg: true,
            pushMins: 30,
            sharePicture: 'mc/test-share-picture.jpg',
            shareTitle: '团购分享标题',
            shareContent: '团购分享内容'
          },
          sharingConfig: {
            enableShareProfit: true,
            mallCommissionMchId: '1234567890',
            autoShareHours: 24
          },
          isOpenWxBusinessCircle: true,
          platformChannelPayAccounts: [
            {
              mchId: '1234567890',
              channelName: '微信支付渠道1'
            },
            {
              mchId: '0987654321',
              channelName: '微信支付渠道2'
            }
          ],
          couponVerificateConfigLinkUrl: 'https://mp.mallcoo.cn/Mall/BasicSetting?mallID=10008&groupID=4',
          hasEnableShareProfitPermission: true
        }
      };
    }
  },
  {
    url: '/api/tuan/DoGlobalConfigEdit',
    method: 'post',
    response: () => {
      return {
        code: 0,
        message: 'success',
        success: true,
        data: null
      };
    }
  }
] as MockMethod[];