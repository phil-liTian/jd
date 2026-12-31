using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 查询进件工单状态表
    /// </summary>
    public class QueryApplyMentStateResult
    {
        /// <summary>
        /// 渠道结果
        /// </summary>
        public string ChannelResult { get; set; }
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }
        /// <summary>
        ///结果消息
        /// </summary>
        public string Message { get; set; }
    }
}
