using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 获取渠道进件信息请求参数
    /// </summary>
    public class GetChannelApplyMentInfoRequest
    {
        /// <summary>
        /// 进件大类，1：微信收付通，2：聚合支付渠道  4:通联支付分账
        /// </summary>
        public ApplyCategories ApplyCategories { get; set; }
        /// <summary>
        /// 关联商户Id
        /// </summary>
        public long RelateMchId { get; set; }
    }
}