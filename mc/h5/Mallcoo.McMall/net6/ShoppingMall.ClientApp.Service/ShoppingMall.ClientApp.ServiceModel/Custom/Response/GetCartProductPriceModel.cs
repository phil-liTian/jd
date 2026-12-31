using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 实时获取勾选购物车商品价格 
    /// </summary>
    public class GetCartProductPriceModel
    {
        /// <summary>
        /// 折后之后的总金额
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 是否享受会员折扣
        /// </summary>
        public bool IsOpenCLDiscount { get; set; }

        /// <summary>
        /// 折扣
        /// </summary>
        public decimal Discount { get; set; }

        /// <summary>
        /// 折扣描述
        /// </summary>
        public string DiscountDesc { get; set; }
    }
}
