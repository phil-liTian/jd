using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.XinHe.Request
{
    /// <summary>
    /// 星河 储值卡支付获取交易单商户支付金额
    /// </summary>
    public class XinHeGetOrderShopRequest: BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get;set; }

        /// <summary>
        /// 支付单号
        /// </summary>
        public string PayOrderID { get;set; }
    }
}
