using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request
{
    /// <summary>
    /// 获取用户所属渠道
    /// </summary>
    public class GetChannelRequest: DistributeRequest
    {
        /// <summary>
        /// C端用户ID
        /// </summary>
        public long CustomerID { get; set; }
    }
}
