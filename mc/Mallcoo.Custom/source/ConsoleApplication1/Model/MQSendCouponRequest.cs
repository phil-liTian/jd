using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace CustomConsole.Task.TrdTool
{
    public class MQSendCouponRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        [JsonProperty("MallID")]
        public long MallID { get; set; } = 12949;

        /// <summary>
        /// 券码 - 发券时仅第三方券会有值且与券包展示逻辑一致；核销、过期、作废时都有值。
        /// </summary>
        [JsonProperty("VCode")]
        public string VCode { get; set; }


        /// <summary>
        /// 卡券类型
        /// </summary>
        [JsonProperty("Type")]
        public int Type { get; set; } = 5;


        /// <summary>
        /// 卡券规则ID
        /// </summary>
        [JsonProperty("CardVoucherRuleID")]
        public long CardVoucherRuleID { get; set; }


        /// <summary>
        /// 用户ID
        /// </summary>
        [JsonProperty("UserID")]
        public long UserID { get; set; }

        /// <summary>
        /// 券规则编号
        /// </summary>
        [JsonProperty("RuleNo")]
        public string RuleNo { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        [JsonProperty("Name")]
        public string Name { get; set; }
       
    }
}
