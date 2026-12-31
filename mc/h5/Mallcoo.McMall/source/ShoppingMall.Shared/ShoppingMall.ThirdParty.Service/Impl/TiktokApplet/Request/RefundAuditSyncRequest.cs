using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request
{
    /// <summary>
    /// 同步退款审核结果
    /// </summary>
    public class RefundAuditSyncRequest
    {
        /// <summary>
        /// 开发者侧退款单号，长度 <= 64 byte
        /// </summary>
        [JsonProperty("out_refund_no")]
        public string OutRefundNo { get; set; }

        /// <summary>
        /// 审核状态1：同意退款2：不同意退款
        /// </summary>
        [JsonProperty("refund_audit_status")]
        public int RefundAuditStatus { get; set; }

        /// <summary>
        /// 不同意退款信息(不同意退款时必填)，长度 <= 512 byte
        /// </summary>
        [JsonProperty("deny_message")]
        public string DenyMessage { get; set; }


    }
}
