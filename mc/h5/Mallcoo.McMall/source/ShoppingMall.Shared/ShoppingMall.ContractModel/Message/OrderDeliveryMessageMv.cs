using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Message
{
    /// <summary>
    /// 订单发货消息
    /// </summary>
    public class OrderDeliveryMessageMv
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 发货时间
        /// </summary>
        public string Time { get; set; }
    }
}
