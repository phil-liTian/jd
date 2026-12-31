using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 提交打款金额请求参数
    /// </summary>
    public class SubmitVerifyAmountRequest
    {
        /// <summary>
        /// 打款金额，以分为单位
        /// </summary>
        public string  Body { get; set; }
        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyChannelType ApplyChannel { get; set; }
    }
}