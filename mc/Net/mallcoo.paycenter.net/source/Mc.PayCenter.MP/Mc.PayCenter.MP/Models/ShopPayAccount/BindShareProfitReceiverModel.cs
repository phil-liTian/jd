using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class BindShareProfitReceiverModel
    {

    }

    public class BindShareProfitReceiverRequest
    {
        /// <summary>
        /// 接收方类型
        /// </summary>
        public ReceiversType Type { get; set; }

        /// <summary>
        /// 接收方账号类型是MERCHANT_ID时，是商户号。类型是PERSONAL_OPENID时，是个人openid
        /// </summary>
        public string MchNo { get; set; }
        /// <summary>
        /// 接收方名称，当type为MERCHANT_ID时，接收方名称是商户全称。
        /// </summary>
        public string MchName { get; set; }
    }
}