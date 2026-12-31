using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 提现返回结果
    /// </summary>
    public class FundWithdrawResult
    {
        /// <summary>
        /// 业务提现单号
        /// </summary>
        public string WithdrawOutNo { get; set; }

        /// <summary>
        /// 提现渠道单号
        /// </summary>
        public string WithdrawNo { get; set; }
    }
}
