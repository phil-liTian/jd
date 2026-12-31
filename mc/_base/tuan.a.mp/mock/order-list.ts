import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/a/tuan/Order/OrderListView',
    method: 'post',
    response: ({ query, body }) => {
      const { pageIndex = 1, pageSize = 10 } = body;
      
      // 模拟订单数据
      const mockOrders = [
        {
          id: 'ORD202412010001',
          tuanType: '普通团购',
          tuanId: '1001',
          tuanName: '美食套餐A',
          nickName: '张**',
          userId: '12345',
          userMobile: '138****5678',
          createTime: '2024-12-01 10:30:00',
          buyerMessage: '请尽快发货',
          tuanPrice: 99.00,
          buyCount: 2,
          totalAmount: 198.00,
          memberLevelDiscount: 10.00,
          groupDiscount: 5.00,
          isGroupMaster: false,
          usedScore: 100,
          scorePrice: 1.00,
          payCash: 182.00,
          payTime: '2024-12-01 10:35:00',
          channelDesc: '支付宝',
          orderStatusDesc: '已支付',
          sendCouponStatusDesc: '已发券',
          sendCouponDesc: '2/2',
          shareStatusDesc: '已分账',
          scoreStatusDesc: '已扣减',
          groupStatusDesc: '拼单成功',
          refundDesc: '否',
          refundCash: 0.00,
          returnScore: 0
        },
        {
          id: 'ORD202412010002',
          tuanType: '秒杀团购',
          tuanId: '1002',
          tuanName: '电影票套餐',
          nickName: '李**',
          userId: '12346',
          userMobile: '139****1234',
          createTime: '2024-12-01 11:15:00',
          buyerMessage: '',
          tuanPrice: 59.90,
          buyCount: 1,
          totalAmount: 59.90,
          memberLevelDiscount: 0.00,
          groupDiscount: 0.00,
          isGroupMaster: true,
          usedScore: 0,
          scorePrice: 0.00,
          payCash: 59.90,
          payTime: '2024-12-01 11:16:00',
          channelDesc: '微信支付',
          orderStatusDesc: '已支付',
          sendCouponStatusDesc: '部分发券',
          sendCouponDesc: '1/2',
          shareStatusDesc: '未分账',
          scoreStatusDesc: '未扣减',
          groupStatusDesc: '待拼单',
          refundDesc: '是',
          refundCash: 0.00,
          returnScore: 0
        },
        {
          id: 'ORD202412010003',
          tuanType: '拼团团购',
          tuanId: '1003',
          tuanName: '健身月卡',
          nickName: '王**',
          userId: '12347',
          userMobile: '137****9876',
          createTime: '2024-12-01 14:20:00',
          buyerMessage: '希望尽快安排',
          tuanPrice: 299.00,
          buyCount: 1,
          totalAmount: 299.00,
          memberLevelDiscount: 20.00,
          groupDiscount: 15.00,
          isGroupMaster: false,
          usedScore: 200,
          scorePrice: 2.00,
          payCash: 262.00,
          payTime: '2024-12-01 14:22:00',
          channelDesc: '银行卡',
          orderStatusDesc: '已支付',
          sendCouponStatusDesc: '发券失败',
          sendCouponDesc: '0/1',
          shareStatusDesc: '未分账',
          scoreStatusDesc: '已扣减',
          groupStatusDesc: '拼单失败',
          refundDesc: '否',
          refundCash: 0.00,
          returnScore: 0
        }
      ];

      // 计算分页
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = mockOrders.slice(startIndex, endIndex);

      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: pageData,
          totalCount: mockOrders.length,
          page: pageIndex,
          pageSize: pageSize,
        },
      };
    },
  },
] as MockMethod[];