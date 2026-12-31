using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Settlement.Response
{
    /// <summary>
    /// 业务资金锁定操作 接口回参
    /// </summary>
    public class MallSettlementPreResponse
    {
        /// <summary>
        /// 流水单号
        /// </summary>
        public string No { get; set; }

        /// <summary>
        /// 可用资金
        /// </summary>
        public long AvailableMoney { get; set; }
    }
}
