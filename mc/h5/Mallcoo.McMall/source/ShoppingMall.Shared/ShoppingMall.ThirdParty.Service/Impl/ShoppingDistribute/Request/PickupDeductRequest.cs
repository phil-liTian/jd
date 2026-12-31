using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request
{
    /// <summary>
    /// 经销商自用提货库存扣减
    /// </summary>
    public class PickupDeductRequest:DistributeRequest
    {

        /// <summary>
        /// C端登录用户ID
        /// </summary>
        public long CustomerID { get; set; }

        /// <summary>
        /// 交易单ID
        /// </summary>
        public long TradeID { get; set; }

        /// <summary>
        /// 扣减商品信息
        /// </summary>
        public List<PickupDeductProduct> Products { get; set; }

        public PickupDeductRequest() {
            Products = new List<PickupDeductProduct>();
        }

    }


    /// <summary>
    /// 扣减商品信息
    /// </summary>
    public class PickupDeductProduct
    {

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
        /// 分销用户编码
        /// </summary>
        public string UserCode { get; set; }
    }
}
