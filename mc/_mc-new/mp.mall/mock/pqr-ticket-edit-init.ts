export default {
  'GET /api-mock/mp/PQR/PQRTCode/TicketEditInit': (req: any, res: any) => {
    const { mallID } = req.query;
    
    res.json({
      m: 1,
      e: '',
      d: {
        mallID: mallID || 10296,
        deliveryDict: {
          1: '项目',
          2: '商户'
        },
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
        SiteDomain_Current: ''
      }
    });
  }
};