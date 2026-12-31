using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model
{
    /// <summary>
    /// 验券
    /// </summary>
    public class VerifyCodeModel : TiktokAppletBaseModel
    {

        /// <summary>
        /// 每个券的验券结果
        /// </summary>
        [JsonProperty("verify_results")]
        public List<VerifyResultModel> VerifyResults { get; set; }


    }

    public class VerifyResultModel {
        // <summary>
        /// 验券结果码，0 表示成功
        /// </summary>
        [JsonProperty("result_code")]
        public int ResultCode { get; set; }

        // <summary>
        /// 验券结果 result_code 的说明
        /// </summary>
        [JsonProperty("result_msg")]
        public string ResultMsg { get; set; }

        // <summary>
        /// 核销时间，13 位毫秒级时间戳
        /// </summary>
        [JsonProperty("verify_time")]
        public long VerifyTime { get; set; }

        /// <summary>
        /// 交易系统里对应的商品单 id
        /// </summary>
        [JsonProperty("item_order_id")]
        public string ItemOrderId { get; set; }

        /// <summary>
        /// 用户券码，核销成功时会将用户券码返回。开发者可用于对账。
        /// </summary>
        [JsonProperty("certificate_code")]
        public string CertificateCode { get; set; }

        /// <summary>
        /// 代表券码一次核销的唯一标识。开发者可用于撤销核销
        /// </summary>
        [JsonProperty("verify_id")]
        public string VerifyId { get; set; }
    }
}
