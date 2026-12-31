using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Settlement.Request
{
    /// <summary>
    /// 反查接口入参
    /// </summary>
    public class SettlementCheckRequest : BaseSettlementRequest
    {
        /// <summary>
        /// mallcoo业务资金占用关联ID【商场资金池ID+资金池业务ID+RefID唯一】
        /// </summary>
        public string RefId { get; set; }
    }
}
