using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using Mc.MemberPro.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.MP.Service
{
    /// <summary>
    /// 日志service
    /// </summary>
    public class LogService
    {

        #region Init
        /// <summary>
        /// 订单流水日志
        /// </summary>
        private readonly OrderFlowLogRepo orderFlowLogRep;

        public LogService(OrderFlowLogRepo orderFlowLogRepo)
        {
            this.orderFlowLogRep = orderFlowLogRepo;
        }
        #endregion

        /// <summary>
        /// 新增一条退单流水日志
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        /// <param name="refundNo"></param>
        /// <param name="operateType"></param>
        /// <param name="responseMsg"></param>
        /// <param name="desc"></param>
        /// <param name="operateId"></param>
        /// <param name="operateName"></param>
        /// <returns></returns>
        public async Task AddRefund(long mallID, long orderID, string refundNo, OrderOperateType operateType
            , string responseMsg, string desc, long operateId, string operateName)
        {
            OrderFlowLog log = new OrderFlowLog()
            {
                MallID = mallID,
                OrderID = orderID,
                RefundNo = refundNo,
                FlowLogType = FlowLogType.OrderRefund,
                OrderOperateType = operateType,
                ResponseMsg = responseMsg,
                Desc = desc,
                OperateID = operateId,
                OperateName = operateName,
                OperateTime = DateTime.Now

            };

            await orderFlowLogRep.Add(log);
        }
    }
}
