using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request
{
    /// <summary>
    /// 补货通知
    /// </summary>
    public class OrderReStockingRequest : DistributeRequest
    {

        /// <summary>
        /// 电商订单ID
        /// </summary>
        public long RefOrderId { get; set; }
    }
}
