using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.XinHe.Request
{
    /// <summary>
    /// 获取退款信息
    /// </summary>
    public class XinHeGetRefundShopRequest: BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 支付中心 退款单ID
        /// </summary>
        public string RefundOrderID { get; set; }
    }
}
