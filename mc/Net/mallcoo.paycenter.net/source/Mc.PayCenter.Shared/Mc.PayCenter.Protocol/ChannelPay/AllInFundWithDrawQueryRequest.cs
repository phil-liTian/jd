using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.PayCenter.Protocol.ChannelPay
{
    /// <summary>
    /// 提现查询
    /// </summary>
    public class AllInFundWithDrawQueryRequest
    {
        /// <summary>
        /// 机构ID
        /// </summary>
        public string OrgId { get; set; }

        /// <summary>
        /// 付款商户号
        /// </summary>
        public string Cusid { get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 提现申请单号
        /// </summary>
        public string FlowId { get; set; }

        /// <summary>
        /// 渠道
        /// </summary>
        public string Channel { get; set; }
    }
}
