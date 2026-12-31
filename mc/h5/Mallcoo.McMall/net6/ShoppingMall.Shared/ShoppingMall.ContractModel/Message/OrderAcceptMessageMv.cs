using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Message
{
    /// <summary>
    /// 订单受理消息推送
    /// </summary>
    public class OrderAcceptMessageMv
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 受理时间
        /// </summary>
        public string Time { get; set; }
    }
}
