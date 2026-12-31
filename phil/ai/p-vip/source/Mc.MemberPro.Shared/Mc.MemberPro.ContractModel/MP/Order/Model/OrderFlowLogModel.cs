using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.Order
{
    /// <summary>
    /// 订单流水日志Model
    /// </summary>
    public class OrderFlowLogModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 日志类别
        /// </summary>
        public FlowLogType FlowLogType { get; set; }

        /// <summary>
        /// 订单操作类别枚举
        /// </summary>
        public OrderOperateType OrderOperateType { get; set; }

        /// <summary>
        /// 调用接口返回信息
        /// </summary>
        public string ResponseMsg { get; set; }

        /// <summary>
        /// 订单备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OperateTime { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperateID { get; set; }

        /// <summary>
        /// 操作人名称
        /// </summary>
        public string OperateName { get; set; }
    }
}
