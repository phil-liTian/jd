using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.PayCenter.Protocol.ChannelPay
{
    /// <summary>
    /// 获取通联账户余额
    /// </summary>
    public class GetAllInPayBalanceRequest
    {
        /// <summary>
        /// 集团商户号
        /// </summary>
        public string OrgId { get; set; } = "";

        /// <summary>
        /// 付款商户外部商户号
        /// </summary>
        public string CusId { get; set; }

        /// <summary>
        /// 小程序的appId
        /// </summary>
        public string AppId { get; set; } = "";

        /// <summary>
        /// 渠道
        /// </summary>
        public string Channel { get; set; } = "AllInSharing";
    }
}
