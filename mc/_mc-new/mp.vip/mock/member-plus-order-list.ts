import { MockMethod } from 'vite-plugin-mock';

// 订单状态字典
const orderStatusDict: Record<number, string> = {
  0: '待支付',
  1: '已支付',
  2: '已完成',
  3: '已取消',
  4: '已退款'
};

// 购买方式字典
const buyTheWayTypeDict: Record<number, string> = {
  1: '在线购买',
  2: '线下兑换',
  3: '赠送'
};

// 订单类型字典
const memberPlusOperateTypeDict: Record<number, string> = {
  1: '新购',
  2: '续费',
  3: '升级',
  4: '兑换'
};

// 退款状态字典
const refundStateDict: Record<number, string> = {
  0: '无退款',
  1: '申请中',
  2: '退款中',
  3: '已退款',
  4: '已拒绝'
};

// 审核状态字典
const refundAuditStateDict: Record<number, string> = {
  0: '待审核',
  1: '审核通过',
  2: '审核拒绝'
};

export default [
  {
    url: '/api-mock/vip/MemberPlusOrder/ListView',
    method: 'post',
    response: ({ body }) => {
      const { pageIndex = 1, pageSize = 10, mallID, cardNo, mobile, userID, keyword, orderStatus, buyTheWayType, memberPlusOperateType, refundState, auditState, orderNo, skuID, startExpireTime, endExpireTime, startCreateTime, endCreateTime } = body;

      // 模拟订单数据
      const mockData = [
        {
          ID: 1,
          OrderNo: 'MP202401010001',
          CardNo: 'VIP001',
          UserID: 1001,
          Mobile: '13800138000',
          CardLevelID: 1,
          CardLevelName: '黄金会员',
          OperateType: 1,
          SkuID: 1001,
          ValidDateDesc: '12个月',
          MarketPrice: 299.00,
          BuyTheWayType: 1,
          RedeemCode: '',
          CouponDiscountPrice: 0,
          TotalPrice: 299.00,
          RealName: '张三',
          IDNumber: '310101199001011234',
          EnableTime: '2024-01-01 10:00:00',
          ExpireTime: '2025-01-01 10:00:00',
          CreateTime: '2024-01-01 09:30:00',
          OrderStatus: 1,
          RefundState: 0,
          AuditState: 0,
          RefundPrice: 0,
          CanRefund: true,
          CanViewRefund: false
        },
        {
          ID: 2,
          OrderNo: 'MP202401020002',
          CardNo: 'VIP002',
          UserID: 1002,
          Mobile: '13900139000',
          CardLevelID: 2,
          CardLevelName: '钻石会员',
          OperateType: 1,
          SkuID: 1002,
          ValidDateDesc: '24个月',
          MarketPrice: 599.00,
          BuyTheWayType: 1,
          RedeemCode: '',
          CouponDiscountPrice: 50.00,
          TotalPrice: 549.00,
          RealName: '李四',
          IDNumber: '310101199002022345',
          EnableTime: '2024-01-02 10:00:00',
          ExpireTime: '2026-01-02 10:00:00',
          CreateTime: '2024-01-02 09:30:00',
          OrderStatus: 1,
          RefundState: 1,
          AuditState: 0,
          RefundPrice: 0,
          CanRefund: true,
          CanViewRefund: true
        },
        {
          ID: 3,
          OrderNo: 'MP202401030003',
          CardNo: 'VIP003',
          UserID: 1003,
          Mobile: '13700137000',
          CardLevelID: 1,
          CardLevelName: '黄金会员',
          OperateType: 2,
          SkuID: 1001,
          ValidDateDesc: '12个月',
          MarketPrice: 299.00,
          BuyTheWayType: 1,
          RedeemCode: '',
          CouponDiscountPrice: 0,
          TotalPrice: 269.00,
          RealName: '王五',
          IDNumber: '310101199003033456',
          EnableTime: '2024-01-03 10:00:00',
          ExpireTime: '2025-01-03 10:00:00',
          CreateTime: '2024-01-03 09:30:00',
          OrderStatus: 1,
          RefundState: 3,
          AuditState: 1,
          RefundPrice: 269.00,
          CanRefund: false,
          CanViewRefund: true
        },
        {
          ID: 4,
          OrderNo: 'MP202401040004',
          CardNo: 'VIP004',
          UserID: 1004,
          Mobile: '13600136000',
          CardLevelID: 2,
          CardLevelName: '钻石会员',
          OperateType: 3,
          SkuID: 1003,
          ValidDateDesc: '6个月',
          MarketPrice: 399.00,
          BuyTheWayType: 2,
          RedeemCode: 'CODE123456',
          CouponDiscountPrice: 0,
          TotalPrice: 399.00,
          RealName: '赵六',
          IDNumber: '310101199004044567',
          EnableTime: '2024-01-04 10:00:00',
          ExpireTime: '2025-07-04 10:00:00',
          CreateTime: '2024-01-04 09:30:00',
          OrderStatus: 1,
          RefundState: 0,
          AuditState: 0,
          RefundPrice: 0,
          CanRefund: true,
          CanViewRefund: false
        },
        {
          ID: 5,
          OrderNo: 'MP202401050005',
          CardNo: 'VIP005',
          UserID: 1005,
          Mobile: '13500135000',
          CardLevelID: 1,
          CardLevelName: '黄金会员',
          OperateType: 4,
          SkuID: 1001,
          ValidDateDesc: '12个月',
          MarketPrice: 299.00,
          BuyTheWayType: 3,
          RedeemCode: 'GIFT789012',
          CouponDiscountPrice: 0,
          TotalPrice: 0,
          RealName: '钱七',
          IDNumber: '310101199005055678',
          EnableTime: '2024-01-05 10:00:00',
          ExpireTime: '2025-01-05 10:00:00',
          CreateTime: '2024-01-05 09:30:00',
          OrderStatus: 1,
          RefundState: 0,
          AuditState: 0,
          RefundPrice: 0,
          CanRefund: false,
          CanViewRefund: false
        }
      ];

      // 模拟权限
      const hasEdit = true;

      // 是否显示审核列（模拟从配置获取）
      const isRefundAudit = true;

      // 过滤逻辑
      let filteredData = [...mockData];

      if (cardNo) {
        filteredData = filteredData.filter(item => item.CardNo.includes(cardNo));
      }

      if (mobile) {
        filteredData = filteredData.filter(item => item.Mobile.includes(mobile));
      }

      if (userID) {
        filteredData = filteredData.filter(item => item.UserID == userID);
      }

      if (keyword) {
        filteredData = filteredData.filter(item =>
          item.RealName && item.RealName.includes(keyword) ||
          item.IDNumber && item.IDNumber.includes(keyword)
        );
      }

      if (orderStatus !== undefined && orderStatus !== null && orderStatus !== '') {
        filteredData = filteredData.filter(item => item.OrderStatus == orderStatus);
      }

      if (buyTheWayType !== undefined && buyTheWayType !== null && buyTheWayType !== '') {
        filteredData = filteredData.filter(item => item.BuyTheWayType == buyTheWayType);
      }

      if (memberPlusOperateType !== undefined && memberPlusOperateType !== null && memberPlusOperateType !== '') {
        filteredData = filteredData.filter(item => item.OperateType == memberPlusOperateType);
      }

      if (refundState !== undefined && refundState !== null && refundState !== 0 && refundState !== '') {
        filteredData = filteredData.filter(item => item.RefundState == refundState);
      }

      if (auditState !== undefined && auditState !== null && auditState !== 0 && auditState !== '') {
        filteredData = filteredData.filter(item => item.AuditState == auditState);
      }

      if (orderNo) {
        filteredData = filteredData.filter(item => item.OrderNo.includes(orderNo));
      }

      if (skuID) {
        filteredData = filteredData.filter(item => item.SkuID == skuID);
      }

      // 分页处理
      const totalCount = filteredData.length;
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = filteredData.slice(startIndex, endIndex);

      return {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: pageData,
          totalCount: totalCount,
          page: pageIndex,
          pageSize: pageSize,
          orderStatusDict: orderStatusDict,
          buyTheWayTypeDict: buyTheWayTypeDict,
          memberPlusOperateTypeDict: memberPlusOperateTypeDict,
          refundStateDict: refundStateDict,
          refundAuditStateDict: refundAuditStateDict,
          hasEdit: hasEdit,
          isRefundAudit: isRefundAudit,
          mallID: mallID || 10296
        }
      };
    }
  }
] as MockMethod[];