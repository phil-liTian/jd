using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace Mc.Custom.MP.WebSite.Models.BI.TGL
{
    /// <summary>
    /// 活跃会员
    /// </summary>
    public class SPLBIActiveMemberModel
    {
        /// <summary>
        /// 会员等级
        /// </summary>
        //[JsonProperty("_membercard_dim")]//测试环境
        [JsonProperty("card_type_dim")]//正式
        public string membership_tier_dim { get; set; }
        /// <summary>
        /// 会员数
        /// </summary>
        [JsonProperty("distinct_totalcount_25001")]
        public int distinct_totalcount_10007 { get; set; }
    }
}