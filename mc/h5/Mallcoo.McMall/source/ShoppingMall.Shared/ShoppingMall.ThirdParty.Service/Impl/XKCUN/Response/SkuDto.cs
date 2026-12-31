using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Response
{
    /// <summary>
    /// 商品sku 信息
    /// </summary>
    public class SkuDto
    {

        /// <summary>
        /// 价格
        /// </summary>
        public decimal goods_price { get; set; }

        /// <summary>
        /// 划线价
        /// </summary>
        public decimal line_price { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int stock_num { get; set; }
    }
}
