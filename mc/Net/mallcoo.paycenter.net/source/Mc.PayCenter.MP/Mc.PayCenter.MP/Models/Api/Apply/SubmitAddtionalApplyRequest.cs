using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 提交增开进件申请请求参数
    /// </summary>
    public class SubmitAddtionalApplyRequest
    {
        /// <summary>
        /// 申请来源
        /// </summary>
        public ApplySourceType DataSource { get; set; }

        /// <summary>
        /// 增开渠道
        /// </summary>
        public List<ApplyChannelType> AddtionalApplyChannels { get; set; }
    }
}