using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    ///酒窖续费返回Model
    /// </summary>
    public class CellarRenewModel
    {
        /// <summary>
        /// 支付ID
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 续费单号
        /// </summary>
        public string ReOrderNo { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal Price { get; set; }
    }
}
