using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 根据公共商品ID，获取某个商场配置的价格体系
    /// </summary>
    public class GetPubSpecInfoByProductIDModel
    {
        /// <summary>
        /// 商品规格价格ID
        /// </summary>
        public long ProductSpecExpensesID { get; set; }

        /// <summary>
        /// 市场价（划线价）
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 总金额（总价）
        /// </summary>
        public decimal SumPrice { get; set; }
        /// <summary>
        /// 成本价（总价）
        /// </summary>
        public decimal? CostPrice { get; set; }
        /// <summary>
        /// 金额（需支付）
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public decimal Points { get; set; }

        /// <summary>
        /// SKU名称
        /// </summary>
        public string SkuName { get; set; }
    }
}
