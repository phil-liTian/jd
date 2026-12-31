using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Response
{
    /// <summary>
    /// 创建订单
    /// </summary>
    public class CreateOrderDto
    {
        /// <summary>
        /// 下单成功数量
        /// </summary>
        public int order_total_num { get; set; }

        /// <summary>
        /// 订单金额
        /// </summary>
        public decimal order_total_price { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string order_no { get; set; }
    }
}
