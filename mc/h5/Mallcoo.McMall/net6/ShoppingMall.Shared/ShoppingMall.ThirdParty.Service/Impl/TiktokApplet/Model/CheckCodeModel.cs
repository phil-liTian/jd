using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model
{
    /// <summary>
    /// 验券准备
    /// </summary>
    public class CheckCodeModel : TiktokAppletBaseModel
    {

        /// <summary>
        /// 一次验券的标识，在验券接口传入
        /// </summary>
        [JsonProperty("verify_token")]
        public string VerifyToken { get; set; }

        /// <summary>
        /// 外部单号，开发者系统的交易单号
        /// </summary>
        [JsonProperty("out_order_no")]
        public string OutOrderNo { get; set; }

        /// <summary>
        /// 交易系统单号
        /// </summary>
        [JsonProperty("order_id")]
        public string OrderId { get; set; }

        /// <summary>
        /// 可用券列表
        /// </summary>
        [JsonProperty("certificates")]
        public List<CertificateModel> Certificates { get; set; }
    }

    /// <summary>
    /// 可用券
    /// </summary>
    public class CertificateModel {

        /// <summary>
        /// 加密券码。在验券接口传入
        /// </summary>
        [JsonProperty("encrypted_code")]
        public string EncryptedCode { get; set; }

        /// <summary>
        /// 券 id，在验券接口传入
        /// </summary>
        [JsonProperty("certificate_id")]
        public string CertificateId { get; set; }

        /// <summary>
        ///交易系统里对应的商品单 id
        /// </summary>
        [JsonProperty("item_order_id")]
        public string ItemOrderId { get; set; }
    }
}
