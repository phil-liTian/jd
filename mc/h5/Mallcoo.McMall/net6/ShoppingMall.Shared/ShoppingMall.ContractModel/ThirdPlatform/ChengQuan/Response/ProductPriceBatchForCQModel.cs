using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.Response
{
    /// <summary>
    /// 批量查询商品价格
    /// </summary>
    public class ProductPriceBatchForCQModel
    {

        /// <summary>
        /// 商品sku编码
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 售卖价
        /// </summary>
        public decimal SalePrice { get; set; }
    }
}
