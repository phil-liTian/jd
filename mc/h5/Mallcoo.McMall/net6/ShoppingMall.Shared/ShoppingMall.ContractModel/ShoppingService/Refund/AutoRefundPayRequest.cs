using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ShoppingService.Refund
{
    /// <summary>
    /// 自动退款支付接口入参
    /// </summary>
    public class AutoRefundPayRequest : SignBaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UName { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单明细ID
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 退款单ID
        /// </summary>
        public long ReturnOrderID { get; set; }

        /// <summary>
        /// 默认false, 如果为true， 则表示强制不退运费，不再交易订单状态和是否最后一笔退款
        /// </summary>
        public bool NoReturnPostFee { get; set; }
    }
}
