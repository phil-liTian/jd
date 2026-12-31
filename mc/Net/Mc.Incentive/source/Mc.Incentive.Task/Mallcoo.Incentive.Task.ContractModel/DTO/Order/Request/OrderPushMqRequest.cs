using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.ContractModel.DTO.Order
{
    /// <summary>
    /// 订单推送mq入参DTO
    /// </summary>
    public class OrderPushMqRequest
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNumber { get; set; }

        /// <summary>
        /// 满赠基础规则ID
        /// </summary>
        public long IBRID { get; set; }

        /// <summary>
        /// 满赠高级规则ID
        /// </summary>
        public long IARID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        public DateTime OrderTime { get; set; }

        /// <summary>
        /// 小票集合
        /// </summary>
        public List<SmallTicketEntity> SmallTicketList { get; set; }
    }
}
