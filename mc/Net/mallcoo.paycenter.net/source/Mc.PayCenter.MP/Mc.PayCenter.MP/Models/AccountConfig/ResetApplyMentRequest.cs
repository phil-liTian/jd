using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    /// <summary>
    /// 重置进件请求
    /// </summary>
    public class ResetApplyMentRequest
    {
        /// <summary>
        /// 商户支付账号Id
        /// </summary>
        public long AccountId { get; set; }
        /// <summary>
        /// 申请渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public int Verison { get; set; }

    }
}