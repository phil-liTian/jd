import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/a/hui/Activity/OrderLogListView',
    method: 'post',
    response: ({ body }) => {
      const { orderNo, mallID } = body;
      
      // 模拟订单日志数据
      const orderLogList = [
        {
          operateDesc: `订单${orderNo}创建成功`,
          userID: 'admin_user',
          createTime: '2024-03-10 14:30:00'
        },
        {
          operateDesc: `订单${orderNo}支付完成`,
          userID: 'system_auto',
          createTime: '2024-03-10 14:35:00'
        },
        {
          operateDesc: `订单${orderNo}已确认`,
          userID: 'merchant_user',
          createTime: '2024-03-10 14:40:00'
        },
        {
          operateDesc: `订单${orderNo}已发货`,
          userID: 'logistics_user',
          createTime: '2024-03-10 15:00:00'
        }
      ];

      // 模拟分页数据
      const pageIndex = body.pageIndex || 1;
      const pageSize = body.pageSize || 10;
      const totalCount = orderLogList.length;
      
      const startIndex = (pageIndex - 1) * pageSize;
      const endIndex = startIndex + pageSize;
      const pageData = orderLogList.slice(startIndex, endIndex);

      return {
        code: 0,
        message: 'success',
        success: true,
        data: pageData,
        totalCount: totalCount,
        page: Number(pageIndex),
        pageSize: Number(pageSize)
      };
    },
  },
] as MockMethod[];