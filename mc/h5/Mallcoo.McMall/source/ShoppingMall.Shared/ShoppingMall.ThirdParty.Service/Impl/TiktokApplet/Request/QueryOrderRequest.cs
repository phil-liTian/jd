using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request
{
    /// <summary>
    /// 订单查询
    /// </summary>
    public class QueryOrderRequest
    {
        /// <summary>
        /// 抖音开平内部交易订单号，通过预下单回调传给开发者服务，长度 < 64byte
        /// </summary>
        public string order_id { get; set; }

        /// <summary>
        /// 开发者系统生成的订单号，与唯一order_id关联，长度 < 64byte
        /// </summary>
        public string out_order_no { get; set; }

    }
}
