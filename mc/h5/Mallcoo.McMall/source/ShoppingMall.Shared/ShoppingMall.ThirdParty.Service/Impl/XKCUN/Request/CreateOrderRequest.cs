using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Request
{
    /// <summary>
    /// 创建订单
    /// </summary>
    public class CreateOrderRequest:BaseRequest
    {
        /// <summary>
        /// 商品唯一标识(供应商商品id或分销商商品id)
        /// </summary>
        public string goods_id { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string user_name { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        public string phone { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int goods_num { get; set; }

        /// <summary>
        /// 第三方订单号
        /// </summary>
        public string third_order_id { get; set; }
    }
}
