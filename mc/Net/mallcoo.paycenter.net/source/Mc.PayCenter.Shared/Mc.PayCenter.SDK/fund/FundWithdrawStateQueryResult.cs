using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    public class FundWithdrawStateQueryResult
    {
        /// <summary>
        /// 提现状态
        /// </summary>
        public FundWithdrawStatus Status { get; set; }

        /// <summary>
        /// 手续费
        /// </summary>
        public long Fee { get; set; }

        /// <summary>
        /// 提现更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string FailReason { get; set; }
    }
}
