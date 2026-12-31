using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 重试补差
    /// </summary>
    public class RetrySubsidyRequest
    {
        /// <summary>
        /// 补差订单Id
        /// </summary>
        public string SubsidyOrderId { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
    }
}