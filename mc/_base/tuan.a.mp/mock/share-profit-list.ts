import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/a/tuan/ShareProfit/ListView',
    method: 'post',
    response: ({ body }) => {
      const { pageIndex = 1, pageSize = 10 } = body;
      
      // 模拟数据
      const mockData = [
        {
          CouponRuleNo: 'CP001',
          CouponName: '满100减20优惠券',
          TuanOrderId: 'T202403200001',
          TuanShareOrderId: 'TS202403200001',
          OrderName: '春季美妆团购',
          TuanId: 12345,
          NickName: '张小明',
          UserId: 'U001',
          UserMobile: '13800138000',
          OrderTime: '2024-03-20 10:30:00',
          PayTime: '2024-03-20 10:35:00',
          ShareSuccessTime: '2024-03-20 11:00:00',
          CouponAmount: 2000,
          MallCommissionRateDesc: '5%',
          MallCommissionAmount: 100,
          ShareAmount: 1900,
          SharePayeeName: '美妆商户',
          ShareStatusDesc: '已分账',
          WithdrawStatusDesc: '可提现',
          CouponStatusDesc: '已使用',
          RefundDesc: '否',
          CouponDetailMpUrl: '/Coupon/Detail?couponId=CP001',
          PayShareOrderListUrl: '/Order/ShareOrderList?shareOrderId=TS202403200001',
          MallId: 10296
        },
        {
          CouponRuleNo: 'CP002',
          CouponName: '满200减50优惠券',
          TuanOrderId: 'T202403200002',
          TuanShareOrderId: 'TS202403200002',
          OrderName: '数码产品团购',
          TuanId: 12346,
          NickName: '李小红',
          UserId: 'U002',
          UserMobile: '13900139000',
          OrderTime: '2024-03-20 14:20:00',
          PayTime: '2024-03-20 14:25:00',
          ShareSuccessTime: '2024-03-20 15:00:00',
          CouponAmount: 5000,
          MallCommissionRateDesc: '8%',
          MallCommissionAmount: 400,
          ShareAmount: 4600,
          SharePayeeName: '数码商户',
          ShareStatusDesc: '分账中',
          WithdrawStatusDesc: '不可提现',
          CouponStatusDesc: '未使用',
          RefundDesc: '否',
          CouponDetailMpUrl: '/Coupon/Detail?couponId=CP002',
          PayShareOrderListUrl: '',
          MallId: 10296
        },
        {
          CouponRuleNo: 'CP003',
          CouponName: '满50减10优惠券',
          TuanOrderId: 'T202403200003',
          TuanShareOrderId: 'TS202403200003',
          OrderName: '餐饮美食团购',
          TuanId: 12347,
          NickName: '王小华',
          UserId: 'U003',
          UserMobile: '13700137000',
          OrderTime: '2024-03-19 18:45:00',
          PayTime: '2024-03-19 18:50:00',
          ShareSuccessTime: '2024-03-19 19:30:00',
          CouponAmount: 1000,
          MallCommissionRateDesc: '3%',
          MallCommissionAmount: 30,
          ShareAmount: 970,
          SharePayeeName: '餐饮商户',
          ShareStatusDesc: '待分账',
          WithdrawStatusDesc: '不可提现',
          CouponStatusDesc: '已过期',
          RefundDesc: '是',
          CouponDetailMpUrl: '/Coupon/Detail?couponId=CP003',
          PayShareOrderListUrl: '/Order/RefundOrderList?refundOrderId=R202403200001',
          MallId: 10296
        }
      ];

      const totalCount = mockData.length;
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = mockData.slice(startIndex, endIndex);

      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: pageData,
          totalCount: totalCount,
          page: Number(pageIndex),
          pageSize: Number(pageSize),
        },
      };
    },
  },
] as MockMethod[];