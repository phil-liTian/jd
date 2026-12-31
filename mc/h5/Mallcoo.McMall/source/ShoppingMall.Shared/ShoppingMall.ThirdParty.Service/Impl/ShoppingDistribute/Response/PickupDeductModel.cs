using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Response
{
    /// <summary>
    /// 经销商自用提货库存扣减
    /// </summary>
    public class PickupDeductModel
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
        /// 分销商品规格ID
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
        /// 经销商 用户ID
        ///</summary>
        public long AgentID { get; set; }


    }
}
