import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api/Order/RefundOrderListView',
    method: 'post',
    response: ({ body }) => {
      const { pageIndex = 1, pageSize = 10, orderId, keyword, orderRefundStatus, payType, tuanName, tuanType } = body;

      // 模拟数据
      const mockData = [
        {
          id: 'RO202403200001',
          orderId: 'ORD202403200001',
          tuanId: 1001,
          tuanName: '春季美食套餐',
          tuanType: 1,
          nickName: '张**',
          userMobile: '138****5678',
          applyTime: '2024-03-20 14:30:00',
          refundTime: '2024-03-20 15:00:00',
          cash: 128.00,
          score: 0,
          refundStatus: 40,
          refundStatusDesc: '退款审核成功',
          scoreRefundStatus: 0,
          scoreRefundStatusDesc: '',
          RefundReason: '商品质量问题',
          channelDesc: '支付宝',
          auditUser: 'admin',
          refundFlow: 1,
          mallId: 10008
        },
        {
          id: 'RO202403200002',
          orderId: 'ORD202403200002',
          tuanId: 1002,
          tuanName: '健身私教课程',
          tuanType: 2,
          nickName: '李**',
          userMobile: '139****1234',
          applyTime: '2024-03-19 16:45:00',
          refundTime: '2024-03-19 17:20:00',
          cash: 299.00,
          score: 100,
          refundStatus: 60,
          refundStatusDesc: '退款成功',
          scoreRefundStatus: 110,
          scoreRefundStatusDesc: '积分退还成功',
          RefundReason: '个人原因，无法参加',
          channelDesc: '微信支付',
          auditUser: 'manager',
          refundFlow: 2,
          mallId: 10008
        },
        {
          id: 'RO202403200003',
          orderId: 'ORD202403200003',
          tuanId: 1003,
          tuanName: '美容护理套餐',
          tuanType: 1,
          nickName: '王**',
          userMobile: '137****9876',
          applyTime: '2024-03-18 10:15:00',
          refundTime: '',
          cash: 88.00,
          score: 0,
          refundStatus: 10,
          refundStatusDesc: '退款审核中',
          scoreRefundStatus: 0,
          scoreRefundStatusDesc: '',
          RefundReason: '服务不满意',
          channelDesc: '银行卡',
          auditUser: '',
          refundFlow: 1,
          mallId: 10008
        }
      ];

      // 根据查询条件过滤数据
      let filteredData = mockData;

      if (orderId) {
        filteredData = filteredData.filter(item => item.orderId.includes(orderId));
      }

      if (keyword) {
        filteredData = filteredData.filter(item => 
          item.userMobile.includes(keyword) || 
          item.nickName.includes(keyword)
        );
      }

      if (orderRefundStatus) {
        filteredData = filteredData.filter(item => item.refundStatus == parseInt(orderRefundStatus));
      }

      if (payType) {
        filteredData = filteredData.filter(item => item.payType == parseInt(payType));
      }

      if (tuanName) {
        filteredData = filteredData.filter(item => item.tuanId == parseInt(tuanName));
      }

      if (tuanType) {
        filteredData = filteredData.filter(item => item.tuanType == parseInt(tuanType));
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
          page: Number(pageIndex),
          pageSize: Number(pageSize),
        },
      };
    },
  },
] as MockMethod[];