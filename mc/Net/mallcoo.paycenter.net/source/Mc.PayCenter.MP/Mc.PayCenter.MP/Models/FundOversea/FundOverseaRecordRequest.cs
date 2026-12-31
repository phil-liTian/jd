using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.FundOversea
{
    public class FundOverseaRecordRequest
    {
        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
    }
}