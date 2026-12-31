using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request
{
    /// <summary>
    /// 自用提货查库存
    /// </summary>
    public class InventoryPickupQueryRequest: DistributeRequest
    {
        /// <summary>
        /// 电商商品SkuID
        /// </summary>
        public string RefSkuID { get; set; }

        /// <summary>
        /// C端用户ID
        /// </summary>
        public long UserID { get; set; }


        /// <summary>
        /// 经销商用户Code
        /// </summary>
        public string UserCode { get; set; }
    }
}
