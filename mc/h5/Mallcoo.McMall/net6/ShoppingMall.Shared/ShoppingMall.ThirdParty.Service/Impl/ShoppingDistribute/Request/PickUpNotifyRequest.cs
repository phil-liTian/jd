using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request
{
    /// <summary>
    /// 拣货通知
    /// </summary>
    public class PickUpNotifyRequest : DistributeRequest
    {
        /// <summary>
        /// 电商订单ID
        /// </summary>
        public long RefOrderId { get; set; }
    }
}
