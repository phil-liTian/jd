using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.OrderModel
{
    /// <summary>
    /// 订单取消
    /// </summary>
    public class CancelOrderRequest: BaseRequest
    {

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 交易单Id
        /// </summary>
        public long OrderTradeID{ get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 取消类型  98|用户取消 99| 系统取消
        /// </summary>
        public int bCOrderStatus { get; set; }

    }
}
