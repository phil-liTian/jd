using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 查询商户签约请求参数
    /// </summary>
    public class QueryMallShopSignInfoRequest
    {

        /// <summary>
        /// 进件渠道，废弃
        /// </summary>
        public PayChannel? Channel { get; set; }

        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyChannelType? ApplyChannel { get; set; }

    }
}