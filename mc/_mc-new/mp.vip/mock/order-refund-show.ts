import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-demo/OrderRefund/refundShow',
    method: 'post',
    response: ({ body }) => {
      const { MallID, OrderID } = body;

      // 模拟订单基本信息
      const orderInfo = {
        OrderID: OrderID || 1,
        CardNo: 'VIP001',
        CardLevelName: '黄金会员',
        SkuID: 1001,
        BuyTheWayType: 1, // 1:在线购买, 2:线下兑换, 3:赠送
        BuyTheWayTypeDesc: '在线购买',
        TotalPrice: 299.00,
        OrderNo: 'MP202401010001',
        EnableTime: '2024-01-01 10:00:00',
        ExpireTime: '2025-01-01 10:00:00',
        CreateTime: '2024-01-01 09:30:00'
      };

      // 模拟可作废的权益列表
      const sendPrivilegeList = [
        {
          ID: 1,
          ThirdPartyID1: 'RULE001',
          ThirdPartyName1: '新用户注册送券',
          BusinessType: 1,
          BusinessTypeDesc: '优惠券',
          ResourceContent: '10元优惠券',
          CouponVCode: 'VC123456',
          CouponUseState: 0,
          CouponUseStateDesc: '未使用',
          CouponState: 1,
          CouponStateDesc: '正常',
          ResourceType: 1,
          Quantity: 1,
          CanInvalid: true
        },
        {
          ID: 2,
          ThirdPartyID1: 'RULE002',
          ThirdPartyName1: '消费返积分',
          BusinessType: 2,
          BusinessTypeDesc: '积分',
          ResourceContent: '100积分',
          CouponVCode: '',
          CouponUseState: 0,
          CouponUseStateDesc: '未使用',
          CouponState: 1,
          CouponStateDesc: '正常',
          ResourceType: 2,
          Quantity: 100,
          CanInvalid: true
        },
        {
          ID: 3,
          ThirdPartyID1: 'RULE003',
          ThirdPartyName1: '生日特权券',
          BusinessType: 1,
          BusinessTypeDesc: '优惠券',
          ResourceContent: '20元生日券',
          CouponVCode: 'VC789012',
          CouponUseState: 1,
          CouponUseStateDesc: '已使用',
          CouponState: 1,
          CouponStateDesc: '正常',
          ResourceType: 1,
          Quantity: 1,
          CanInvalid: false // 已使用，不能作废
        },
        {
          ID: 4,
          ThirdPartyID1: 'RULE004',
          ThirdPartyName1: '会员升级奖励',
          BusinessType: 1,
          BusinessTypeDesc: '优惠券',
          ResourceContent: '50元升级券',
          CouponVCode: 'VC345678',
          CouponUseState: 0,
          CouponUseStateDesc: '未使用',
          CouponState: 1,
          CouponStateDesc: '正常',
          ResourceType: 1,
          Quantity: 1,
          CanInvalid: true
        }
      ];

      // 构建完整的响应数据
      const responseData = {
        m: 1, // 成功状态
        e: '', // 错误信息
        d: {
          ...orderInfo,
          SendPrivilegeList: sendPrivilegeList
        }
      };

      return responseData;
    }
  }
] as MockMethod[];