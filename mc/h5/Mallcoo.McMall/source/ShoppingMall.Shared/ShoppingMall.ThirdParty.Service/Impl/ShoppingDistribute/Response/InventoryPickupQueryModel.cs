using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Response
{
    /// <summary>
    ///自用提货查询库存
    /// </summary>
    public class InventoryPickupQueryModel
    {
        /// <summary>
        /// 可用库存
        /// </summary>
        public int CurrentQty { get; set; }

        /// <summary>
        /// sku 单价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 电商商品规格SkuID
        /// </summary>
        public string RefSkuID { get; set; }

        /// <summary>
        /// C端用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 分销商品规格ID
        /// </summary>
        public long SkuID { get; set; }
    }
}
