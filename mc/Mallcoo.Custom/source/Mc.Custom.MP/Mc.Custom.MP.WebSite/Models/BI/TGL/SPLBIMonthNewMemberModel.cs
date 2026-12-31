using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace Mc.Custom.MP.WebSite.Models.BI.TGL
{
    /// <summary>
    /// 当月新增会员数
    /// </summary>
    public class SPLBIMonthNewMemberModel
    {
        /// <summary>
        /// 会员等级
        /// </summary>
        [JsonProperty("_membercard_dim")]
        public string _membership_tier_dim { get; set; }
        /// <summary>
        /// 用户数
        /// </summary>
        [JsonProperty("index_count")]
        public int index_count { get; set; }
    }
}