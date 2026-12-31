using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request
{
    /// <summary>
    /// 积分返点 
    /// </summary>
    public class OrderRebateRequest: DistributeRequest
    {
        /// <summary>
        /// C端用户ID
        /// </summary>
        public long CustomerID { get; set; }

        /// <summary>
        /// 电商订单ID
        /// </summary>
        public long RefOrderID { get; set; }
    }
}
