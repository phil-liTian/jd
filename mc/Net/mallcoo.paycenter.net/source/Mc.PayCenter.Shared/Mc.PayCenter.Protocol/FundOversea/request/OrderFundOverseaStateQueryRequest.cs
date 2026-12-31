using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol.FundOversea
{
    /// <summary>
    /// 资金状态查询
    /// </summary>
    public class OrderFundOverseaStateQueryRequest : PayOrderBase
    {
        /// <summary>
        /// 业务出境单号
        /// </summary>
        public string FundOverseaOrderNo
        {
            get; set;
        }
    }
}
