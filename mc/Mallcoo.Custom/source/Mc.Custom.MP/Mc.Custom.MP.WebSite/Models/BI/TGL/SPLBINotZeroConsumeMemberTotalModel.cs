using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace Mc.Custom.MP.WebSite.Models.BI.TGL
{
    /// <summary>
    /// 累计非0消费会员
    /// </summary>
    public class SPLBINotZeroConsumeMemberTotalModel
    {
        /// <summary>
        /// 会员等级
        /// </summary>
        [JsonProperty("_membercard_dim")]
        public string _membership_tier_dim { get; set; }
        /// <summary>
        /// 会员数
        /// </summary>
        [JsonProperty("index_count")]
        public int index_count { get; set; }
    }
}