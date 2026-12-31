using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Response
{
    /// <summary>
    /// 库存校验返回参数
    /// </summary>
    public class InventoryModel
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 电商商品Sku ID
        /// </summary>
        public string RefSkuID { get; set; }

        /// <summary>
        /// 分销商品规格ID
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// 库存扣减数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 库存批次ID
        /// </summary>
        public long StockItemID { get; set; }

        /// <summary>
        /// 经销商Id
        /// </summary>
        public long AgentID { get; set; }

        /// <summary>
        /// 经销商收款商户Id
        /// </summary>
        public long ShopID { get; set; }
    }
}
