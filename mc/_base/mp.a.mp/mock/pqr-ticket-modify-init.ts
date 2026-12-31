export default {
  'GET /api-mock/mp/PQR/PQRTCode/TicketModifyInit': (req: any, res: any) => {
    const { id, mallID } = req.query;
    
    res.json({
      m: 1,
      e: '',
      d: {
        smallTicketQrCode: {
          id: id || 1,
          mallID: mallID || 10296,
          name: '测试小票二维码',
          dpType: 1,
          cardType: 1,
          endTimeFormattedDate: '2025-12-31',
          endTimeFormattedTime: '23:59',
          messageType: 1,
          replyTitle: '欢迎扫码参与活动',
          replyDesc: '扫码即可参与抽奖活动，中奖机会多多',
          replyImg: 'test_qrcode_img',
          replyImgSrc: 'https://i1.mallcoo.cn/mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_576x206_1_0_0.jpg',
          jumpApplet: 'wx1234567890abcdef',
          thirdAppID: '',
          jumpLink: '',
          jumpType: 1,
          'jumpContent.type': 1,
          'jumpContent.thirdPartyID': '',
          'jumpContent.thirdPartyName': '',
          'jumpContent.oneID': '',
          'jumpContent.towID': '',
          epCount: 1
        },
        lotteryM: {
          id: 1,
          typeID: 1,
          url: '',
          typeName: '每日抽奖',
          name: '新年抽奖活动',
          ticketTime: '2025-01-01 至 2025-12-31',
          status: 1
        },
        deliveryDict: {
          1: '项目',
          2: '商户'
        },
        pointList: [
          {
            thirdPartyID: 'SH001',
            thirdPartyName: '一楼服务台',
            storeCount: 100
          },
          {
            thirdPartyID: 'SH002',
            thirdPartyName: '二楼服务台',
            storeCount: 150
          }
        ],
        weAppData: [
          {
            appID: 'wx1234567890abcdef',
            name: '测试小程序'
          },
          {
            appID: '-100',
            name: '其他小程序'
          }
        ],
        jumpTypeDict: {
          1: '抽奖',
          2: '领券页面',
          3: '积分领取页面',
          4: '活动',
          5: '优惠',
          6: '外部链接'
        },
        putList: [
          {
            storeCount: 1000,
            storeOverGount: 800,
            epMaxGet: 1
          }
        ],
        cardRule: {
          typeDesc: '满减券',
          ruleNo: 'R20250101001',
          name: '满100减20优惠券',
          verification: 1
        },
        SiteDomain_Current: ''
      }
    });
  }
};