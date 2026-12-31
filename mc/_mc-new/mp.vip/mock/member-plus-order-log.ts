import { MockMethod } from 'vite-plugin-mock';

export default [
  {
    url: '/api-mock/vip/MemberPlusOrder/LogView',
    method: 'post',
    response: ({ body }) => {
      const { mallID, orderID } = body;

      // 模拟订单流水日志数据 - 字段名与Nunjucks模板保持一致
      const mockLogData = [
        {
          ID: 1,
          OrderID: orderID || 1,
          OrderNo: 'MP202401010001',
          MallID: mallID || 10296,
          Desc: '创建订单',
          ResponseMsg: '用户下单创建付费会员订单，订单金额：299.00元',
          OperateID: 'system',
          OperateName: '系统',
          OperateTime: '2024-01-01 09:30:00'
        },
        {
          ID: 2,
          OrderID: orderID || 1,
          OrderNo: 'MP202401010001',
          MallID: mallID || 10296,
          Desc: '支付成功',
          ResponseMsg: '用户完成支付，支付方式：微信支付',
          OperateID: 'user_1001',
          OperateName: '张三',
          OperateTime: '2024-01-01 09:35:00'
        },
        {
          ID: 3,
          OrderID: orderID || 1,
          OrderNo: 'MP202401010001',
          MallID: mallID || 10296,
          Desc: '会员生效',
          ResponseMsg: '付费会员权益生效，会员卡号：VIP001',
          OperateID: 'system',
          OperateName: '系统',
          OperateTime: '2024-01-01 09:36:00'
        },
        {
          ID: 4,
          OrderID: orderID || 1,
          OrderNo: 'MP202401010001',
          MallID: mallID || 10296,
          Desc: '退款申请',
          ResponseMsg: '用户申请退款，退款金额：299.00元，退款原因：服务不满意',
          OperateID: 'admin_001',
          OperateName: '客服小李',
          OperateTime: '2024-01-05 14:20:00'
        },
        {
          ID: 5,
          OrderID: orderID || 1,
          OrderNo: 'MP202401010001',
          MallID: mallID || 10296,
          Desc: '退款完成',
          ResponseMsg: '退款处理完成，退款金额已原路返回',
          OperateID: 'system',
          OperateName: '系统',
          OperateTime: '2024-01-08 16:45:00'
        }
      ];

      // 返回HTML格式的日志视图
      var html = `
<div class="tableinner fixed_table">
    <table class="table table-bordered table-hover">
        <thead>
            <tr>
                <th>说明</th>
                <th>日志</th>
                <th>操作人(UID)</th>
                <th>操作人(名称)</th>
                <th>时间</th>
            </tr>
        </thead>
        <tbody>
            ${mockLogData.map(log => `
            <tr>
                <td>${log.Desc}</td>
                <td>${log.ResponseMsg}</td>
                <td>${log.OperateID}</td>
                <td>${log.OperateName}</td>
                <td>${log.OperateTime}</td>
            </tr>
            `).join('')}
            ${mockLogData.length === 0 ? `
            <tr>
                <td colspan="5" style="text-align: center;">暂无日志记录</td>
            </tr>
            ` : ''}
        </tbody>
    </table>
</div>
      `;

      return html;
    }
  }
] as MockMethod[];