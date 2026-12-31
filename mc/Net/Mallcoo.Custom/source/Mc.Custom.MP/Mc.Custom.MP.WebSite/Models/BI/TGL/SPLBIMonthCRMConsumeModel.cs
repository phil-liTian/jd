using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace Mc.Custom.MP.WebSite.Models.BI.TGL
{
    public class SPLBIMonthCRMConsumeModel
    {
        /// <summary>
        /// 会员等级
        /// </summary>
        //[JsonProperty("_membercard_dim")]//测试环境
        [JsonProperty("card_type_dim")]//正式
        public string membership_tier_dim { get; set; }
        /// <summary>
        /// CRM销售
        /// </summary>
        [JsonProperty("payment_amount_sum_25001")]
        public decimal transaction_amount_sum_10007 { get; set; }
    }
}