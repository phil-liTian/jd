import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/vip/MemberPlusOrder/LogView',
    method: 'get',
    response: ({ query }) => {
      const { mallID, orderID } = query;
      
      // 模拟日志数据
      const mockLogs = [
        {
          desc: '订单创建',
          responseMsg: '订单创建成功',
          operateID: '1001',
          operateName: '张三',
          operateTime: '2024-03-15 10:30:00'
        },
        {
          desc: '支付成功',
          responseMsg: '支付成功，订单状态更新',
          operateID: '1001',
          operateName: '张三',
          operateTime: '2024-03-15 10:35:22'
        },
        {
          desc: '会员权益发放',
          responseMsg: '会员权益已自动发放',
          operateID: '0',
          operateName: '系统',
          operateTime: '2024-03-15 10:35:25'
        },
        {
          desc: '订单完成',
          responseMsg: '订单已完成',
          operateID: '1001',
          operateName: '张三',
          operateTime: '2024-03-15 10:36:00'
        }
      ];

      return {
        Code: 1,
        Message: 'success',
        Data: {
          list: mockLogs,
          totalCount: mockLogs.length
        }
      };
    }
  }
] as MockMethod[];