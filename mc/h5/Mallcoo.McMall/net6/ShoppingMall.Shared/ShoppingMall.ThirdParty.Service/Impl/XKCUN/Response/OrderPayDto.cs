using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Response
{
    /// <summary>
    /// 订单支付
    /// </summary>
    public class OrderPayDto
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string order_no { get; set; }

        /// <summary>
        /// 核销码
        /// </summary>
        public List<string> code { get; set; }
    }
}
