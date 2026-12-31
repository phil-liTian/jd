using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.McNotify
{
    /// <summary>
    /// 
    /// </summary>
    public class QueryUserPointCommitStatusResult
    {
        /// <summary>
        /// 状态
        /// </summary>
        public CommonResultState Status { get; set; }
        /// <summary>
        ///结果消息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 是否有待提交积分
        /// </summary>
        public bool IsHasPendingPoint { get; set; }
    }
}
