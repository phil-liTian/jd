using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Response
{
    /// <summary>
    /// 查询经销商sku 库存返回参数
    /// </summary>
    public class InventoryQueryModel
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }
        /// <summary>
        /// 可用库存
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 电商商品SkuID
        /// </summary>
        public string RefSkuID { get; set; }


        /// <summary>
        /// 分销商品规格ID
        /// </summary>
        public long SkuID { get; set; }
    }
}
