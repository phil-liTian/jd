using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 提交进件工单请求
    /// </summary>
    public class SubmitApplyMentOrderRequest
    {
       /// <summary>
        /// 申请来源
        /// </summary>
        public ApplySourceType DataSource { get; set; }
        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyChannelType ApplyChannel { get; set; }

        /// <summary>
        /// 增开渠道
        /// </summary>
        public List<ApplyChannelType> AddtionalApplyChannels { get; set; }
    }
}