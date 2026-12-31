import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/vip/MemberPlus/RefundListView',
    method: 'post',
    response: () => {
      // 返回标准格式数据
      var mockData = {
        code: 0,
        message: 'success',
        success: true,
        d: {
          data: [
            {
              RefundID: 'REF20240329001',
              RefundState: 'Success',
              RefundStateDesc: '退款成功',
              AuditStateDesc: '审核通过',
              RefundPrice: 99.00,
              RefundTime: '2024-03-20 14:30:00',
              RefundReason: '用户主动退款'
            },
            {
              RefundID: 'REF20240315002',
              RefundState: 'Processing',
              RefundStateDesc: '退款中',
              AuditStateDesc: '待审核',
              RefundPrice: 199.00,
              RefundTime: '',
              RefundReason: '购买错误，申请退款'
            },
            {
              RefundID: 'REF20240220003',
              RefundState: 'Failed',
              RefundStateDesc: '退款失败',
              AuditStateDesc: '审核拒绝',
              RefundPrice: 299.00,
              RefundTime: '',
              RefundReason: '不符合退款条件'
            }
          ],
          totalCount: 3,
          page: 1,
          pageSize: 10
        }
      };
      
      return mockData;
    },
  },
] as MockMethod[];