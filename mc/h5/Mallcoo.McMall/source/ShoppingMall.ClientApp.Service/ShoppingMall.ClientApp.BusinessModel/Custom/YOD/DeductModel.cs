using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Custom.YOD
{
    /// <summary>
    /// 分销库存扣减 返回信息
    /// </summary>
    public class DeductModel
    {
        /// <summary>
        /// 单价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 电商商品Sku ID
        /// </summary>
        public string RefSkuID { get; set; }

        /// <summary>
        /// 分销商品规格ID 大于0表示扣分销则库存
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// 库存批次ID
        /// </summary>
        public long StockItemID { get; set; }

        /// <summary>
        /// 经销商 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 经销商ID
        ///</summary>
        public long AgentID { get; set; }

    }
}
