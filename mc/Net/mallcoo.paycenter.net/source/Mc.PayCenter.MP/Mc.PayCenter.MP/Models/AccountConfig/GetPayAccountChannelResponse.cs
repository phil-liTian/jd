using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    /// <summary>
    /// 获取商户支付账号渠道返回参数
    /// </summary>
    public class GetPayAccountChannelResponse : ResponseModelOld<List<GetPayAccountChannelModel>>
    {

    }
    /// <summary>
    /// 获取商户支付账号渠道返回模板
    /// </summary>
    public class GetPayAccountChannelModel
    {
        /// <summary>
        /// 进件状态
        /// </summary>
        public ApplyMentStatus ApplyMentStatus { get; set; }

        /// <summary>
        /// 余额	
        /// </summary>
        public decimal Balance { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        public string MchId { get; set; }


        public int Channel { get; set; }
        /// <summary>
        /// 进件申请渠道
        /// </summary>
        public ApplyCategories ApplyChannel { get; set; }
        /// <summary>
        /// 渠道名称
        /// </summary>
        public string ChannelName { get; set; }

        /// <summary>
        /// 进件单号
        /// </summary>
        public string ApplyMentOrderId { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }
    }
}